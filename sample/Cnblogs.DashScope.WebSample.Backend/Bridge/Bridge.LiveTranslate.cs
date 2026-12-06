using System.Collections.Concurrent;
using System.Runtime.InteropServices.JavaScript;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.WebSample.Backend.Models;

namespace Cnblogs.DashScope.WebSample.Backend;

internal static partial class Bridge
{
    // One live translation session per operation, microphone audio arrives from the browser
    // capture loop while the source text, the translation and its audio pump forward.
    private static readonly ConcurrentDictionary<string, LiveTranslateSocketSession> LiveTranslateSessions = new();

    /// <summary>
    /// Open a realtime translation session (qwen3.5 / qwen3.8-livetranslate-flash-realtime) and
    /// pump everything to <paramref name="onChunk"/>: <c>{ type: "started" }</c> once the session
    /// configuration was confirmed, <c>{ type: "audio", audioBase64 }</c> (pcm, the synthesized
    /// translation audio), <c>{ type: "event", eventType, delta?, transcript?, text?, interim?,
    /// listening? }</c>, then <c>{ type: "done" }</c> when the socket closes. The source text
    /// travels in the <c>conversation.item.input_audio_transcription.*</c> events, the
    /// translation in the <c>response.audio_transcript.*</c> ones (3.5 streams intermediate text
    /// via <c>.text</c> events, 3.8 via <c>.delta</c> events - both are surfaced here).
    /// </summary>
    /// <param name="requestJson">
    /// The request: <c>{ model, sourceLanguage?, targetLanguage?, hotwords? }</c>. A null or
    /// "auto" source language lets the server detect it, <paramref name="requestJson"/>.hotwords
    /// maps source phrases to their fixed translations. The user audio goes in through
    /// <see cref="SendLiveTranslateAudioAsync"/>.
    /// </param>
    /// <param name="operationId">The id of the operation, used by
    /// <see cref="SendLiveTranslateAudioAsync"/>, <see cref="StopLiveTranslateAsync"/> and
    /// <see cref="Cancel"/>.</param>
    /// <param name="onChunk">The callback receiving the envelopes.</param>
    [JSExport]
    internal static async Task StartLiveTranslateAsync(
        string requestJson,
        string operationId,
        [JSMarshalAs<JSType.Function<JSType.String>>] Action<string> onChunk)
    {
        var request = Deserialize<LiveTranslateRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        LiveTranslateSocketSession? session = null;
        try
        {
            session = await Client.CreateLiveTranslateSocketSessionAsync(
                request.Model,
                cancellationToken: cancellationToken);
            LiveTranslateSessions[operationId] = session;
            var sourceLanguage = request.SourceLanguage is null or "auto" or ""
                ? null
                : request.SourceLanguage;
            await session.UpdateSessionAsync(
                new LiveTranslateSession
                {
                    InputAudioFormat = "pcm",
                    SampleRate = 16000,
                    // the ASR model must be named for the transcription to arrive, null disables it
                    InputAudioTranscription = new LiveTranslateTranscription(
                        Model: "qwen3-asr-flash-realtime",
                        Language: sourceLanguage),
                    TurnDetection = new LiveTranslateTurnDetection
                    {
                        Threshold = 0.2f,
                        SilenceDurationMs = 1000
                    },
                    Translation = new LiveTranslateTranslation
                    {
                        Language = request.TargetLanguage,
                        Corpus = request.Hotwords is { Count: > 0 }
                            ? new LiveTranslateCorpus { Phrases = request.Hotwords }
                            : null
                    }
                },
                cancellationToken);

            // the server takes input once the session.update was confirmed
            onChunk(Serialize(new { type = "started" }));

            var events = PumpLiveTranslateEventsAsync(session, onChunk, cancellationToken);
            var audio = PumpLiveTranslateAudioAsync(session, onChunk, cancellationToken);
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
            LiveTranslateSessions.TryRemove(operationId, out _);
            EndOperation(operationId);
            session?.Dispose();
        }
    }

    /// <summary>Feed one pcm chunk (base64 of 16 kHz 16-bit mono) into the input buffer.</summary>
    /// <param name="operationId">The id of the session started by <see cref="StartLiveTranslateAsync"/>.</param>
    /// <param name="audioBase64">The base64 of one 16 kHz 16-bit mono pcm chunk.</param>
    [JSExport]
    internal static async Task SendLiveTranslateAudioAsync(string operationId, string audioBase64)
    {
        if (LiveTranslateSessions.TryGetValue(operationId, out var session) == false)
        {
            return;
        }

        var audio = Convert.FromBase64String(audioBase64);
        await session.AppendAudioAsync(audio);
    }

    /// <summary>Close the live session, the stream ends with a done event.</summary>
    /// <param name="operationId">The id of the session started by <see cref="StartLiveTranslateAsync"/>.</param>
    [JSExport]
    internal static Task StopLiveTranslateAsync(string operationId)
    {
        if (LiveTranslateSessions.TryRemove(operationId, out var session) == false)
        {
            return Task.CompletedTask;
        }

        // Closing the socket completes both pumps, the start method unrolls from there.
        session.Dispose();
        return Task.CompletedTask;
    }

    private static async Task PumpLiveTranslateEventsAsync(
        LiveTranslateSocketSession session,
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
                case "response.audio_transcript.text":
                    // Text is confirmed so far, Stash the part the next events may still revise,
                    // the draft is replaced as a whole
                    onChunk(Serialize(new
                    {
                        type = "event",
                        eventType,
                        text = (serverEvent.Text ?? string.Empty) + (serverEvent.Stash ?? string.Empty),
                        interim = true
                    }));
                    break;
                case "response.audio_transcript.done":
                    onChunk(Serialize(new { type = "event", eventType, transcript = serverEvent.Transcript }));
                    break;
                case "conversation.item.input_audio_transcription.delta":
                    onChunk(Serialize(new
                    {
                        type = "event",
                        eventType,
                        delta = serverEvent.Delta,
                        interim = true
                    }));
                    break;
                case "conversation.item.input_audio_transcription.text":
                    onChunk(Serialize(new
                    {
                        type = "event",
                        eventType,
                        text = (serverEvent.Text ?? string.Empty) + (serverEvent.Stash ?? string.Empty),
                        interim = true
                    }));
                    break;
                case "conversation.item.input_audio_transcription.completed":
                    onChunk(Serialize(new { type = "event", eventType, transcript = serverEvent.Transcript }));
                    break;
                case "input_audio_buffer.speech_started":
                case "input_audio_buffer.speech_stopped":
                    // the server VAD detected the user's speech, its end commits the translation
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

    private static async Task PumpLiveTranslateAudioAsync(
        LiveTranslateSocketSession session,
        Action<string> onChunk,
        CancellationToken cancellationToken)
    {
        await foreach (var chunk in session.GetAudioChunksAsync().WithCancellation(cancellationToken))
        {
            onChunk(Serialize(new { type = "audio", audioBase64 = Convert.ToBase64String(chunk.Span) }));
        }
    }
}
