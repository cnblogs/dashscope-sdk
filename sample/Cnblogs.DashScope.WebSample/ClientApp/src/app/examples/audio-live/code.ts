/** The C# equivalent of what this page runs, for SDK users to copy into their own projects. */
export const csharpSnippet = /* language=csharp */ `using Cnblogs.DashScope.Core;

// the live api is only served on the workspace domain of cn-beijing
var client = new DashScopeClient(apiKey, workspaceId: workspaceId);

// The session connects and waits for session.created, the frontend model is set in the update.
var live = await client.CreateAudioLiveSocketSessionAsync("qwen-audio-3.1-live");
await live.UpdateSessionAsync(new AudioLiveSession
{
    Model = "qwen-audio-4.0-realtime-preview",
    Voice = "zhixia",
    TurnDetection = new AudioLiveTurnDetection { Type = "duplex" },
    Delegation = new AudioLiveDelegation { Type = "client" },
    Tools = new List<AudioLiveTool>
    {
        new("function", "lookup_stock", "查询指定商品的库存数量", new
        {
            type = "object",
            properties = new { item = new { type = "string", description = "商品名称" } },
            required = new[] { "item" }
        })
    }
});

// Voice replies arrive as pcm chunks (24 kHz 16-bit mono), and keep coming while a task is pending.
var audioTask = Task.Run(async () =>
{
    await foreach (var chunk in live.GetAudioChunksAsync())
    {
        PlayPcm(chunk.Span);
    }
});

// The server consumes the audio in real time: send the microphone pcm (16 kHz 16-bit mono) at the
// pace it is recorded. MuteInputAudioAsync / UnmuteInputAudioAsync switch the microphone.
await live.AppendAudioAsync(pcmChunk);

var answered = new HashSet<string>();
await foreach (var serverEvent in live.GetEventsAsync())
{
    switch (serverEvent.Type)
    {
        case "session.input_transcript.delta":
            Console.WriteLine($"Heard: {serverEvent.Delta}");
            break;
        case "session.output_transcript.delta":
            Console.Write(serverEvent.Delta);
            break;
        case "session.delegation.created" when serverEvent.DelegationId is { } delegationId:
            // the frontend model hands a task over: report the progress and the result with its id
            await live.AppendThinkingAsync(delegationId, "正在查询库存。");
            await live.AppendCommentaryAsync(delegationId, "黑色折叠伞还有七把。");
            break;
        case "session.event" when serverEvent.Event?.Item is { CallId: { } callId, Arguments.Length: > 0 } && answered.Add(callId):
            // the frontend model announces a call twice, the flash model streams the arguments
            // after the added event: run the call once they are complete, and only once
            await live.CreateItemAsync(new AudioLiveItem
            {
                Type = "function_call_output",
                CallId = callId,
                Output = "{\\"stock\\":7}"
            });
            break;
    }
}

// session.closed carries the final usage
var closed = await live.CloseAsync();
Console.WriteLine($"{closed.Reason}, {closed.Usage?.Seconds} s billed");
`;
