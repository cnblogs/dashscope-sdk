using System.Collections.Concurrent;
using System.Runtime.InteropServices.JavaScript;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.WebSample.Backend.Models;

namespace Cnblogs.DashScope.WebSample.Backend;

internal static partial class Bridge
{
    // One live omni realtime session per operation, audio and video frames arrive from the
    // browser capture loops while both output pumps forward events to the callback.
    private static readonly ConcurrentDictionary<string, OmniRealtimeSocketSession> VoiceChats = new();

    /// <summary>
    /// Open a realtime voice chat and pump everything to <paramref name="onChunk"/>:
    /// <c>{ type: "started" }</c> once the session configuration was confirmed,
    /// <c>{ type: "audio", audioBase64 }</c> (pcm 24k 16-bit mono),
    /// <c>{ type: "event", eventType, delta?, transcript?, text?, interim?, listening? }</c>, then
    /// <c>{ type: "done" }</c> when the socket closes.
    /// </summary>
    [JSExport]
    internal static async Task StartVoiceChatAsync(
        string requestJson,
        string operationId,
        [JSMarshalAs<JSType.Function<JSType.String>>] Action<string> onChunk)
    {
        var request = Deserialize<VoiceChatRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        OmniRealtimeSocketSession? session = null;
        try
        {
            session = await Client.CreateOmniRealtimeSocketSessionAsync(
                request.Model,
                cancellationToken: cancellationToken);
            VoiceChats[operationId] = session;
            await session.UpdateSessionAsync(
                new OmniRealtimeSession
                {
                    Modalities = ["text", "audio"],
                    Voice = request.Voice,
                    Instructions = string.IsNullOrWhiteSpace(request.Instructions) ? null : request.Instructions,
                    // the input transcription the session starts with is kept: its model differs
                    // per model version, the one of another version ends the session
                    TurnDetection = new OmniRealtimeTurnDetection
                    {
                        Type = "server_vad",
                        Threshold = 0.5f,
                        SilenceDurationMs = 800
                    }
                },
                cancellationToken);

            // the server takes input once the session.update was confirmed
            onChunk(Serialize(new { type = "started" }));

            var events = PumpVoiceChatEventsAsync(session, onChunk, cancellationToken);
            var audio = PumpVoiceChatAudioAsync(session, onChunk, cancellationToken);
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
            VoiceChats.TryRemove(operationId, out _);
            EndOperation(operationId);
            session?.Dispose();
        }
    }

    /// <summary>Feed one pcm chunk (base64 of 16 kHz 16-bit mono) into the input buffer.</summary>
    [JSExport]
    internal static async Task SendVoiceChatAudioAsync(string operationId, string audioBase64)
    {
        if (VoiceChats.TryGetValue(operationId, out var session) == false)
        {
            return;
        }

        var audio = Convert.FromBase64String(audioBase64);
        await session.AppendAudioAsync(audio);
    }

    /// <summary>
    /// Feed one jpeg frame (base64, at most 256 KB, about one frame per second) into the image
    /// buffer, only after the first audio chunk of the turn was sent.
    /// </summary>
    [JSExport]
    internal static async Task SendVoiceChatImageAsync(string operationId, string imageBase64)
    {
        if (VoiceChats.TryGetValue(operationId, out var session) == false)
        {
            return;
        }

        var image = Convert.FromBase64String(imageBase64);
        await session.AppendImageAsync(image);
    }

    /// <summary>Close the live session, the stream ends with a done event.</summary>
    [JSExport]
    internal static Task StopVoiceChatAsync(string operationId)
    {
        if (VoiceChats.TryRemove(operationId, out var session) == false)
        {
            return Task.CompletedTask;
        }

        // Closing the socket completes both pumps, the start method unrolls from there.
        session.Dispose();
        return Task.CompletedTask;
    }

    private static async Task PumpVoiceChatEventsAsync(
        OmniRealtimeSocketSession session,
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

    private static async Task PumpVoiceChatAudioAsync(
        OmniRealtimeSocketSession session,
        Action<string> onChunk,
        CancellationToken cancellationToken)
    {
        await foreach (var chunk in session.GetAudioChunksAsync().WithCancellation(cancellationToken))
        {
            onChunk(Serialize(new { type = "audio", audioBase64 = Convert.ToBase64String(chunk.Span) }));
        }
    }
}
