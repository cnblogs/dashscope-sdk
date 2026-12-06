using System.Collections.Concurrent;
using System.Runtime.InteropServices.JavaScript;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.WebSample.Backend.Models;

namespace Cnblogs.DashScope.WebSample.Backend;

internal static partial class Bridge
{
    // One live audio chat session per operation, microphone audio arrives from the browser
    // capture loop while the reply text and audio pump forward to the callback.
    private static readonly ConcurrentDictionary<string, AudioChatSocketSession> AudioChatSessions = new();

    /// <summary>
    /// Open a realtime voice conversation (qwen-audio-3.x-realtime models) and pump everything to
    /// <paramref name="onChunk"/>: <c>{ type: "started" }</c> once the session configuration was
    /// confirmed, <c>{ type: "audio", audioBase64 }</c> (pcm 24k 16-bit mono),
    /// <c>{ type: "event", eventType, delta?, transcript?, text?, interim?, listening? }</c>, then
    /// <c>{ type: "done" }</c> when the socket closes.
    /// </summary>
    /// <param name="requestJson">
    /// The request: <c>{ model, voice?, instructions? }</c>. The server detects the speech turns
    /// itself (server_vad), the user audio goes in through
    /// <see cref="SendAudioChatAudioAsync"/>.
    /// </param>
    /// <param name="operationId">The id of the operation, used by <see cref="SendAudioChatAudioAsync"/>,
    /// <see cref="StopAudioChatAsync"/> and <see cref="Cancel"/>.</param>
    /// <param name="onChunk">The callback receiving the envelopes.</param>
    [JSExport]
    internal static async Task StartAudioChatAsync(
        string requestJson,
        string operationId,
        [JSMarshalAs<JSType.Function<JSType.String>>] Action<string> onChunk)
    {
        var request = Deserialize<AudioChatRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        AudioChatSocketSession? session = null;
        try
        {
            session = await Client.CreateAudioChatSocketSessionAsync(
                request.Model,
                cancellationToken: cancellationToken);
            AudioChatSessions[operationId] = session;
            await session.UpdateSessionAsync(
                new AudioChatSession
                {
                    Voice = request.Voice,
                    Instructions = string.IsNullOrWhiteSpace(request.Instructions) ? null : request.Instructions,
                    // the input transcription the session starts with is kept, configuring one is
                    // a qwen-audio-3.1-realtime-plus feature and ends the sessions of the others
                    TurnDetection = new AudioChatTurnDetection
                    {
                        Type = "server_vad",
                        Threshold = 0.5f,
                        SilenceDurationMs = 500
                    }
                },
                cancellationToken);

            // the server takes input once the session.update was confirmed
            onChunk(Serialize(new { type = "started" }));

            var events = PumpAudioChatEventsAsync(session, onChunk, cancellationToken);
            var audio = PumpAudioChatAudioAsync(session, onChunk, cancellationToken);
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
            AudioChatSessions.TryRemove(operationId, out _);
            EndOperation(operationId);
            session?.Dispose();
        }
    }

    /// <summary>Feed one pcm chunk (base64 of 16 kHz 16-bit mono) into the input buffer.</summary>
    /// <param name="operationId">The id of the session started by <see cref="StartAudioChatAsync"/>.</param>
    /// <param name="audioBase64">The base64 of one 16 kHz 16-bit mono pcm chunk.</param>
    [JSExport]
    internal static async Task SendAudioChatAudioAsync(string operationId, string audioBase64)
    {
        if (AudioChatSessions.TryGetValue(operationId, out var session) == false)
        {
            return;
        }

        var audio = Convert.FromBase64String(audioBase64);
        await session.AppendAudioAsync(audio);
    }

    /// <summary>Close the live session, the stream ends with a done event.</summary>
    /// <param name="operationId">The id of the session started by <see cref="StartAudioChatAsync"/>.</param>
    [JSExport]
    internal static Task StopAudioChatAsync(string operationId)
    {
        if (AudioChatSessions.TryRemove(operationId, out var session) == false)
        {
            return Task.CompletedTask;
        }

        // Closing the socket completes both pumps, the start method unrolls from there.
        session.Dispose();
        return Task.CompletedTask;
    }

    private static async Task PumpAudioChatEventsAsync(
        AudioChatSocketSession session,
        Action<string> onChunk,
        CancellationToken cancellationToken)
    {
        await foreach (var serverEvent in session.GetEventsAsync().WithCancellation(cancellationToken))
        {
            var eventType = serverEvent.Type;
            switch (eventType)
            {
                case "response.audio_transcript.delta":
                    onChunk(Serialize(new { type = "event", eventType, delta = serverEvent.Delta }));
                    break;
                case "response.audio_transcript.done":
                    onChunk(Serialize(new { type = "event", eventType, text = serverEvent.Transcript }));
                    break;
                case "conversation.item.input_audio_transcription.delta":
                    // Text is confirmed so far, Stash the part the next events may still revise
                    onChunk(Serialize(new
                    {
                        type = "event",
                        eventType,
                        transcript = (serverEvent.Text ?? string.Empty) + (serverEvent.Stash ?? string.Empty),
                        interim = true
                    }));
                    break;
                case "conversation.item.input_audio_transcription.completed":
                    onChunk(Serialize(new { type = "event", eventType, transcript = serverEvent.Transcript }));
                    break;
                case "input_audio_buffer.speech_started":
                case "input_audio_buffer.speech_stopped":
                    // the server VAD detected the user's speech, its end commits the turn
                    onChunk(Serialize(new
                    {
                        type = "event",
                        eventType,
                        listening = eventType == "input_audio_buffer.speech_started"
                    }));
                    break;
                case "error":
                    onChunk(Serialize(new
                    {
                        type = "error",
                        message = serverEvent.Error?.Message ?? "Unknown realtime error"
                    }));
                    break;
            }
        }
    }

    private static async Task PumpAudioChatAudioAsync(
        AudioChatSocketSession session,
        Action<string> onChunk,
        CancellationToken cancellationToken)
    {
        await foreach (var chunk in session.GetAudioChunksAsync().WithCancellation(cancellationToken))
        {
            onChunk(Serialize(new { type = "audio", audioBase64 = Convert.ToBase64String(chunk.Span) }));
        }
    }
}
