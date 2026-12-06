/** The C# equivalent of what this page runs, for SDK users to copy into their own projects. */
export const csharpSnippet = /* language=csharp */ `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

// The session connects and waits for session.created.
var translator = await client.CreateLiveTranslateSocketSessionAsync("qwen3.8-livetranslate-flash-realtime");
await translator.UpdateSessionAsync(new LiveTranslateSession
{
    InputAudioFormat = "pcm",
    SampleRate = 16000,
    InputAudioTranscription = new LiveTranslateTranscription(
        Model: "qwen3-asr-flash-realtime", Language: null), // Language null = detect automatically
    TurnDetection = new LiveTranslateTurnDetection { Threshold = 0.2f, SilenceDurationMs = 1000 },
    Translation = new LiveTranslateTranslation
    {
        Language = "en",
        Corpus = new LiveTranslateCorpus
        {
            // hot words: the source phrase always translates into the given target phrase
            Phrases = new Dictionary<string, string> { ["博客园"] = "Cnblogs" }
        }
    }
});

// Feed microphone pcm (16 kHz 16-bit mono) while recording. The server detects the end of the
// speech and translates the submitted audio on its own.
await translator.AppendAudioAsync(pcmChunk);

// The translated audio arrives as pcm chunks, the texts as events.
var audioTask = Task.Run(async () =>
{
    await foreach (var chunk in translator.GetAudioChunksAsync())
    {
        PlayPcm(chunk.Span);
    }
});

await foreach (var serverEvent in translator.GetEventsAsync())
{
    switch (serverEvent.Type)
    {
        case "conversation.item.input_audio_transcription.completed":
            Console.WriteLine($"Source: {serverEvent.Transcript}");
            break;
        case "response.audio_transcript.text":
            Console.Write(serverEvent.Text + serverEvent.Stash); // intermediate translation
            break;
        case "response.audio_transcript.done":
            Console.WriteLine($"Translation: {serverEvent.Transcript}");
            break;
    }
}

await translator.FinishAsync(); // let the server finish the remaining translation
translator.Dispose();
`;
