using System.Collections.Concurrent;
using System.Runtime.InteropServices.JavaScript;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.WebSample.Backend.Models;

namespace Cnblogs.DashScope.WebSample.Backend;

// Realtime speech synthesis (qwen3-tts-flash-realtime): one websocket session per operation,
// the text goes in at start and the synthesized audio streams back as base64 pcm chunks.
internal static partial class Bridge
{
    private static readonly ConcurrentDictionary<string, TtsRealtimeSocketSession> TtsRealtimeSessions = new();

    /// <summary>
    /// Open a realtime TTS session, send the text and pump everything to <paramref name="onChunk"/>:
    /// <c>{ type: "started" }</c> once the session configuration was confirmed,
    /// <c>{ type: "audio", audioBase64 }</c> (one chunk of 16-bit LE mono pcm per
    /// response.audio.delta event), <c>{ type: "event", eventType: "response.done", data }</c>
    /// with the billing usage, then <c>{ type: "done" }</c> when the server closed the session.
    /// </summary>
    /// <param name="requestJson"><c>{ model, text, voice, format, sampleRate }</c>.</param>
    /// <param name="operationId">The id of the cancellable operation.</param>
    /// <param name="onChunk">The callback that receives the event envelopes.</param>
    /// <returns>A task that ends once the session is over.</returns>
    [JSExport]
    internal static async Task StartTtsRealtimeAsync(
        string requestJson,
        string operationId,
        [JSMarshalAs<JSType.Function<JSType.String>>] Action<string> onChunk)
    {
        var request = Deserialize<TtsRealtimeRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        TtsRealtimeSocketSession? session = null;
        try
        {
            session = await Client.CreateTtsRealtimeSocketSessionAsync(
                request.Model,
                cancellationToken: cancellationToken);
            TtsRealtimeSessions[operationId] = session;
            await session.UpdateSessionAsync(
                new TtsRealtimeSession
                {
                    Voice = request.Voice,
                    ResponseFormat = string.IsNullOrWhiteSpace(request.Format) ? "pcm" : request.Format,
                    SampleRate = request.SampleRate
                },
                cancellationToken);

            // the audio starts to arrive while the text is still being sent, so the pumps run
            // alongside the three client events of the synthesis
            onChunk(Serialize(new { type = "started" }));
            var events = TtsRealtimePumpEventsAsync(session, onChunk, cancellationToken);
            var audio = TtsRealtimePumpAudioAsync(session, onChunk, cancellationToken);
            await session.AppendTextAsync(request.Text, cancellationToken);
            await session.CommitTextAsync(cancellationToken);
            await session.FinishAsync(cancellationToken);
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
            TtsRealtimeSessions.TryRemove(operationId, out _);
            EndOperation(operationId);
            session?.Dispose();
        }
    }

    /// <summary>
    /// Abort the live session, the stream ends with a cancelled event. The server closes a
    /// realtime session after session.finished anyway, so stopping means dropping the socket.
    /// </summary>
    /// <param name="operationId">The id of the running session.</param>
    /// <returns>A task that ends once the session was dropped.</returns>
    [JSExport]
    internal static Task StopTtsRealtimeAsync(string operationId)
    {
        if (TtsRealtimeSessions.TryRemove(operationId, out var session))
        {
            // cancelling first lets the awaited client events throw as cancellation, so the
            // start method reports the stop instead of a broken session
            Cancel(operationId);
            session.Dispose();
        }

        return Task.CompletedTask;
    }

    private static async Task TtsRealtimePumpAudioAsync(
        TtsRealtimeSocketSession session,
        Action<string> onChunk,
        CancellationToken cancellationToken)
    {
        await foreach (var chunk in session.GetAudioChunksAsync().WithCancellation(cancellationToken))
        {
            onChunk(Serialize(new { type = "audio", audioBase64 = Convert.ToBase64String(chunk.Span) }));
        }
    }

    private static async Task TtsRealtimePumpEventsAsync(
        TtsRealtimeSocketSession session,
        Action<string> onChunk,
        CancellationToken cancellationToken)
    {
        await foreach (var serverEvent in session.GetEventsAsync().WithCancellation(cancellationToken))
        {
            switch (serverEvent.Type)
            {
                case "response.done":
                    onChunk(Serialize(new
                    {
                        type = "event",
                        eventType = serverEvent.Type,
                        data = serverEvent.Response?.Usage is null
                            ? null
                            : new
                            {
                                characters = serverEvent.Response.Usage.Characters,
                                inputTokens = serverEvent.Response.Usage.InputTokens,
                                outputTokens = serverEvent.Response.Usage.OutputTokens,
                                totalTokens = serverEvent.Response.Usage.TotalTokens
                            }
                    }));
                    break;
                case "error":
                    // the exception path of the client events reports most errors; this catches
                    // the ones that arrive while no method of the session is waiting
                    onChunk(Serialize(new
                    {
                        type = "error",
                        message = serverEvent.Error?.Message ?? "Unknown realtime error"
                    }));
                    break;
            }
        }
    }
}
