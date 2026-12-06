// The text to speech client of Microsoft.Extensions.AI is experimental (MEAI001).
#pragma warning disable MEAI001

using Cnblogs.DashScope.Core;
using Microsoft.Extensions.AI;

namespace Cnblogs.DashScope.Sample.MsExtensionsAI;

public class TextToSpeechExample : MsExtensionsAiSample
{
    /// <inheritdoc />
    public override string Description => "Text to speech with the ITextToSpeechClient";

    /// <inheritdoc />
    public override async Task RunAsync(IDashScopeClient client)
    {
        var ttsClient = client.AsTextToSpeechClient("cosyvoice-v3-flash");

        // Streaming: the audio arrives in chunks of DataContent, the last update carries the usage.
        // Every call runs a synthesis of its own, so the client can be shared.
        var mp3 = new FileInfo("tts-mseai.mp3");
        await using (var stream = mp3.OpenWrite())
        {
            await foreach (var update in ttsClient.GetStreamingAudioAsync(
                               "博客园成立于2004年，代码改变世界。",
                               new TextToSpeechOptions { VoiceId = "longanhuan_v3", AudioFormat = "mp3", Speed = 1.1f }))
            {
                foreach (var content in update.Contents)
                {
                    switch (content)
                    {
                        case DataContent chunk:
                            Console.WriteLine($"{update.Kind}: {chunk.Data.Length} bytes of {chunk.MediaType}");
                            await stream.WriteAsync(chunk.Data);
                            break;
                        case UsageContent usage:
                            Console.WriteLine($"{update.Kind}: {usage.Details.AdditionalCounts!["Characters"]} characters");
                            break;
                    }
                }
            }
        }

        Console.WriteLine($"Audio saved to {mp3.FullName}");

        // Not streaming: the whole audio in one DataContent.
        var response = await ttsClient.GetAudioAsync(
            "欢迎来到博客园。",
            new TextToSpeechOptions { VoiceId = "longanhuan_v3", AudioFormat = "wav", Pitch = 1.1f });
        var audio = (DataContent)response.Contents[0];
        var characters = response.Usage!.AdditionalCounts!["Characters"];
        Console.WriteLine($"{audio.MediaType}: {audio.Data.Length} bytes, {characters} characters, task {response.ResponseId}");
        await File.WriteAllBytesAsync("tts-mseai.wav", audio.Data.ToArray());
        var wav = new FileInfo("tts-mseai.wav");
        Console.WriteLine($"Audio saved to {wav.FullName}");
    }
}

/*
audioupdating: 2971 bytes of audio/mpeg
audioupdating: 3360 bytes of audio/mpeg
... (one update per audio frame of the service, 24 in total)
audioupdating: 1920 bytes of audio/mpeg
sessionclose: 32 characters
Audio saved to D:\github\dashscope-sdk\sample\Cnblogs.DashScope.Sample\tts-mseai.mp3
audio/wav: 86866 bytes, 15 characters, task 9ee8b88f-566d-441b-88ca-ca113908d779
Audio saved to D:\github\dashscope-sdk\sample\Cnblogs.DashScope.Sample\tts-mseai.wav
 */
