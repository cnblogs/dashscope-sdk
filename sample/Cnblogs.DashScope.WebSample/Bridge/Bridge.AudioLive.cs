using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Runtime.InteropServices.JavaScript;
using System.Text.Json.Nodes;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.WebSample.Models;

namespace Cnblogs.DashScope.WebSample;

// Live voice agent (qwen-audio-3.1-live): one websocket session per operation. The microphone
// audio arrives from the browser capture loop, the reply audio and the events are pumped to the
// callback. The app side of the agent runs here as well: the frontend function the model asks
// for, and the tasks it delegates in the client mode. Its activity travels in event envelopes:
//   { "type": "event", "eventType": "delegation",  "data": { "delegationId", "summary" } }  the frontend model handed a task over
//   { "type": "event", "eventType": "feedback",    "data": { "kind", "content" } }  a progress or a result the app reported, the server accepted it
//   { "type": "event", "eventType": "tool_call",   "data": { "id", "name", "arguments" } }  the frontend model asked for a function
//   { "type": "event", "eventType": "tool_result", "data": { "name", "result" } }  its result, written back
//   { "type": "event", "eventType": "backend", "data": { "status", "progress"?, "code"?, "message"? } }  a task of the backend model: running, completed or failed
// The text of the backend model (responses mode) arrives in delta envelopes like the one of a
// text generation, { type: "delta", reasoning } and { type: "delta", content }.
internal static partial class Bridge
{
    // the entry model of the live api, the frontend model is a member of the session configuration
    private const string AudioLiveModel = "qwen-audio-3.1-live";
    // the frontend model of a duplex conversation, the others detect the turns themselves
    private const string AudioLiveDuplexModel = "qwen-audio-4.0-realtime-preview";
    // the backend model of the responses delegation mode and its task instructions
    private const string AudioLiveBackendInstructions =
        "根据单价和数量计算总价，返回金额和币种。缺少必要条件时，说明缺少哪一项。";

    // 3200 bytes are 100 ms of 16 kHz 16 bit mono pcm: the microphone chunks are sent in frames
    // of this size, at the pace they are recorded
    private const int AudioLiveFrameSize = 3200;
    // a sample above this amplitude is speech: a duplex model streams silence while it listens
    private const short AudioLiveSpeechLevel = 300;

    // the sample inventory of the lookup_stock function
    private static readonly (string Name, int Stock)[] AudioLiveInventory =
    [
        ("折叠伞", 7),
        ("马克杯", 23),
        ("双肩包", 0),
        ("雨衣", 42)
    ];

    private static readonly ConcurrentDictionary<string, AudioLiveChat> AudioLiveChats = new();

    /// <summary>
    /// Open a live voice agent session and pump everything to <paramref name="onChunk"/>:
    /// <c>{ type: "started" }</c> once the session configuration was confirmed,
    /// <c>{ type: "audio", audioBase64, speaking }</c> (pcm 24k 16-bit mono; speaking tells
    /// whether the chunk carries speech), <c>{ type: "event", eventType, ... }</c> for the
    /// transcripts (<c>session.input_transcript.delta</c> / <c>session.output_transcript.delta</c>
    /// with <c>delta</c>), the mute confirmations (<c>session.input_audio.muted</c> /
    /// <c>unmuted</c>), the agent activity (delegation, feedback, tool_call, tool_result,
    /// backend), the usage (<c>usage</c>, data <c>{ seconds }</c>) and the end (<c>closed</c>,
    /// data <c>{ reason, seconds }</c>), then <c>{ type: "done" }</c> when the session is over.
    /// An <c>error</c> event of the server after the start is an <c>eventType: "error"</c> event
    /// with data <c>{ code, message }</c>: the session usually stays up.
    /// </summary>
    /// <param name="requestJson">
    /// The request: <c>{ model, voice, delegation, instructions? }</c>. The model is the frontend
    /// model, a duplex conversation with qwen-audio-4.0-realtime-preview or turn detection by the
    /// server with qwen-audio-3.1-realtime-flash. The delegation is client (the app executes the
    /// tasks, through <c>lookup_stock</c> and the delegated task answers of this bridge) or
    /// responses (the backend model qwen4-max does).
    /// </param>
    /// <param name="operationId">The id of the operation, used by <see cref="SendAudioLiveAudioAsync"/>,
    /// <see cref="SetAudioLiveMutedAsync"/>, <see cref="StopAudioLiveAsync"/> and <see cref="Cancel"/>.</param>
    /// <param name="onChunk">The callback receiving the envelopes.</param>
    [JSExport]
    internal static async Task StartAudioLiveAsync(
        string requestJson,
        string operationId,
        [JSMarshalAs<JSType.Function<JSType.String>>] Action<string> onChunk)
    {
        var request = Deserialize<AudioLiveRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        AudioLiveSocketSession? session = null;
        try
        {
            try
            {
                session = await Client.CreateAudioLiveSocketSessionAsync(
                    AudioLiveModel,
                    cancellationToken: cancellationToken);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                // the handshake of a browser reports no status, and the message of the runtime
                // names a resource key only: say what the endpoint needs instead
                throw new InvalidOperationException(
                    $"Connecting to the live endpoint failed ({exception.Message}). Qwen-Audio-Live is served on the workspace domain of cn-beijing only: configure a workspace id and an api key created in it.",
                    exception);
            }

            var responses = request.Delegation == "responses";
            await session.UpdateSessionAsync(
                new AudioLiveSession
                {
                    Model = request.Model,
                    Voice = request.Voice,
                    Instructions = string.IsNullOrWhiteSpace(request.Instructions) ? null : request.Instructions,
                    TurnDetection = new AudioLiveTurnDetection
                    {
                        Type = request.Model == AudioLiveDuplexModel ? "duplex" : "server_vad"
                    },
                    Delegation = responses
                        ? new AudioLiveDelegation
                        {
                            Type = "responses",
                            Responses = new AudioLiveDelegationResponses
                            {
                                Model = "qwen4-max",
                                Instructions = AudioLiveBackendInstructions
                            }
                        }
                        : new AudioLiveDelegation { Type = "client" },
                    // the frontend functions the app executes, see the session.event events
                    Tools = responses
                        ? null
                        : [AudioLiveStockDefinition()]
                },
                cancellationToken);

            var chat = new AudioLiveChat(session, responses);
            AudioLiveChats[operationId] = chat;

            // the server takes the audio once the session.update was confirmed
            onChunk(Serialize(new { type = "started" }));

            var events = PumpAudioLiveEventsAsync(chat, onChunk, cancellationToken);
            var audio = PumpAudioLiveAudioAsync(chat, onChunk, cancellationToken);
            await Task.WhenAll(events, audio);
            onChunk(Serialize(new { type = "done" }));
        }
        catch (OperationCanceledException)
        {
            onChunk(Serialize(new { type = "cancelled" }));
        }
        catch (Exception exception)
        {
            onChunk(Serialize(new { type = "error", message = Describe(exception) }));
        }
        finally
        {
            AudioLiveChats.TryRemove(operationId, out _);
            EndOperation(operationId);
            session?.Dispose();
        }
    }

    /// <summary>
    /// Feed one pcm chunk (base64 of 16 kHz 16-bit mono) into the session. The chunks are sent
    /// on in frames of 100 ms, at the pace they are recorded: the server consumes the audio in
    /// real time and drops a burst. Nothing goes out while the input is muted.
    /// </summary>
    /// <param name="operationId">The id of the session started by <see cref="StartAudioLiveAsync"/>.</param>
    /// <param name="audioBase64">The base64 of one 16 kHz 16-bit mono pcm chunk.</param>
    [JSExport]
    internal static async Task SendAudioLiveAudioAsync(string operationId, string audioBase64)
    {
        if (AudioLiveChats.TryGetValue(operationId, out var chat) == false || chat.Muted)
        {
            return;
        }

        foreach (var frame in chat.Buffer(Convert.FromBase64String(audioBase64)))
        {
            await chat.Session.AppendAudioAsync(frame);
        }
    }

    /// <summary>
    /// Mute or unmute the input with a session.input_audio.mute / unmute event and wait for its
    /// acknowledgement, the muted / unmuted event of the stream tells the page the new state.
    /// A muted session gets no microphone audio: it stays in the browser.
    /// </summary>
    /// <param name="operationId">The id of the session started by <see cref="StartAudioLiveAsync"/>.</param>
    /// <param name="muted">Whether the input is muted.</param>
    [JSExport]
    internal static async Task SetAudioLiveMutedAsync(string operationId, bool muted)
    {
        if (AudioLiveChats.TryGetValue(operationId, out var chat) == false)
        {
            return;
        }

        chat.Muted = muted;
        if (muted)
        {
            chat.DropBuffered();
        }

        try
        {
            if (muted)
            {
                await chat.Session.MuteInputAudioAsync();
            }
            else
            {
                await chat.Session.UnmuteInputAudioAsync();
            }
        }
        catch
        {
            // the server did not confirm it, the input stays as it was
            chat.Muted = muted == false;
            throw;
        }
    }

    /// <summary>
    /// End the session with a session.close event and wait for its session.closed answer, which
    /// carries the usage and ends the stream with a done event. The server may drop the
    /// connection instead of answering: then the socket is closed from here, the stream ends the
    /// same way.
    /// </summary>
    /// <param name="operationId">The id of the session started by <see cref="StartAudioLiveAsync"/>.</param>
    [JSExport]
    internal static async Task StopAudioLiveAsync(string operationId)
    {
        if (AudioLiveChats.TryRemove(operationId, out var chat) == false)
        {
            return;
        }

        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            await chat.Session.CloseAsync(timeout.Token);
        }
        catch (Exception)
        {
            chat.Session.Dispose();
        }
    }

    private static AudioLiveTool AudioLiveStockDefinition()
        => new(
            "function",
            "lookup_stock",
            "查询指定商品的库存数量",
            new
            {
                type = "object",
                properties = new { item = new { type = "string", description = "商品名称" } },
                required = new[] { "item" }
            });

    private static async Task PumpAudioLiveEventsAsync(
        AudioLiveChat chat,
        Action<string> onChunk,
        CancellationToken cancellationToken)
    {
        await foreach (var serverEvent in chat.Session.GetEventsAsync().WithCancellation(cancellationToken))
        {
            switch (serverEvent.Type)
            {
                case "session.input_transcript.delta":
                case "session.output_transcript.delta":
                    onChunk(Serialize(new
                    {
                        type = "event",
                        eventType = serverEvent.Type,
                        delta = serverEvent.Delta,
                        startMs = serverEvent.StartMs,
                        endMs = serverEvent.EndMs
                    }));
                    break;
                case "session.input_audio.muted":
                case "session.input_audio.unmuted":
                    // the server confirmed a mute or unmute request, the switch of the page follows it
                    onChunk(Serialize(new { type = "event", eventType = serverEvent.Type }));
                    break;
                case "session.delegation.created":
                    // the server may repeat the event of a delegation: answer it once
                    if (serverEvent.EventId is { } eventId && chat.Delegations.Add(eventId))
                    {
                        onChunk(Serialize(new
                        {
                            type = "event",
                            eventType = "delegation",
                            data = new { delegationId = serverEvent.DelegationId, summary = serverEvent.Summary }
                        }));

                        if (chat.Responses == false)
                        {
                            // the app executes the task. It reports in the background, the events keep flowing
                            _ = AudioLiveAnswerDelegationAsync(chat, serverEvent, onChunk, cancellationToken);
                        }
                    }

                    break;
                case "session.event":
                    await AudioLiveAnswerFunctionCallAsync(chat, serverEvent, onChunk, cancellationToken);
                    break;
                case "response.event":
                    AudioLiveForwardBackendEvent(serverEvent.Event, onChunk);
                    break;
                case "session.usage.updated":
                    onChunk(Serialize(new
                    {
                        type = "event",
                        eventType = "usage",
                        data = new { seconds = serverEvent.Usage?.Seconds }
                    }));
                    break;
                case "session.closed":
                    onChunk(Serialize(new
                    {
                        type = "event",
                        eventType = "closed",
                        data = new { reason = serverEvent.Reason, seconds = serverEvent.Usage?.Seconds }
                    }));
                    break;
                case "error":
                    // an error names the client event it answers, the session stays up: report and go on
                    onChunk(Serialize(new
                    {
                        type = "event",
                        eventType = "error",
                        data = new
                        {
                            code = serverEvent.Error?.Code ?? serverEvent.Code,
                            message = serverEvent.Error?.Message ?? serverEvent.Message
                        }
                    }));
                    break;
            }
        }
    }

    private static async Task PumpAudioLiveAudioAsync(
        AudioLiveChat chat,
        Action<string> onChunk,
        CancellationToken cancellationToken)
    {
        await foreach (var chunk in chat.Session.GetAudioChunksAsync().WithCancellation(cancellationToken))
        {
            onChunk(Serialize(new
            {
                type = "audio",
                audioBase64 = Convert.ToBase64String(chunk.Span),
                speaking = AudioLiveIsSpeech(chunk.Span)
            }));
        }
    }

    /// <summary>
    /// Answers a delegated task in the client mode: reports a progress with
    /// session.thinking.append, then the result with session.commentary.append, and reports each
    /// acknowledgement to the page. The sample app has no business system behind it, the result
    /// is a fixed text.
    /// </summary>
    private static async Task AudioLiveAnswerDelegationAsync(
        AudioLiveChat chat,
        AudioLiveServerEvent delegation,
        Action<string> onChunk,
        CancellationToken cancellationToken)
    {
        if (delegation.DelegationId is not { } delegationId)
        {
            return;
        }

        var thinking = $"正在处理：{delegation.Summary}";
        var commentary = "这是网页示例的演示结果：示例应用没有接入业务系统，任务已按演示处理完成。";
        try
        {
            await chat.Session.AppendThinkingAsync(delegationId, thinking, cancellationToken: cancellationToken);
            onChunk(Serialize(new { type = "event", eventType = "feedback", data = new { kind = "thinking", content = thinking } }));
            await chat.Session.AppendCommentaryAsync(delegationId, commentary, cancellationToken: cancellationToken);
            onChunk(Serialize(new { type = "event", eventType = "feedback", data = new { kind = "commentary", content = commentary } }));
        }
        catch (Exception exception)
        {
            AudioLiveReportAgentError(exception, onChunk, cancellationToken);
        }
    }

    /// <summary>
    /// Runs the frontend function the session.event event carries and writes its result back with
    /// a session.item.create event. The frontend model announces a call twice, in a
    /// response.output_item.added and in a response.output_item.done event: it runs once.
    /// </summary>
    private static async Task AudioLiveAnswerFunctionCallAsync(
        AudioLiveChat chat,
        AudioLiveServerEvent serverEvent,
        Action<string> onChunk,
        CancellationToken cancellationToken)
    {
        // the call of an added event carries its arguments already, an empty one is skipped for its done event
        var call = serverEvent.Event?.Item;
        if (call is not { Type: "function_call", Arguments: { Length: > 0 } } || string.IsNullOrEmpty(call.CallId))
        {
            return;
        }

        if (chat.Calls.Add(call.CallId) == false)
        {
            return;
        }

        var result = call.Name == "lookup_stock"
            ? AudioLiveStock(call.Arguments)
            : $"no sample implementation for '{call.Name}'";
        onChunk(Serialize(new
        {
            type = "event",
            eventType = "tool_call",
            data = new { id = call.CallId, name = call.Name, arguments = call.Arguments }
        }));
        try
        {
            await chat.Session.CreateItemAsync(
                new AudioLiveItem { Type = "function_call_output", CallId = call.CallId, Output = result },
                cancellationToken);
            onChunk(Serialize(new { type = "event", eventType = "tool_result", data = new { name = call.Name, result } }));
        }
        catch (Exception exception)
        {
            AudioLiveReportAgentError(exception, onChunk, cancellationToken);
        }
    }

    /// <summary>
    /// Reports that the app failed to write something back. The server answers an event it
    /// rejects with an error event, which reaches the log on its own: only a failure of the
    /// connection itself is reported here, and not once the session ended.
    /// </summary>
    private static void AudioLiveReportAgentError(
        Exception exception,
        Action<string> onChunk,
        CancellationToken cancellationToken)
    {
        if (exception is OperationCanceledException || cancellationToken.IsCancellationRequested)
        {
            return;
        }

        if (exception is not DashScopeException)
        {
            onChunk(Serialize(new
            {
                type = "event",
                eventType = "error",
                data = new { code = "send_failed", message = Describe(exception) }
            }));
        }
    }

    private static string AudioLiveStock(string arguments)
    {
        var item = TextToolsStringArgument(arguments, "item") ?? string.Empty;
        foreach (var (name, stock) in AudioLiveInventory)
        {
            if (item.Contains(name, StringComparison.OrdinalIgnoreCase))
            {
                return Serialize(new { stock });
            }
        }

        return Serialize(new { stock = (int?)null, note = "示例库存里没有这件商品" });
    }

    /// <summary>
    /// Forwards what the page shows of a task of the backend model (responses delegation): its
    /// text as it streams, its progress while it runs, and how it ended.
    /// </summary>
    private static void AudioLiveForwardBackendEvent(AudioLiveEventPayload? backendEvent, Action<string> onChunk)
    {
        switch (backendEvent?.Type)
        {
            case "response.reasoning_text.delta":
                onChunk(Serialize(new { type = "delta", reasoning = backendEvent.Delta }));
                break;
            case "response.output_text.delta":
                onChunk(Serialize(new { type = "delta", content = backendEvent.Delta }));
                break;
            case "task.updated":
                // the end of a task is its delegation.completed event, which follows
                if (backendEvent.TaskStatus == "running")
                {
                    AudioLiveReportBackend("running", backendEvent.Progress, null, null, onChunk);
                }

                break;
            case "delegation.completed":
                var failure = AudioLiveBackendFailure(backendEvent);
                AudioLiveReportBackend(backendEvent.Status, null, failure.Code, failure.Message, onChunk);
                break;
            case "response.failed":
                failure = AudioLiveBackendFailure(backendEvent);
                AudioLiveReportBackend("failed", null, failure.Code, failure.Message, onChunk);
                break;
        }
    }

    private static void AudioLiveReportBackend(
        string? status,
        string? progress,
        string? code,
        string? message,
        Action<string> onChunk)
        => onChunk(Serialize(new
        {
            type = "event",
            eventType = "backend",
            data = new { status, progress, code, message }
        }));

    /// <summary>
    /// The code and message of a backend task or generation that failed: a task carries them in
    /// its result, a generation in the error of its response.
    /// </summary>
    private static (string? Code, string? Message) AudioLiveBackendFailure(AudioLiveEventPayload backendEvent)
    {
        var result = backendEvent.Result as JsonObject;
        var error = backendEvent.Response is JsonObject response ? response["error"] as JsonObject : null;
        return (
            AudioLiveText(result?["code"]) ?? AudioLiveText(error?["code"]),
            AudioLiveText(result?["message"]) ?? AudioLiveText(error?["message"]));
    }

    private static string? AudioLiveText(JsonNode? node)
        => node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;

    /// <summary>
    /// Whether a pcm chunk carries speech, read off every 16th sample: the silence a duplex
    /// model streams while it listens is below the level.
    /// </summary>
    private static bool AudioLiveIsSpeech(ReadOnlySpan<byte> pcm)
    {
        for (var i = 0; i + 1 < pcm.Length; i += 32)
        {
            if (Math.Abs(BinaryPrimitives.ReadInt16LittleEndian(pcm.Slice(i, 2))) > AudioLiveSpeechLevel)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// A live voice agent session with the state of its app side: who executes the delegated
    /// tasks, whether the microphone is muted, the audio buffered to full frames, and the calls
    /// and delegations answered so far.
    /// </summary>
    private sealed class AudioLiveChat
    {
        private readonly byte[] _frame = new byte[AudioLiveFrameSize];
        private int _buffered;

        public AudioLiveChat(AudioLiveSocketSession session, bool responses)
        {
            Session = session;
            Responses = responses;
        }

        public AudioLiveSocketSession Session { get; }

        /// <summary>
        /// Whether the backend model executes the delegated tasks, otherwise the app does.
        /// </summary>
        public bool Responses { get; }

        /// <summary>
        /// Whether the input is muted: the microphone audio is dropped instead of buffered.
        /// </summary>
        public bool Muted { get; set; }

        /// <summary>The call ids of the frontend function calls answered so far.</summary>
        public HashSet<string> Calls { get; } = new();

        /// <summary>The event ids of the delegations answered so far.</summary>
        public HashSet<string> Delegations { get; } = new();

        /// <summary>Drops the audio recorded before the input was muted.</summary>
        public void DropBuffered() => _buffered = 0;

        /// <summary>
        /// Buffers a microphone chunk and hands out the frames of 100 ms it completes, each one
        /// valid until the next is asked for.
        /// </summary>
        public IEnumerable<ReadOnlyMemory<byte>> Buffer(ReadOnlyMemory<byte> audio)
        {
            var offset = 0;
            while (offset < audio.Length)
            {
                var count = Math.Min(audio.Length - offset, _frame.Length - _buffered);
                audio.Span.Slice(offset, count).CopyTo(_frame.AsSpan(_buffered));
                _buffered += count;
                offset += count;
                if (_buffered == _frame.Length)
                {
                    _buffered = 0;
                    yield return _frame;
                }
            }
        }
    }
}
