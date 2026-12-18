using System.Collections.Concurrent;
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
/// PCM16LE, the replies come back through <see cref="GetAudioAsync"/> and the transcripts
/// through the events), mute and unmute the input with <see cref="MuteInputAudioAsync"/> and
/// <see cref="UnmuteInputAudioAsync"/>, talk in text or write a function call result back with
/// <see cref="CreateItemAsync"/>, drive a delegated task with <see cref="AppendThinkingAsync"/>,
/// <see cref="AppendInstructionAsync"/> and <see cref="AppendCommentaryAsync"/>, start a backend
/// generation with <see cref="CreateResponseItemAsync"/> and <see cref="CreateResponseAsync"/>,
/// and end the session with <see cref="CloseAsync"/>. Create it with
/// <see cref="IDashScopeClient.CreateAudioLiveSocketSessionAsync"/>, which connects the
/// underlying websocket and waits for the session.created event.
/// </summary>
public sealed class AudioLiveSocketSession : IDisposable
{
    private const int ChunkSize = 3200;

    // the key of the wait for the session.created event: it answers no client event
    private const string HandshakeWaitId = "";

    // the server rejects the members of its own echo in a session.update with an invalid_value
    // error, so a session received from a server event goes back without them
    private static readonly string[] ServerOnlySessionMembers =
    {
        "id", "object", "status", "model_inference", "input_audio_transcription", "tts", "revision",
        "debug_stats", "audio_processing"
    };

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
    // the methods waiting for the answer of their client event, keyed by the event_id of it
    private readonly ConcurrentDictionary<string, PendingWait> _pendingWaits = new();
    private int _endedSignalled;
    private TaskCompletionSource<AudioLiveSession> _sessionCreatedSignal = NewSignal<AudioLiveSession>();
    private TaskCompletionSource<AudioLiveSession> _sessionUpdatedSignal = NewSignal<AudioLiveSession>();
    private TaskCompletionSource<AudioLiveServerEvent> _closedSignal = NewSignal<AudioLiveServerEvent>();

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
        // the gateway answers the handshake of a model it does not serve with an error instead
        // of the session.created event, it names no client event: it fails every wait in flight
        var wait = new PendingWait();
        _pendingWaits[HandshakeWaitId] = wait;
        _ = ReceiveMessagesAsync(cancellationToken);
        try
        {
            return await WaitAsync(_sessionCreatedSignal, "session.created", wait.Error, cancellationToken);
        }
        finally
        {
            _pendingWaits.TryRemove(HandshakeWaitId, out _);
        }
    }

    /// <summary>
    /// Send a session.update event and wait for the session.updated confirmation, which echoes
    /// the applied configuration - with the transport of the media connection to negotiate for
    /// the rtc and aoq transports. In the plain websocket mode the session is ready for the
    /// audio once it arrives. A session received from a server event can be handed back with
    /// the changes of the moment: the members only the server sets are left out of the event.
    /// </summary>
    /// <param name="session">The session configuration to apply.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The applied session configuration returned by the server.</returns>
    /// <exception cref="DashScopeException">Throws when the server rejects the configuration.
    /// The connection stays up, but create a new session for the next attempt.</exception>
    public async Task<AudioLiveSession> UpdateSessionAsync(
        AudioLiveSession session,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);
        _sessionUpdatedSignal = NewSignal<AudioLiveSession>();
        var sessionJson = JsonSerializer.SerializeToNode(session, DashScopeDefaults.SerializationOptions)!;
        foreach (var member in ServerOnlySessionMembers)
        {
            sessionJson.AsObject().Remove(member);
        }

        var clientEventId = NewEventId();
        return await SendEventAsync(
            new Dictionary<string, JsonNode?>
            {
                ["event_id"] = clientEventId,
                ["type"] = "session.update",
                ["session"] = sessionJson
            },
            clientEventId,
            "session.updated",
            _sessionUpdatedSignal,
            cancellationToken);
    }

    /// <summary>
    /// Send a frame of input audio in a session.input_audio.append event, 16 kHz 16 bit mono
    /// PCM16LE in the plain websocket mode. The server sends no acknowledgement for it. It
    /// consumes the audio in real time: send the frames at the pace of a microphone, e.g.
    /// 3200 bytes every 100 ms - a burst is dropped. Keep the stream going with silence for a
    /// server_vad to finish the turn, the way a live microphone does.
    /// </summary>
    /// <param name="audio">The audio chunk, e.g. 3200 bytes (100 ms).</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    public Task AppendAudioAsync(ReadOnlyMemory<byte> audio, CancellationToken cancellationToken = default)
        => SendEventAsync(
            new { event_id = NewEventId(), type = "session.input_audio.append", audio = Convert.ToBase64String(audio.Span) },
            cancellationToken);

    /// <summary>
    /// Append input audio, reading the stream in 3200 byte chunks (100 ms of 16 kHz 16 bit mono
    /// pcm) and sending them as fast as they read. That suits a live microphone stream; a
    /// recording has to be paced by the caller, see
    /// <see cref="AppendAudioAsync(ReadOnlyMemory{byte}, CancellationToken)"/> for the pace the
    /// server consumes the audio at.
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
    public Task<AudioLiveServerEvent> MuteInputAudioAsync(CancellationToken cancellationToken = default)
    {
        var clientEventId = NewEventId();
        return SendEventAsync(
            new Dictionary<string, JsonNode?> { ["event_id"] = clientEventId, ["type"] = "session.input_audio.mute" },
            clientEventId,
            "session.input_audio.muted",
            cancellationToken);
    }

    /// <summary>
    /// Unmute the input audio and wait for the session.input_audio.unmuted acknowledgement.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The acknowledgement event.</returns>
    public Task<AudioLiveServerEvent> UnmuteInputAudioAsync(CancellationToken cancellationToken = default)
    {
        var clientEventId = NewEventId();
        return SendEventAsync(
            new Dictionary<string, JsonNode?> { ["event_id"] = clientEventId, ["type"] = "session.input_audio.unmute" },
            clientEventId,
            "session.input_audio.unmuted",
            cancellationToken);
    }

    /// <summary>
    /// Write an item into the session with a session.item.create event: a user message to talk
    /// in text, or a function_call_output to hand the result of a frontend function call over.
    /// The frontend model asks for the call through session.event events whose inner events
    /// carry the function call item, in a response.output_item.added and in a
    /// response.output_item.done one. qwen-audio-4.0-realtime-preview sends the complete
    /// arguments with both; qwen-audio-3.1-realtime-flash sends them empty with the added one
    /// and streams them in response.function_call_arguments.delta events. Run the call once
    /// its arguments are complete - the done event is the safe place - and once per CallId,
    /// see <see cref="AudioLiveFunctionCallItem"/>: the server rejects a result written back
    /// before the arguments are complete with an invalid_value error event. The server sends
    /// no acknowledgement for the event, an error event answers an item it rejects; the
    /// effect arrives through the events (the replies, the transcripts).
    /// </summary>
    /// <param name="item">The item to create.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    public Task CreateItemAsync(AudioLiveItem item, CancellationToken cancellationToken = default)
        => SendEventAsync(
            new { event_id = NewEventId(), type = "session.item.create", item },
            cancellationToken);

    /// <summary>
    /// Report the progress of a delegated task with a session.thinking.append event and wait for
    /// the session.thinking.appended acknowledgement, which echoes the event_id of the request
    /// in its ClientEventId. The delegationId comes from the session.delegation.created event
    /// that handed the task over - the server rejects any other id. The duplex frontend model
    /// keeps streaming audio while a task is pending, so do not wait for its audio to pause
    /// before reporting.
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
    public Task<AudioLiveServerEvent> AppendThinkingAsync(
        string delegationId,
        string content,
        double? startMs = null,
        double? endMs = null,
        CancellationToken cancellationToken = default)
        => AppendAsync(
            "session.thinking.append",
            "session.thinking.appended",
            new (string Name, JsonNode? Value)[]
            {
                ("delegation_id", delegationId),
                ("content", content),
                ("start_ms", startMs),
                ("end_ms", endMs)
            },
            cancellationToken);

    /// <summary>
    /// Ask the frontend model to get supplementary information from the user with a
    /// session.instruction.append event and wait for the session.instructions.appended
    /// acknowledgement, which echoes the event_id of the request in its ClientEventId. The
    /// frontend model asks its question; once the user answered, a later
    /// session.delegation.created event hands the task over again (with a new
    /// <see cref="AudioLiveServerEvent.DelegationId"/> and the answers in its Supplements when
    /// it carries any) - report the result with the id of that event.
    /// </summary>
    /// <param name="delegationId">The id of the delegated task.</param>
    /// <param name="content">The information to get from the user.</param>
    /// <param name="startMs">Where the question starts on the session timeline, in
    /// milliseconds. Optional, paired with <paramref name="endMs"/>; both have to be finite and
    /// non-negative, the end must not be before the start.</param>
    /// <param name="endMs">Where the question ends on the session timeline, in milliseconds.
    /// See <paramref name="startMs"/>.</param>
    /// <param name="taskId">The id of the task, usually left out.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The acknowledgement event.</returns>
    public Task<AudioLiveServerEvent> AppendInstructionAsync(
        string delegationId,
        string content,
        double? startMs = null,
        double? endMs = null,
        string? taskId = null,
        CancellationToken cancellationToken = default)
        => AppendAsync(
            "session.instruction.append",
            "session.instructions.appended",
            new (string Name, JsonNode? Value)[]
            {
                ("delegation_id", delegationId),
                ("task_id", taskId),
                ("content", content),
                ("start_ms", startMs),
                ("end_ms", endMs)
            },
            cancellationToken);

    /// <summary>
    /// Report the result of a delegated task, or submit a user text, with a
    /// session.commentary.append event and wait for the session.commentary.appended
    /// acknowledgement, which echoes the event_id of the request in its ClientEventId.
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
    public Task<AudioLiveServerEvent> AppendCommentaryAsync(
        string? delegationId = null,
        string? content = null,
        double? startMs = null,
        double? endMs = null,
        JsonNode? error = null,
        CancellationToken cancellationToken = default)
        => AppendAsync(
            "session.commentary.append",
            "session.commentary.appended",
            new (string Name, JsonNode? Value)[]
            {
                ("delegation_id", delegationId),
                ("content", content),
                ("start_ms", startMs),
                ("end_ms", endMs),
                ("error", error)
            },
            cancellationToken);

    /// <summary>
    /// Add a backend input with a response.item.create event (the responses delegation mode):
    /// a user message, or a function_call_output answering the call of an inner event - take
    /// its CallId from the response.event event that carries the function call item. Trigger
    /// the generation with <see cref="CreateResponseAsync"/> afterwards. The server sends no
    /// acknowledgement for the event, an error event answers an item it rejects. The service
    /// rejected a function_call_output for a call of the backend model at the time of writing
    /// (an invalid_value error event).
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
    /// response.event events of the generation echo the event_id of the request in their
    /// ClientEventId and arrive on <see cref="GetEventsAsync"/> as they come, the ones of the
    /// tasks the frontend model delegated by itself carry a delegation_id instead and do not
    /// end this wait. A generation whose backend model asks for a function call ends with the
    /// function call item in a response.output_item.done event and with its response.completed
    /// as well.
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
        var clientEventId = NewEventId();
        var clientEvent = new Dictionary<string, JsonNode?>
        {
            ["event_id"] = clientEventId,
            ["type"] = "response.create"
        };
        if (response is not null)
        {
            clientEvent["response"] = response;
        }

        // answered by the echoed event_id only: the response.completed of a delegated task
        // carries a delegation_id and no client_event_id
        return await SendEventAsync(clientEvent, clientEventId, null, cancellationToken);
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
        var clientEventId = NewEventId();
        return await SendEventAsync(
            new Dictionary<string, JsonNode?> { ["event_id"] = clientEventId, ["type"] = "session.close" },
            clientEventId,
            "session.closed",
            _closedSignal,
            cancellationToken);
    }

    /// <summary>
    /// Get the server event stream. Every event is also delivered here, including the ones
    /// that the send methods of this session wait for internally.
    /// </summary>
    public IAsyncEnumerable<AudioLiveServerEvent> GetEventsAsync() => _eventOutput.Reader.ReadAllAsync();

    /// <summary>
    /// Get the reply audio of the frontend model as a continuous byte stream, one byte at a
    /// time, decoded from the base64 payloads of the session.output_audio.delta events (24 kHz
    /// 16 bit mono pcm). The stream ends with the session, and a duplex frontend model streams
    /// audio (silence) while a delegated task is pending: read it in the background instead of
    /// waiting for it to end. Read <see cref="GetAudioChunksAsync"/> to get it in chunks.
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

    private Task<AudioLiveServerEvent> AppendAsync(
        string eventType,
        string acknowledgement,
        (string Name, JsonNode? Value)[] members,
        CancellationToken cancellationToken)
    {
        var clientEvent = new Dictionary<string, JsonNode?>
        {
            ["event_id"] = NewEventId(),
            ["type"] = eventType
        };
        foreach (var (name, value) in members)
        {
            // the optional members stay out when unset
            if (value is not null)
            {
                clientEvent[name] = value;
            }
        }

        return SendEventAsync(clientEvent, (string)clientEvent["event_id"]!, acknowledgement, cancellationToken);
    }

    /// <summary>
    /// Sends a client event and waits for the server event of <paramref name="eventName"/> that
    /// answers it, which <see cref="HandleEvent"/> hands to the <paramref name="signal"/> of
    /// the session.
    /// </summary>
    private async Task<TResult> SendEventAsync<TResult>(
        Dictionary<string, JsonNode?> clientEvent,
        string clientEventId,
        string eventName,
        TaskCompletionSource<TResult> signal,
        CancellationToken cancellationToken)
    {
        var wait = new PendingWait();
        _pendingWaits[clientEventId] = wait;
        try
        {
            await SendEventAsync(clientEvent, cancellationToken);
            return await WaitAsync(signal, eventName, wait.Error, cancellationToken);
        }
        finally
        {
            _pendingWaits.TryRemove(clientEventId, out _);
        }
    }

    /// <summary>
    /// Sends a client event and waits for the server event answering it, which echoes the
    /// event_id of it in its ClientEventId. <paramref name="answerType"/> is the type of that
    /// event, null when only the echoed event_id tells it (the response.completed of a
    /// response.create).
    /// </summary>
    private async Task<AudioLiveServerEvent> SendEventAsync(
        Dictionary<string, JsonNode?> clientEvent,
        string clientEventId,
        string? answerType,
        CancellationToken cancellationToken)
    {
        var wait = new PendingWait { AnswerType = answerType, Answer = NewSignal<AudioLiveServerEvent>() };
        _pendingWaits[clientEventId] = wait;
        try
        {
            await SendEventAsync(clientEvent, cancellationToken);
            return await WaitAsync(wait.Answer!, answerType ?? "response.completed", wait.Error, cancellationToken);
        }
        finally
        {
            _pendingWaits.TryRemove(clientEventId, out _);
        }
    }

    private async Task<TResult> WaitAsync<TResult>(
        TaskCompletionSource<TResult> signal,
        string eventName,
        TaskCompletionSource<DashScopeError> errorSignal,
        CancellationToken cancellationToken)
    {
        await using var endedRegistration = _ended.Token.Register(
            () => signal.TrySetException(
                new DashScopeException(null, 0, null, $"The audio live session ended{DescribeClose()} before the {eventName} event arrived.")));
        await using var registration = cancellationToken.Register(
            () => signal.TrySetCanceled(cancellationToken));
        // the error event wins even when the connection ends right behind it, its detail is
        // more helpful than "the session ended"
        await Task.WhenAny(signal.Task, errorSignal.Task);
        if (errorSignal.Task.IsCompleted)
        {
            var error = await errorSignal.Task;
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

    /// <summary>
    /// Reads a server message into an event. A message that is no json at all is skipped.
    /// </summary>
    private static AudioLiveServerEvent? ReadServerEvent(string json)
    {
        JsonNode? node;
        try
        {
            node = JsonNode.Parse(json);
        }
        catch (JsonException)
        {
            return null;
        }

        try
        {
            return node.Deserialize<AudioLiveServerEvent>(DashScopeDefaults.SerializationOptions);
        }
        catch (JsonException)
        {
            // a member the model does not read any more (the service added or changed one): the
            // event still reaches the stream, with its type and the raw json, instead of
            // ending the session over it
            var type = (node as JsonObject)?["type"] is JsonValue value && value.TryGetValue<string>(out var name)
                ? name
                : null;
            return new AudioLiveServerEvent { Type = type, Raw = node };
        }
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

                var serverEvent = ReadServerEvent(Encoding.UTF8.GetString(message.ToArray()));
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
            case "session.input_audio.unmuted":
            case "session.thinking.appended":
            case "session.instructions.appended":
            case "session.commentary.appended":
            case "response.event":
                // the acknowledgements echoing the event_id of their request, and the
                // response.completed that ends a backend generation the app started; the other
                // response.event events answer nothing
                if (serverEvent.Type != "response.event" || serverEvent.Event?.Type == "response.completed")
                {
                    Answer(serverEvent);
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
                Fail(serverEvent);
                break;
        }
    }

    /// <summary>
    /// Completes the wait whose client event the server event answers: it echoes the event_id of
    /// it in the ClientEventId. An append acknowledgement carries none when the request carried
    /// no event_id, then the wait of that acknowledgement type answers.
    /// </summary>
    private void Answer(AudioLiveServerEvent serverEvent)
    {
        PendingWait? wait;
        if (serverEvent.ClientEventId != null)
        {
            _pendingWaits.TryGetValue(serverEvent.ClientEventId, out wait);
        }
        else
        {
            wait = _pendingWaits.Values.FirstOrDefault(
                w => w.AnswerType == serverEvent.Type && w.Answer?.Task.IsCompleted == false);
        }

        wait?.Answer?.TrySetResult(serverEvent);
    }

    /// <summary>
    /// Fails the wait of the client event an error event names in its Error.EventId, an error
    /// that names no event (the answer of the gateway, a server error) fails every wait in
    /// flight. An error that names a client event nobody waits for - an append, an item - reaches
    /// the event stream only: the session stays usable, and the error does not fail the next
    /// wait.
    /// </summary>
    private void Fail(AudioLiveServerEvent errorEvent)
    {
        var error = ToError(errorEvent);
        if (errorEvent.Error?.EventId is { } clientEventId)
        {
            if (_pendingWaits.TryGetValue(clientEventId, out var wait))
            {
                wait.Error.TrySetResult(error);
            }

            return;
        }

        foreach (var wait in _pendingWaits.Values)
        {
            wait.Error.TrySetResult(error);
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
    /// A method waiting for the server to answer its client event, keyed by the event_id of the
    /// client event: an error event naming that event_id fails it.
    /// </summary>
    private sealed class PendingWait
    {
        /// <summary>
        /// The type of the server event answering the client event when the event_id echoed in
        /// the answer does not tell it by itself, null for the response.completed of a
        /// response.create (a delegated task completes the same way).
        /// </summary>
        public string? AnswerType { get; init; }

        /// <summary>
        /// Completes with the answering server event. Null when the answer goes to a signal of
        /// the session instead: the session.created of the handshake, the session.updated and
        /// the session.closed (which also arrives on its own).
        /// </summary>
        public TaskCompletionSource<AudioLiveServerEvent>? Answer { get; init; }

        /// <summary>
        /// Completes with the error event that answers the client event.
        /// </summary>
        public TaskCompletionSource<DashScopeError> Error { get; } = NewSignal<DashScopeError>();
    }
}
