/** The C# equivalent of what this page runs, for SDK users to copy into their own projects. */
export const csharpSnippet = /* language=csharp */ `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

// The server closes the connection after session.finished, one session per run.
using var tts = await client.CreateTtsRealtimeSocketSessionAsync("qwen3-tts-flash-realtime");
await tts.UpdateSessionAsync(new TtsRealtimeSession
{
    Voice = "Cherry",
    ResponseFormat = "pcm",
    SampleRate = 24000
});
await tts.AppendTextAsync("你好，欢迎来到博客园！博客园成立于 2004 年，代码改变世界。");
await tts.CommitTextAsync();
await tts.FinishAsync();

// The audio arrives as base64 chunks of response.audio.delta events,
// GetAudioChunksAsync yields them decoded (pcm, 16 kHz - 48 kHz 16-bit mono).
await foreach (var chunk in tts.GetAudioChunksAsync())
{
    PlayAudio(chunk.Span);
}

// The billing usage travels in the response.done event, read the event stream for it.
await foreach (var serverEvent in tts.GetEventsAsync())
{
    if (serverEvent is { Type: "response.done", Response: { } response })
    {
        Console.WriteLine($"usage: {response.Usage?.Characters} chars, {response.Usage?.TotalTokens} tokens");
    }
}
`;
