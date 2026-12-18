using Cnblogs.DashScope.Core;
// ReSharper disable AccessToDisposedClosure

namespace Cnblogs.DashScope.Sample.SpeechRecognition;

public class QwenAudioLiveExample : SpeechRecognitionSample
{
    /// <inheritdoc />
    public override string Description
        => "Live voice agent with qwen-audio-3.1-live (duplex dialogue, a delegated task and a function call answered by the app)";

    /// <inheritdoc />
    public override async Task RunAsync(IDashScopeClient client)
    {
        // The live endpoint is only served on the workspace domain of cn-beijing, it needs its
        // own client configured with the workspace id.
        Console.WriteLine("Reading workspace id from environment variable DASHSCOPE_WORKSPACE_ID");
        var workspaceId = Environment.GetEnvironmentVariable("DASHSCOPE_WORKSPACE_ID", EnvironmentVariableTarget.Process)
                          ?? Environment.GetEnvironmentVariable("DASHSCOPE_WORKSPACE_ID", EnvironmentVariableTarget.User);
        if (string.IsNullOrEmpty(workspaceId))
        {
            Console.Write("WorkspaceId > ");
            workspaceId = Console.ReadLine();
        }

        Console.WriteLine("Reading key from environment variable DASHSCOPE_KEY");
        var apiKey = Environment.GetEnvironmentVariable("DASHSCOPE_KEY", EnvironmentVariableTarget.Process)
                     ?? Environment.GetEnvironmentVariable("DASHSCOPE_KEY", EnvironmentVariableTarget.User);
        if (string.IsNullOrEmpty(apiKey))
        {
            Console.Write("ApiKey > ");
            apiKey = Console.ReadLine();
        }

        var workspaceClient = new DashScopeClient(apiKey!, workspaceId: workspaceId);
        Console.WriteLine("Talking...");
        using var live = await workspaceClient.CreateAudioLiveSocketSessionAsync("qwen-audio-3.1-live");
        await live.UpdateSessionAsync(
            new AudioLiveSession
            {
                Model = "qwen-audio-4.0-realtime-preview",
                TurnDetection = new AudioLiveTurnDetection { Type = "duplex" },
                Instructions = "Hand stock queries over to the app, and tell the user the result.",
                Delegation = new AudioLiveDelegation { Type = "client" },
                Tools = new List<AudioLiveTool>
                {
                    new(
                        "function",
                        "lookup_stock",
                        "查询指定商品的库存数量",
                        new
                        {
                            type = "object",
                            properties = new { item = new { type = "string", description = "商品名称" } },
                            required = new[] { "item" }
                        })
                }
            });

        // the reply audio (24 kHz pcm) and the transcripts arrive on their streams, and the streams
        // only end with the session: read them in the background. A duplex frontend model keeps
        // streaming audio (silence) while a task is pending.
        var playing = Task.Run(
            async () =>
            {
                var seconds = 0d;
                await foreach (var chunk in live.GetAudioChunksAsync())
                {
                    seconds += chunk.Length / 48000d;
                }

                Console.WriteLine($"Reply audio: {seconds:F1} s");
            });
        var answering = Task.Run(
            async () =>
            {
                var executed = new HashSet<string>();
                // ReSharper disable once AccessToDisposedClosure
                await foreach (var e in live.GetEventsAsync())
                {
                    switch (e.Type)
                    {
                        case "session.input_transcript.delta":
                            Console.WriteLine($"Heard: {e.Delta}");
                            break;
                        case "session.output_transcript.delta":
                            Console.WriteLine($"Said: {e.Delta}");
                            break;
                        case "session.event" when e.Event?.Item is { CallId: { } callId, Arguments.Length: > 0 } && executed.Add(callId):
                            // the frontend model announces a call twice, and the flash model streams
                            // the arguments after the added event: run the call once they are complete,
                            // write the result back with the same call_id
                            Console.WriteLine($"Function call: {e.Event.Item.Name}({e.Event.Item.Arguments})");
                            await live.CreateItemAsync(
                                new AudioLiveItem
                                {
                                    Type = "function_call_output",
                                    CallId = callId,
                                    Output = "{\"stock\":7}"
                                });
                            break;
                        case "session.delegation.created":
                            // the frontend model hands a task over: report the progress and the
                            // result with the id of the event
                            Console.WriteLine($"Task delegated: {e.Summary}");
                            await live.AppendThinkingAsync(e.DelegationId!, "正在查询库存。");
                            await live.AppendCommentaryAsync(e.DelegationId!, "黑色折叠伞还有七把。");
                            break;
                    }
                }
            });

        // the live endpoint consumes the audio in real time: the recording goes out at the pace
        // of a microphone (3200 bytes are 100 ms of 16 kHz 16 bit mono pcm), a burst is dropped
        await using var audio = File.OpenRead("speech.wav");
        audio.Position = 44; // the wav header, the rest is the raw pcm
        var buffer = new byte[3200];
        int read;
        while ((read = await audio.ReadAsync(buffer)) > 0)
        {
            await live.AppendAudioAsync(buffer.AsMemory(0, read));
            await Task.Delay(100);
        }

        // keep the stream going with two seconds of silence, then give the model time to answer
        for (var i = 0; i < 20; i++)
        {
            await live.AppendAudioAsync(new byte[3200]);
            await Task.Delay(100);
        }

        await Task.Delay(TimeSpan.FromSeconds(8));
        var closed = await live.CloseAsync();
        await Task.WhenAll(playing, answering);
        Console.WriteLine($"Closed: {closed.Reason}, {closed.Usage?.Seconds} s billed");
    }
}
