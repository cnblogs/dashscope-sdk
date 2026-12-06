using System.Net.WebSockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;
using Cnblogs.DashScope.Core.Internals;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// A websocket client for DashScope websocket API.
/// </summary>
public sealed class DashScopeClientWebSocket : IDisposable
{
    /// <summary>
    /// The bytes read from the socket at once. A longer message of the service arrives in several
    /// parts, and so do the chunks of <see cref="BinaryChunks"/>.
    /// </summary>
    private const int ReceiveBufferSize = 1024 * 4;

    private static readonly UnboundedChannelOptions UnboundedChannelOptions =
        new()
        {
            SingleWriter = true,
            SingleReader = true,
            AllowSynchronousContinuations = true
        };

    private readonly IClientWebSocket _socket;
    // stays at hand for the handshake in a browser, which authenticates in ConnectAsync with the uri
    private readonly string? _apiKey;
    // ReSharper disable once NotAccessedField.Local
    private Task? _receiveTask;
    private TaskCompletionSource<bool> _taskStartedSignal = new();
    private Channel<ReadOnlyMemory<byte>>? _binaryOutput;
    private FlatteningChannelReader? _binaryOutputReader;
    private Channel<DashScopeWebSocketResponse<JsonElement>>? _jsonOutput;

    /// <summary>
    /// Unique id of this socket.
    /// </summary>
    internal Guid Id { get; } = Guid.NewGuid();

    /// <summary>
    /// The binary output, one byte at a time. The data is the same as <see cref="BinaryChunks"/>,
    /// read that one to get it in chunks.
    /// </summary>
    /// <exception cref="InvalidOperationException">Throws when ResetOutput is not called.</exception>
    /// <remarks>
    /// Like every output, it completes with the error that ended the connection, e.g. a
    /// <see cref="JsonException"/> for a message the SDK can not read, once everything received
    /// before was read. A connection closed by the server, a cancellation or a disposed socket
    /// complete it without an error.
    /// </remarks>
    public ChannelReader<byte> BinaryOutput
        => _binaryOutputReader
           ?? throw new InvalidOperationException("Please call ResetOutput() before accessing output");

    /// <summary>
    /// The binary output in chunks, one chunk per part of a message read from the socket. A
    /// message of the service longer than 4096 bytes comes as several chunks. It completes like
    /// <see cref="BinaryOutput"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException">Throws when ResetOutput is not called.</exception>
    public ChannelReader<ReadOnlyMemory<byte>> BinaryChunks
        => _binaryOutput?.Reader
           ?? throw new InvalidOperationException("Please call ResetOutput() before accessing output");

    /// <summary>
    /// The json output. It completes like <see cref="BinaryOutput"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException">Throws when ResetOutput is not called.</exception>
    public ChannelReader<DashScopeWebSocketResponse<JsonElement>> JsonOutput
        => _jsonOutput?.Reader
           ?? throw new InvalidOperationException("Please call ResetOutput() before accessing output");

    /// <summary>
    /// A task that completes when the task-started event arrived. It completes with an error
    /// when the connection is closed, or the socket disposed, before that.
    /// </summary>
    public Task<bool> TaskStarted => _taskStartedSignal.Task;

    /// <summary>
    /// Current state for this websocket.
    /// </summary>
    public DashScopeWebSocketState State { get; private set; }

    /// <summary>
    /// Whether data compliance inspection was enabled for the handshake of this connection.
    /// Connections with a different value are not interchangeable in the socket pool.
    /// </summary>
    internal bool IsDataInspectionEnabled { get; }

    /// <summary>
    /// Initialize a configured web socket client.
    /// </summary>
    /// <param name="apiKey">The api key to use.</param>
    /// <param name="workspaceId">Optional workspace id.</param>
    /// <param name="enableDataInspection">Whether to enable data compliance inspection, do not enable unless necessary. Defaults to <c>false</c>.</param>
    /// <remarks>
    ///     In a browser (WebAssembly) the websocket api sends no custom header with the handshake:
    ///     the api key goes into the query string of the uri passed to <see cref="ConnectAsync"/>
    ///     instead, and data compliance inspection is not available there.
    /// </remarks>
    /// <exception cref="PlatformNotSupportedException">
    ///     <paramref name="enableDataInspection"/> was set in a browser, see the remarks.
    /// </exception>
    public DashScopeClientWebSocket(string apiKey, string? workspaceId = null, bool enableDataInspection = false)
    {
        _apiKey = apiKey;
        _socket = WebSocketHandshake.CreateSocket(apiKey, workspaceId, enableDataInspection);
        IsDataInspectionEnabled = enableDataInspection;
    }

    /// <summary>
    /// Initiate a <see cref="DashScopeClientWebSocket"/> with a pre-configured <see cref="ClientWebSocket"/>.
    /// </summary>
    /// <param name="socket">Pre-configured <see cref="ClientWebSocket"/>.</param>
    /// <param name="isDataInspectionEnabled">Whether data inspection was enabled in the handshake of <paramref name="socket"/>.</param>
    internal DashScopeClientWebSocket(IClientWebSocket socket, bool isDataInspectionEnabled = false)
    {
        _socket = socket;
        IsDataInspectionEnabled = isDataInspectionEnabled;
    }

    /// <summary>
    /// Start a websocket connection.
    /// </summary>
    /// <param name="uri">Websocket API uri.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns></returns>
    /// <remarks>
    ///     In a browser (WebAssembly) the api key is appended to <paramref name="uri"/> as its
    ///     <c>api_key</c> query parameter: the websocket handshake there can not carry the
    ///     Authorization header.
    /// </remarks>
    /// <exception cref="OperationCanceledException">When <paramref name="cancellationToken"/> was request.</exception>
    public async Task ConnectAsync(Uri uri, CancellationToken cancellationToken = default)
    {
        await _socket.ConnectAsync(WebSocketHandshake.WithBrowserAuth(uri, _apiKey), cancellationToken);
        _receiveTask = ReceiveMessagesAsync(cancellationToken);
        State = DashScopeWebSocketState.Ready;
    }

    /// <summary>
    /// Reset binary output.
    /// </summary>
    public void ResetOutput()
    {
        _binaryOutput?.Writer.TryComplete();
        _binaryOutput = Channel.CreateUnbounded<ReadOnlyMemory<byte>>(UnboundedChannelOptions);
        _binaryOutputReader = new FlatteningChannelReader(_binaryOutput.Reader);
        _jsonOutput?.Writer.TryComplete();
        _jsonOutput = Channel.CreateUnbounded<DashScopeWebSocketResponse<JsonElement>>(UnboundedChannelOptions);
        _taskStartedSignal.TrySetResult(false);
        _taskStartedSignal = new TaskCompletionSource<bool>();
    }

    /// <summary>
    /// Send message to server.
    /// </summary>
    /// <param name="request">Request to send.</param>
    /// <param name="cancellationToken">A cancellation token used to propagate notification that this operation should be canceled.</param>
    /// <returns></returns>
    /// <typeparam name="TInput">Type of the input.</typeparam>
    /// <typeparam name="TParameter">Type of the parameter.</typeparam>
    /// <exception cref="OperationCanceledException">The <paramref name="cancellationToken"/> is requested.</exception>
    /// <exception cref="InvalidOperationException">Websocket is not connected or already closed.</exception>
    /// <exception cref="ObjectDisposedException">The underlying websocket has already been closed.</exception>
    public Task SendMessageAsync<TInput, TParameter>(
        DashScopeWebSocketRequest<TInput, TParameter> request,
        CancellationToken cancellationToken = default)
        where TInput : class, new()
        where TParameter : class
    {
        if (State == DashScopeWebSocketState.Closed)
        {
            throw new InvalidOperationException("Socket is already closed.");
        }

        var json = JsonSerializer.Serialize(request, DashScopeDefaults.SerializationOptions);
        return _socket.SendAsync(
            new ArraySegment<byte>(Encoding.UTF8.GetBytes(json)),
            WebSocketMessageType.Text,
            true,
            cancellationToken);
    }

    /// <summary>
    /// Send binary data, such as audio frames, to server.
    /// </summary>
    /// <param name="buffer">The binary data to send.</param>
    /// <param name="cancellationToken">A cancellation token used to propagate notification that this operation should be canceled.</param>
    /// <exception cref="InvalidOperationException">Websocket is not connected or already closed.</exception>
    /// <exception cref="ObjectDisposedException">The underlying websocket has already been closed.</exception>
    public Task SendBinaryAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
    {
        if (State == DashScopeWebSocketState.Closed)
        {
            throw new InvalidOperationException("Socket is already closed.");
        }

        return _socket.SendAsync(
            MemoryMarshal.TryGetArray(buffer, out var segment)
                ? segment
                : new ArraySegment<byte>(buffer.ToArray()),
            WebSocketMessageType.Binary,
            true,
            cancellationToken);
    }

    private async Task<DashScopeWebSocketResponse<TOutput>?> ReceiveMessageAsync<TOutput>(
        CancellationToken cancellationToken = default)
    {
        // a buffer of its own per receive: a binary part is handed out in it, see below
        var buffer = new byte[ReceiveBufferSize];

        try
        {
            var result = await _socket.ReceiveAsync(new ArraySegment<byte>(buffer), cancellationToken);
            if (result.MessageType == WebSocketMessageType.Close)
            {
                await CloseAsync(cancellationToken);
                return null;
            }

            if (result.MessageType == WebSocketMessageType.Binary)
            {
                if (result.Count > 0)
                {
                    _binaryOutput!.Writer.TryWrite(new ReadOnlyMemory<byte>(buffer, 0, result.Count));
                }

                return null;
            }

            // a message of the service can be longer than the buffer (a sentence-end event with
            // the word timestamps of a long text takes tens of kilobytes), the socket delivers
            // it in parts that belong to the same message
            var count = result.Count;
            while (result.EndOfMessage == false)
            {
                if (count == buffer.Length)
                {
                    Array.Resize(ref buffer, buffer.Length * 2);
                }

                result = await _socket.ReceiveAsync(
                    new ArraySegment<byte>(buffer, count, buffer.Length - count),
                    cancellationToken);
                count += result.Count;
            }

            var message = Encoding.UTF8.GetString(buffer, 0, count);
            var jsonResponse =
                JsonSerializer.Deserialize<DashScopeWebSocketResponse<TOutput>>(
                    message,
                    DashScopeDefaults.SerializationOptions);
            if (jsonResponse?.Header is null)
            {
                // e.g. an event of another API: the loop below reads the event name off the header
                throw new JsonException("The message of the service carries no header.");
            }

            return jsonResponse;
        }
        catch (Exception e) when (e is not OperationCanceledException && State != DashScopeWebSocketState.Closed)
        {
            // a message the SDK can not read, or a connection that broke: the consumers get the
            // error after what was received, instead of streams that just end
            _binaryOutput?.Writer.TryComplete(e);
            _jsonOutput?.Writer.TryComplete(e);
            await CloseAsync(cancellationToken);
        }
        catch
        {
            // close socket when exception happens.
            await CloseAsync(cancellationToken);
        }

        return null;
    }

    /// <summary>
    /// Wait for server response.
    /// </summary>
    /// <param name="cancellationToken">A cancellation token used to propagate notification that this operation should be canceled.</param>
    /// <exception cref="DashScopeException">The task was failed.</exception>
    private async Task ReceiveMessagesAsync(CancellationToken cancellationToken = default)
    {
        while (State != DashScopeWebSocketState.Closed && _socket.CloseStatus == null)
        {
            var json = await ReceiveMessageAsync<JsonElement>(cancellationToken);
            if (json == null)
            {
                continue;
            }

            // the output is completed once the task finished, an event the server sends after it
            // belongs to no task and is dropped
            _jsonOutput?.Writer.TryWrite(json);

            var eventStr = json.Header.Event;
            switch (eventStr)
            {
                case "task-started":
                    State = DashScopeWebSocketState.RunningTask;
                    _taskStartedSignal.TrySetResult(true);
                    break;
                case "task-finished":
                    State = DashScopeWebSocketState.Ready;
                    _binaryOutput?.Writer.TryComplete();
                    _jsonOutput?.Writer.TryComplete();
                    break;
                case "task-failed":
                    // closes the socket and completes both outputs; completing them again would
                    // throw a ChannelClosedException in place of the error of the task
                    await CloseAsync(cancellationToken);
                    // the task-failed events of the speech synthesis tasks carry no attributes
                    throw new DashScopeException(
                        null,
                        400,
                        new DashScopeError
                        {
                            Code = json.Header.ErrorCode ?? string.Empty,
                            Message = json.Header.ErrorMessage ?? string.Empty,
                            RequestId = json.Header.Attributes?.RequestUuid ?? string.Empty
                        },
                        json.Header.ErrorMessage ?? "The task was failed");
            }
        }

        await CloseAsync(cancellationToken);
    }

    /// <summary>
    /// Close the underlying websocket. The outputs of the task at hand end with it.
    /// </summary>
    /// <param name="cancellationToken">A cancellation token used to propagate notification that this operation should be canceled.</param>
    /// <returns></returns>
    public async Task CloseAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await _socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing", cancellationToken);
        }
        finally
        {
            // whatever became of the handshake, the socket is over and the outputs end with it
            State = DashScopeWebSocketState.Closed;
            CompleteOutputs();
        }
    }

    // Ends the outputs of the task at hand. A task that did not start can not start anymore once
    // the socket is closed or disposed: its waiters get an error instead of staying pending forever.
    private void CompleteOutputs()
    {
        _binaryOutput?.Writer.TryComplete();
        _jsonOutput?.Writer.TryComplete();
        _taskStartedSignal.TrySetException(
            new DashScopeException(null, 0, null, "The connection was closed before the task started."));
    }

    private void Dispose(bool disposing)
    {
        if (disposing)
        {
            // Dispose managed resources. The state goes first: the receive loop reads it to tell
            // the disposal apart from a connection that broke.
            State = DashScopeWebSocketState.Closed;
            _socket.Dispose();
            CompleteOutputs();
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Dispose(true);
    }
}
