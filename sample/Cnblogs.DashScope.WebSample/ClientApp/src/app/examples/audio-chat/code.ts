/** The C# equivalent of what this page runs, for SDK users to copy into their own projects. */
export const csharpSnippet = /* language=csharp */ `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

// The session connects and waits for session.created.
var chat = await client.CreateAudioChatSocketSessionAsync("qwen-audio-3.1-realtime-plus");
await chat.UpdateSessionAsync(new AudioChatSession
{
    Voice = "longanqian",
    TurnDetection = new AudioChatTurnDetection { Type = "server_vad", Threshold = 0.5f, SilenceDurationMs = 500 }
    // TurnDetection = null switches to push-to-talk: CommitAudioAsync() + CreateResponseAsync()
});

// Feed microphone pcm (16 kHz 16-bit mono) while recording. The server detects the end of the
// speech after some silence, which a live microphone keeps delivering on its own.
await chat.AppendAudioAsync(pcmChunk);

// Voice replies arrive as pcm chunks (24 kHz 16-bit mono), transcripts as events.
var audioTask = Task.Run(async () =>
{
    await foreach (var chunk in chat.GetAudioChunksAsync())
    {
        PlayPcm(chunk.Span);
    }
});

await foreach (var serverEvent in chat.GetEventsAsync())
{
    switch (serverEvent.Type)
    {
        case "conversation.item.input_audio_transcription.completed":
            Console.WriteLine($"Heard: {serverEvent.Transcript}");
            break;
        case "response.audio_transcript.delta":
            Console.Write(serverEvent.Delta);
            break;
    }
}

chat.Dispose();
`;
