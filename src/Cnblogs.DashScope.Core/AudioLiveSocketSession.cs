using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Channels;
using Cnblogs.DashScope.Core.Internals;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// A WebSocket session for the Qwen-Audio-Live API (qwen-audio-3.1-live). The session talks to
/// the /api-ws/v1/live endpoint (workspace domain, cn-beijing) with event based messages:
/// configure it with <see cref="UpdateSessionAsync"/>, talk with
/// <see cref="AppendAudioAsync(ReadOnlyMemory{byte}, CancellationToken)"/> (16 kHz mono
/// PCM16LE, the replies come back through
/// <see cref="GetAudioAsync"/> and the transcripts through the events), mute and unmute the
/// input with <see cref="MuteInputAudioAsync"/> and <see cref="UnmuteInputAudioAsync"/>, talk in
/// text or write a function call result back with <see cref="CreateItemAsync"/>, drive a
/// delegated task with <see cref="AppendThinkingAsync"/>,
/// <see cref="AppendInstructionAsync"/> and <see cref="AppendCommentaryAsync"/>, start a backend
/// generation with <see cref="CreateResponseItemAsync"/> and <see cref="CreateResponseAsync"/>,
/// and end the session with <see cref="CloseAsync"/>. Create it with
/// <see cref="IDashScopeClient.CreateAudioLiveSocketSessionAsync"/>, which connects the
/// underlying websocket and waits for the session.created event.
/// </summary>
public sealed class AudioLiveSocketSession : IDisposable
{
    private const int ChunkSize = 3200;

    private static readonly UnboundedChannelOptions ChannelOptions = new()
    {
        SingleWriter = true,
        SingleReader = true,
        AllowSynchronousContinuations = true
    };

    private readonly IClientWebSocket _socket;
    private readonly Channel<AudioLiveServerEvent> _eventOutput = Channel.CreateUnbounded<AudioLiveServerEvent>(ChannelOptions);
    private readonly Channel<ReadOnlyMemory<byte>> _audioOutput = Channel.CreateUnbounded<ReadOnlyMemory<byte>>(ChannelOptions);
    private readonly FlatteningChannelReader _audioOutputReader;
    // cancelled once the connection is over, the methods waiting for a server event give up on it
    private readonly CancellationTokenSource _ended = new();
    private int _endedSignalled;
    private TaskCompletionSource<AudioLiveSession> _sessionCreatedSignal = NewSignal<AudioLiveSession>();
    private TaskCompletionSource<AudioLiveSession> _sessionUpdatedSignal = NewSignal<AudioLiveSession>();
    private TaskCompletionSource<AudioLiveServerEvent> _mutedSignal = NewSignal<AudioLiveServerEvent>();
    private TaskCompletionSource<AudioLiveServerEvent> _unmutedSignal = NewSignal<AudioLiveServerEvent>();
    private AppendedWait? _thinkingWait;
    private AppendedWait? _instructionsWait;
    private AppendedWait? _commentaryWait;
    private TaskCompletionSource<AudioLiveServerEvent> _backendCompletedSignal = NewSignal<AudioLiveServerEvent>();
    private TaskCompletionSource<AudioLiveServerEvent> _closedSignal = NewSignal<AudioLiveServerEvent>();
    private TaskCompletionSource<DashScopeError> _errorSignal = NewSignal<DashScopeError>();

    internal AudioLiveSocketSession(IClientWebSocket socket)
    {
        _socket = socket;
        _audioOutputReader = new FlatteningChannelReader(_audioOutput.Reader);
    }

    private static TaskCompletionSource<T> NewSignal<T>() => new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>
    /// Start receiving events on the connected websocket and wait for the session.created event.
    /// The connection itself is established by the pool before the session is created.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The initial session configuration returned by the server.</returns>
    internal async Task<AudioLiveSession> StartAsync(CancellationToken cancellationToken = default)
    {
        _ = ReceiveMessagesAsync(cancellationToken);
        return await WaitAsync(_sessionCreatedSignal, "session.created", cancellationToken);
    }

    /// <summary>
    /// Send a session.update event and wait for the session.updated confirmation, which echoes
    /// the applied configuration - with the transport of the media connection to negotiate for
    /// the rtc and aoq transports. In the plain websocket mode the session is ready for the
    /// audio once it arrives.
    /// </summary>
    /// <param name="session">The session configuration to apply.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The applied session configuration returned by the server.</returns>
    /// <exception cref="DashScopeException">Throws when the server rejects the configuration.
    /// That ends the session: create a new one for the next attempt.</exception>
    public async Task<AudioLiveSession> UpdateSessionAsync(
        AudioLiveSession session,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);
        _sessionUpdatedSignal = NewSignal<AudioLiveSession>();
        await SendEventAsync(
            new Dictionary<string, JsonNode?>
            {
                ["event_id"] = NewEventId(),
                ["type"] = "session.update",
                ["session"] = JsonSerializer.SerializeToNode(session, DashScopeDefaults.SerializationOptions)!
            },
            cancellationToken);
        return await WaitAsync(_sessionUpdatedSignal, "session.updated", cancellationToken);
    }

    /// <summary>
    /// Send a frame of input audio in a session.input_audio.append event, 16 kHz 16 bit mono
    /// PCM16LE in the plain websocket mode. The server sends no acknowledgement for it.
    /// </summary>
    /// <param name="audio">The audio chunk, at most 15 MiB per call. Smaller chunks are
    /// recommended for lower latency.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    public Task AppendAudioAsync(ReadOnlyMemory<byte> audio, CancellationToken cancellationToken = default)
        => SendEventAsync(
            new { event_id = NewEventId(), type = "session.input_audio.append", audio = Convert.ToBase64String(audio.Span) },
            cancellationToken);

    /// <summary>
    /// Append input audio, reading the stream in 3200 byte chunks (100 ms of 16 kHz 16 bit mono
    /// pcm). See <see cref="AppendAudioAsync(ReadOnlyMemory{byte}, CancellationToken)"/> for the
    /// details.
    /// </summary>
    /// <param name="audio">The audio stream.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    public async Task AppendAudioAsync(Stream audio, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(audio);
        var buffer = new byte[ChunkSize];
        int read;
        while ((read = await audio.ReadAsync(buffer, cancellationToken)) > 0)
        {
            await AppendAudioAsync(buffer.AsMemory(0, read), cancellationToken);
        }
    }

    /// <summary>
    /// Mute the input audio and wait for the session.input_audio.muted acknowledgement.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The acknowledgement event.</returns>
    public async Task<AudioLiveServerEvent> MuteInputAudioAsync(CancellationToken cancellationToken = default)
    {
        _mutedSignal = NewSignal<AudioLiveServerEvent>();
        await SendEventAsync(
            new { event_id = NewEventId(), type = "session.input_audio.mute" },
            cancellationToken);
        return await WaitAsync(_mutedSignal, "session.input_audio.muted", cancellationToken);
    }

    /// <summary>
    /// Unmute the input audio and wait for the session.input_audio.unmuted acknowledgement.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The acknowledgement event.</returns>
    public async Task<AudioLiveServerEvent> UnmuteInputAudioAsync(CancellationToken cancellationToken = default)
    {
        _unmutedSignal = NewSignal<AudioLiveServerEvent>();
        await SendEventAsync(
            new { event_id = NewEventId(), type = "session.input_audio.unmute" },
            cancellationToken);
        return await WaitAsync(_unmutedSignal, "session.input_audio.unmuted", cancellationToken);
    }

    /// <summary>
    /// Write an item into the session with a session.item.create event: a user message to talk
    /// in text, or a function_call_output to hand the result of a frontend function call over -
    /// take its CallId from the session.event event that asked for the call, and execute a call
    /// only once. The server sends no acknowledgement for the event, the effect arrives through
    /// the events (the replies, the transcripts).
    /// </summary>
    /// <param name="item">The item to create.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    public Task CreateItemAsync(AudioLiveItem item, CancellationToken cancellationToken = default)
        => SendEventAsync(
            new { event_id = NewEventId(), type = "session.item.create", item },
            cancellationToken);

    /// <summary>
    /// Report the progress of a delegated task with a session.thinking.append event and wait for
    /// the session.thinking.appended acknowledgement. The delegation_id comes from the
    /// session.delegation.created event that handed the task over.
    /// </summary>
    /// <param name="delegationId">The id of the delegated task.</param>
    /// <param name="content">The progress of the task.</param>
    /// <param name="startMs">Where the progress starts on the session timeline, in
    /// milliseconds. Optional, paired with <paramref name="endMs"/>; both have to be finite and
    /// non-negative, the end must not be before the start.</param>
    /// <param name="endMs">Where the progress ends on the session timeline, in milliseconds.
    /// See <paramref name="startMs"/>.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The acknowledgement event.</returns>
    public async Task<AudioLiveServerEvent> AppendThinkingAsync(
        string delegationId,
        string content,
        double? startMs = null,
        double? endMs = null,
        CancellationToken cancellationToken = default)
    {
        var eventId = NewEventId();
        var wait = new AppendedWait { ClientEventId = eventId };
        _thinkingWait = wait;
        var payload = new Dictionary<string, JsonNode?>
        {
            ["event_id"] = eventId,
            ["type"] = "session.thinking.append",
            ["delegation_id"] = delegationId,
            ["content"] = content
        };
        if (startMs is not null)
        {
            payload["start_ms"] = startMs;
        }

        if (endMs is not null)
        {
            payload["end_ms"] = endMs;
        }

        await SendEventAsync(payload, cancellationToken);
        return await WaitAsync(wait.Signal, "session.thinking.appended", cancellationToken);
    }

    /// <summary>
    /// Ask the user for supplementary information with a session.instruction.append event and
    /// wait for the session.instructions.appended acknowledgement. The answer arrives in the
    /// Supplements of a later session.delegation.created event.
    /// </summary>
    /// <param name="delegationId">The id of the delegated task.</param>
    /// <param name="content">The question to the user.</param>
    /// <param name="startMs">Where the question starts on the session timeline, in
    /// milliseconds. Optional, paired with <paramref name="endMs"/>; both have to be finite and
    /// non-negative, the end must not be before the start.</param>
    /// <param name="endMs">Where the question ends on the session timeline, in milliseconds.
    /// See <paramref name="startMs"/>.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The acknowledgement event.</returns>
    public async Task<AudioLiveServerEvent> AppendInstructionAsync(
        string delegationId,
        string content,
        double? startMs = null,
        double? endMs = null,
        CancellationToken cancellationToken = default)
    {
        var eventId = NewEventId();
        var wait = new AppendedWait { ClientEventId = eventId };
        _instructionsWait = wait;
        var payload = new Dictionary<string, JsonNode?>
        {
            ["event_id"] = eventId,
            ["type"] = "session.instruction.append",
            ["delegation_id"] = delegationId,
            ["content"] = content
        };
        if (startMs is not null)
        {
            payload["start_ms"] = startMs;
        }

        if (endMs is not null)
        {
            payload["end_ms"] = endMs;
        }

        await SendEventAsync(payload, cancellationToken);
        return await WaitAsync(wait.Signal, "session.instructions.appended", cancellationToken);
    }

    /// <summary>
    /// Report the result of a delegated task, or submit a user text, with a
    /// session.commentary.append event and wait for the session.commentary.appended
    /// acknowledgement.
    /// </summary>
    /// <param name="delegationId">The id of the delegated task the result belongs to, required
    /// when a task result is reported, null to submit a user text.</param>
    /// <param name="content">The task result or the user text.</param>
    /// <param name="startMs">Where the content starts on the session timeline, in
    /// milliseconds. Optional, paired with <paramref name="endMs"/>; both have to be finite and
    /// non-negative, the end must not be before the start.</param>
    /// <param name="endMs">Where the content ends on the session timeline, in milliseconds.
    /// See <paramref name="startMs"/>.</param>
    /// <param name="error">The error information of the task, a JSON object. Optional, report a
    /// failed task with it.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The acknowledgement event.</returns>
    public async Task<AudioLiveServerEvent> AppendCommentaryAsync(
        string? delegationId = null,
        string? content = null,
        double? startMs = null,
        double? endMs = null,
        JsonNode? error = null,
        CancellationToken cancellationToken = default)
    {
        var eventId = NewEventId();
        var wait = new AppendedWait { ClientEventId = eventId };
        _commentaryWait = wait;
        var payload = new Dictionary<string, JsonNode?>
        {
            ["event_id"] = eventId,
            ["type"] = "session.commentary.append"
        };
        if (delegationId is not null)
        {
            payload["delegation_id"] = delegationId;
        }

        if (content is not null)
        {
            payload["content"] = content;
        }

        if (startMs is not null)
        {
            payload["start_ms"] = startMs;
        }

        if (endMs is not null)
        {
            payload["end_ms"] = endMs;
        }

        if (error is not null)
        {
            payload["error"] = error;
        }

        await SendEventAsync(payload, cancellationToken);
        return await WaitAsync(wait.Signal, "session.commentary.appended", cancellationToken);
    }

    /// <summary>
    /// Add a backend input with a response.item.create event (the responses delegation mode):
    /// a user message, or a function_call_output answering the call of an inner event - take
    /// its CallId from the response.event event that asked for it. Trigger the generation with
    /// <see cref="CreateResponseAsync"/> afterwards. The server sends no acknowledgement for the
    /// event.
    /// </summary>
    /// <param name="item">The backend input item.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    public Task CreateResponseItemAsync(AudioLiveItem item, CancellationToken cancellationToken = default)
        => SendEventAsync(
            new { event_id = NewEventId(), type = "response.item.create", item },
            cancellationToken);

    /// <summary>
    /// Start a backend generation with a response.create event and wait for the inner
    /// response.completed event, which ends it - its response carries the token usage. The
    /// streaming events in between arrive on <see cref="GetEventsAsync"/> as response.event
    /// events.
    /// </summary>
    /// <param name="response">The configuration of the backend generation, in the shape of the
    /// Responses API. Optional.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The response.event event carrying the inner response.completed.</returns>
    /// <exception cref="DashScopeException">Throws when the server rejects the generation, the
    /// session stays usable.</exception>
    public async Task<AudioLiveServerEvent> CreateResponseAsync(
        JsonNode? response = null,
        CancellationToken cancellationToken = default)
    {
        _backendCompletedSignal = NewSignal<AudioLiveServerEvent>();
        var payload = new Dictionary<string, JsonNode?>
        {
            ["event_id"] = NewEventId(),
            ["type"] = "response.create"
        };
        if (response is not null)
        {
            payload["response"] = response;
        }

        await SendEventAsync(payload, cancellationToken);
        return await WaitAsync(_backendCompletedSignal, "response.completed", cancellationToken);
    }

    /// <summary>
    /// End the session with a session.close event and wait for the session.closed event, which
    /// carries the final usage. The server closes the connection right behind it, the session
    /// cannot be reused - create a new one to keep talking.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The session.closed event.</returns>
    public async Task<AudioLiveServerEvent> CloseAsync(CancellationToken cancellationToken = default)
    {
        _closedSignal = NewSignal<AudioLiveServerEvent>();
        await SendEventAsync(
            new { event_id = NewEventId(), type = "session.close" },
            cancellationToken);
        return await WaitAsync(_closedSignal, "session.closed", cancellationToken);
    }

    /// <summary>
    /// Get the server event stream. Every event is also delivered here, including the ones
    /// that the send methods of this session wait for internally.
    /// </summary>
    public IAsyncEnumerable<AudioLiveServerEvent> GetEventsAsync() => _eventOutput.Reader.ReadAllAsync();

    /// <summary>
    /// Get the reply audio of the frontend model as a continuous byte stream, one byte at a
    /// time, decoded from the base64 payloads of the session.output_audio.delta events (24 kHz
    /// 16 bit mono pcm). Read <see cref="GetAudioChunksAsync"/> to get it in chunks.
    /// </summary>
    public IAsyncEnumerable<byte> GetAudioAsync() => _audioOutputReader.ReadAllAsync();

    /// <summary>
    /// Get the reply audio of the frontend model in chunks, one chunk per
    /// session.output_audio.delta event. The audio is the same as the one of
    /// <see cref="GetAudioAsync"/>.
    /// </summary>
    public IAsyncEnumerable<ReadOnlyMemory<byte>> GetAudioChunksAsync() => _audioOutput.Reader.ReadAllAsync();

    /// <summary>
    /// Send a client event and do not wait for the answer of the server, unlike the methods
    /// above: the events it triggers arrive on <see cref="GetEventsAsync"/> like every event.
    /// An event that is a string is sent as it is, it has to be the JSON of the event; anything
    /// else is serialized with the member names of the API, so an anonymous object such as
    /// <c>new { event_id = Guid.NewGuid().ToString(), type = "session.input_audio.mute" }</c>
    /// works. The event_id is taken over, not generated. The session does not serialize
    /// concurrent sends, the underlying websocket takes one send at a time.
    /// </summary>
    /// <param name="clientEvent">The client event: its JSON, or an object to serialize.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    public async Task SendEventAsync(object clientEvent, CancellationToken cancellationToken = default)
    {
        var json = clientEvent as string
                   ?? JsonSerializer.Serialize(clientEvent, DashScopeDefaults.SerializationOptions);
        await _socket.SendAsync(
            new ArraySegment<byte>(Encoding.UTF8.GetBytes(json)),
            WebSocketMessageType.Text,
            true,
            cancellationToken);
    }

    private static string NewEventId() => Guid.NewGuid().ToString();

    private async Task<TResult> WaitAsync<TResult>(
        TaskCompletionSource<TResult> signal,
        string eventName,
        CancellationToken cancellationToken)
    {
        await using var endedRegistration = _ended.Token.Register(
            () => signal.TrySetException(
                new DashScopeException(null, 0, null, $"The audio live session ended{DescribeClose()} before the {eventName} event arrived.")));
        await using var registration = cancellationToken.Register(
            () => signal.TrySetCanceled(cancellationToken));
        // the error event wins even when the connection ends right behind it, its detail is
        // more helpful than "the session ended"; every wait in flight sees the same error
        var errorTask = _errorSignal.Task;
        await Task.WhenAny(signal.Task, errorTask);
        if (errorTask.IsCompleted)
        {
            var error = await errorTask;
            _errorSignal = NewSignal<DashScopeError>();
            throw new DashScopeException(
                null,
                400,
                error,
                error.Message.Length > 0 ? error.Message : "The audio live session received an error event.");
        }

        return await signal.Task;
    }

    /// <summary>
    /// How the server closed the connection, e.g. " (InvalidPayloadData: Invalid modalities: ...)";
    /// empty while it is still open.
    /// </summary>
    private string DescribeClose()
    {
        if (_socket.CloseStatus == null)
        {
            return string.Empty;
        }

        var description = _socket.CloseStatusDescription;
        return string.IsNullOrEmpty(description)
            ? $" ({_socket.CloseStatus})"
            : $" ({_socket.CloseStatus}: {description})";
    }

    private async Task ReceiveMessagesAsync(CancellationToken cancellationToken)
    {
        var buffer = new byte[1024 * 4];
        var segment = new ArraySegment<byte>(buffer);
        var message = new MemoryStream();

        try
        {
            while (_socket.CloseStatus == null)
            {
                WebSocketReceiveResult result;
                message.SetLength(0);
                do
                {
                    result = await _socket.ReceiveAsync(segment, cancellationToken);
                    if (result.MessageType == WebSocketMessageType.Close)
                    {
                        await _socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing", cancellationToken);
                        return;
                    }

                    await message.WriteAsync(buffer, 0, result.Count, cancellationToken);
                }
                while (result.EndOfMessage == false);

                var serverEvent = JsonSerializer.Deserialize<AudioLiveServerEvent>(
                    Encoding.UTF8.GetString(message.ToArray()),
                    DashScopeDefaults.SerializationOptions);
                if (serverEvent is null)
                {
                    continue;
                }

                // the gateway answers the event of a model it does not serve with the error body
                // of the HTTP api instead of an event: it becomes an error event like any other
                if (serverEvent.IsGatewayError())
                {
                    serverEvent = serverEvent with
                    {
                        Type = "error",
                        Error = new AudioLiveError { Code = serverEvent.Code, Message = serverEvent.Message }
                    };
                }

                await _eventOutput.Writer.WriteAsync(serverEvent, cancellationToken);
                HandleEvent(serverEvent);
            }
        }
        catch
        {
            // the connection is gone or the session is being disposed, the outputs end below
        }
        finally
        {
            CompleteOutputs();
        }
    }

    private void HandleEvent(AudioLiveServerEvent serverEvent)
    {
        switch (serverEvent.Type)
        {
            case "session.created":
                _sessionCreatedSignal.TrySetResult(serverEvent.Session!);
                break;
            case "session.updated":
                _sessionUpdatedSignal.TrySetResult(serverEvent.Session!);
                break;
            case "session.input_audio.muted":
                _mutedSignal.TrySetResult(serverEvent);
                break;
            case "session.input_audio.unmuted":
                _unmutedSignal.TrySetResult(serverEvent);
                break;
            case "session.thinking.appended":
                CompleteAppended(_thinkingWait, serverEvent);
                break;
            case "session.instructions.appended":
                CompleteAppended(_instructionsWait, serverEvent);
                break;
            case "session.commentary.appended":
                CompleteAppended(_commentaryWait, serverEvent);
                break;
            case "response.event":
                if (serverEvent.Event?.Type == "response.completed")
                {
                    _backendCompletedSignal.TrySetResult(serverEvent);
                }

                break;
            case "session.closed":
                _closedSignal.TrySetResult(serverEvent);
                CompleteOutputs();
                break;
            case "session.output_audio.delta":
                WriteAudio(serverEvent.Delta);
                break;
            case "error":
                _errorSignal.TrySetResult(ToError(serverEvent));
                break;
        }
    }

    private static void CompleteAppended(AppendedWait? wait, AudioLiveServerEvent serverEvent)
    {
        if (wait != null
            && (wait.ClientEventId is null || wait.ClientEventId == serverEvent.ClientEventId))
        {
            wait.Signal.TrySetResult(serverEvent);
        }
    }

    private static DashScopeError ToError(AudioLiveServerEvent errorEvent)
        => new()
        {
            Code = errorEvent.Error?.Code ?? errorEvent.Error?.Type ?? string.Empty,
            Message = errorEvent.Error?.Message ?? string.Empty,
            // only the answer of the gateway names the request
            RequestId = errorEvent.RequestId ?? string.Empty
        };

    private void WriteAudio(string? delta)
    {
        if (string.IsNullOrEmpty(delta))
        {
            return;
        }

        _audioOutput.Writer.TryWrite(Convert.FromBase64String(delta));
    }

    private void CompleteOutputs()
    {
        _eventOutput.Writer.TryComplete();
        _audioOutput.Writer.TryComplete();

        // fail the waits in flight instead of leaving them pending forever; exactly once, because
        // the receive loop may still get here after Dispose cancelled the token and disposed the source
        if (Interlocked.Exchange(ref _endedSignalled, 1) == 0)
        {
            _ended.Cancel();
        }
    }

    private void Dispose(bool disposing)
    {
        if (disposing)
        {
            _socket.Dispose();
            CompleteOutputs();
            _ended.Dispose();
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Dispose(true);
    }

    /// <summary>
    /// The acknowledgement of an appended client event, matched by the event_id of the request.
    /// A null ClientEventId matches the first acknowledgement in flight.
    /// </summary>
    private sealed class AppendedWait
    {
        public AppendedWait() => Signal = NewSignal<AudioLiveServerEvent>();

        public string? ClientEventId { get; init; }

        public TaskCompletionSource<AudioLiveServerEvent> Signal { get; }
    }
}
