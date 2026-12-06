/** The C# equivalent of what this page runs, for SDK users to copy into their own projects. */
export const csharpSnippet = /* language=csharp */ `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

// One WebSocket session per recognition task.
var session = await client.CreateSpeechRecognitionSocketSessionAsync("qwen-audio-3.1-asr-flash-streaming");
var taskId = await session.RunTaskAsync(new SpeechRecognitionParameters
{
    Format = "pcm",
    SampleRate = 16000,
    IntermediateResultEnabled = true
});

// While recording, feed 16 kHz 16-bit mono PCM chunks (e.g. 100 ms each).
await session.SendAudioAsync(pcmChunk);

// Read recognition events from another task, interim results revise, SentenceEnd finalizes.
await foreach (var message in session.GetMessagesAsync())
{
    var sentence = message.Payload?.Output?.Sentence;
    if (sentence is null)
    {
        continue;
    }

    Console.WriteLine($"{(sentence.SentenceEnd == true ? "final" : "interim")}: {sentence.Text}");
}

// Tell the server the audio is over; the stream completes with the task-finished event.
await session.FinishTaskAsync(taskId);
`;
