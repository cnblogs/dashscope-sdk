using System.Collections.Concurrent;
using System.Runtime.InteropServices.JavaScript;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.WebSample.Backend.Models;

namespace Cnblogs.DashScope.WebSample.Backend;

internal static partial class Bridge
{
    // One live recognition session per operation, audio chunks arrive from the mic capture loop.
    private static readonly ConcurrentDictionary<string, LiveRecognition> Recognitions = new();

    private sealed record LiveRecognition(SpeechRecognitionSocketSession Session, string TaskId);

    /// <summary>
    /// Open a realtime speech recognition session and stream every recognition event through
    /// <paramref name="onChunk"/>: <c>{ type: "started", taskId }</c>, <c>{ type: "asr", event,
    /// text, sentenceEnd }</c>, then <c>{ type: "done" }</c> once the socket closes.
    /// </summary>
    [JSExport]
    internal static async Task StartSpeechRecognitionAsync(
        string requestJson,
        string operationId,
        [JSMarshalAs<JSType.Function<JSType.String>>] Action<string> onChunk)
    {
        var request = Deserialize<SpeechRecognitionRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        SpeechRecognitionSocketSession? session = null;
        try
        {
            session = await Client.CreateSpeechRecognitionSocketSessionAsync(
                request.Model,
                cancellationToken: cancellationToken);
            var taskId = await session.RunTaskAsync(
                new SpeechRecognitionParameters
                {
                    Format = "pcm",
                    SampleRate = request.SampleRate,
                    IntermediateResultEnabled = true
                },
                cancellationToken);
            Recognitions[operationId] = new LiveRecognition(session, taskId);
            onChunk(Serialize(new { type = "started", taskId }));

            await foreach (var message in session.GetMessagesAsync().WithCancellation(cancellationToken))
            {
                var sentence = message.Payload?.Output?.Sentence;
                if (sentence?.Heartbeat == true)
                {
                    continue;
                }

                onChunk(Serialize(new
                {
                    type = "asr",
                    @event = message.Header.Event,
                    // a result without text (e.g. the end of the task) carries null
                    text = sentence?.Text ?? string.Empty,
                    sentenceEnd = sentence?.SentenceEnd,
                    errorCode = message.Header.ErrorCode,
                    errorMessage = message.Header.ErrorMessage,
                }));
            }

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
            Recognitions.TryRemove(operationId, out _);
            EndOperation(operationId);
            session?.Dispose();
        }
    }

    /// <summary>
    /// Feed one PCM chunk (base64 of 16-bit little endian mono samples) into the live session.
    /// </summary>
    [JSExport]
    internal static async Task SendSpeechRecognitionAudioAsync(string operationId, string audioBase64)
    {
        if (Recognitions.TryGetValue(operationId, out var live) == false)
        {
            return;
        }

        var audio = Convert.FromBase64String(audioBase64);
        await live.Session.SendAudioAsync(audio);
    }

    /// <summary>
    /// Finish the task and close the session, the stream ends with a done event.
    /// </summary>
    [JSExport]
    internal static async Task StopSpeechRecognitionAsync(string operationId)
    {
        if (Recognitions.TryRemove(operationId, out var live) == false)
        {
            return;
        }

        try
        {
            await live.Session.FinishTaskAsync(live.TaskId);
        }
        catch (Exception)
        {
            // The socket may already be gone, the stream unrolls through the normal path.
        }
    }
}
