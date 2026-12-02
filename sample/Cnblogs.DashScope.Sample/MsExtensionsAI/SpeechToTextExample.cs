// The speech to text client of Microsoft.Extensions.AI is experimental (MEAI001).
#pragma warning disable MEAI001

using Cnblogs.DashScope.Core;
using Microsoft.Extensions.AI;

namespace Cnblogs.DashScope.Sample.MsExtensionsAI;

public class SpeechToTextExample : MsExtensionsAiSample
{
    /// <inheritdoc />
    public override string Description => "Speech to text with the ISpeechToTextClient";

    /// <inheritdoc />
    public override async Task RunAsync(IDashScopeClient client)
    {
        var sttClient = client.AsSpeechToTextClient("qwen-audio-3.1-asr-flash-streaming");
        var options = new SpeechToTextOptions { SpeechLanguage = "zh" };

        // Streaming: the sentences arrive while the audio is being sent. An interim result may
        // still be revised, the final result of a sentence is settled and carries its times.
        // The format and the sample rate are read from the header of the wav file.
        await using (var audio = File.OpenRead("speech.wav"))
        {
            await foreach (var update in sttClient.GetStreamingTextAsync(audio, options))
            {
                if (update.Kind == SpeechToTextResponseUpdateKind.TextUpdating)
                {
                    Console.WriteLine($"{update.Kind}: {update.Text}");
                }
                else if (update.Kind == SpeechToTextResponseUpdateKind.TextUpdated)
                {
                    Console.WriteLine($"{update.Kind}: {update.Text} ({update.StartTime?.TotalMilliseconds} - {update.EndTime?.TotalMilliseconds} ms)");
                }
                else
                {
                    var usage = update.Contents.OfType<UsageContent>().Single().Details;
                    Console.WriteLine($"{update.Kind}: {usage.AdditionalCounts!["Duration"]} seconds of audio, task {update.ResponseId}");
                }
            }
        }

        // Not streaming: one TextContent per recognized sentence, the usage and the times of the audio.
        await using var file = File.OpenRead("speech.wav");
        var response = await sttClient.GetTextAsync(file, options);
        var seconds = response.Usage!.AdditionalCounts!["Duration"];
        Console.WriteLine($"{response.Text} ({response.StartTime?.TotalMilliseconds} - {response.EndTime?.TotalMilliseconds} ms), {seconds} seconds of audio, task {response.ResponseId}");
    }
}

/*
textupdating: 博客园
... (one update per intermediate result of the service, 8 in total)
textupdated: 博客源成立于2004年，代码改变世界。 (0 - 3580 ms)
sessionclose: 4 seconds of audio, task d5067324-f3c9-45e3-9e3b-b12296575a70
博客源成立于2004年，代码改变世界。 (0 - 3580 ms), 4 seconds of audio, task 3ca69b3f-e6f5-4963-93ab-7d1ef0231a2d
 */
