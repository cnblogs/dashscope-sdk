/** The C# equivalent of what this page runs, for SDK users to copy into their own projects. */
export const csharpSnippet = /* language=csharp */ `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

// The session connects and waits for session.created.
var session = await client.CreateOmniRealtimeSocketSessionAsync("qwen3.8-omni-flash-realtime");
await session.UpdateSessionAsync(new OmniRealtimeSession
{
    Modalities = new List<string> { "text", "audio" },
    Voice = "Tina",
    TurnDetection = new OmniRealtimeTurnDetection { Type = "server_vad", Threshold = 0.5f, SilenceDurationMs = 800 }
    // the input transcription the session starts with is kept, no InputAudioTranscription needed
});

// Feed microphone pcm (16 kHz 16-bit mono) while recording. The server detects the end of the
// speech after some silence, which a live microphone keeps delivering on its own.
await session.AppendAudioAsync(pcmChunk);
// Frames of the camera go in as base64 jpg, about one per second, after the audio of the turn started.
await session.AppendImageAsync(jpegFrame);

// Voice replies arrive as pcm chunks (24 kHz 16-bit mono), transcripts as events.
var audioTask = Task.Run(async () =>
{
    await foreach (var chunk in session.GetAudioChunksAsync())
    {
        PlayPcm(chunk.Span);
    }
});

await foreach (var serverEvent in session.GetEventsAsync())
{
    switch (serverEvent.Type)
    {
        case "conversation.item.input_audio_transcription.completed":
            Console.WriteLine($"You: {serverEvent.Transcript}");
            break;
        case "response.audio_transcript.delta":
            Console.Write(serverEvent.Delta);
            break;
    }
}

session.Dispose();
`;
