using System.Text;
using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.Sample.Multimodal;

public class AudioUnderstanding : MultimodalSample
{
    /// <inheritdoc />
    public override string Description => "Audio understanding with qwen3.8-omni-flash (audio uploaded as a temporary file)";

    /// <inheritdoc />
    public override async Task RunAsync(IDashScopeClient client)
    {
        // upload file
        await using var audio = File.OpenRead("noise.wav");
        var ossLink = await client.UploadTemporaryFileAsync("qwen3.8-omni-flash", audio, "noise.wav");
        Console.WriteLine($"File uploaded: {ossLink}");
        var messages = new List<MultimodalMessage>
        {
            // omni models are chat models, the instruction tells them what to do with the audio
            MultimodalMessage.User(
            [
                // 也可以直接传入公网地址
                MultimodalMessageContent.AudioContent(ossLink),
                MultimodalMessageContent.TextContent("Describe the sounds in this audio clip in English."),
            ])
        };
        var completion = client.GetMultimodalGenerationStreamAsync(
            new ModelRequest<MultimodalInput, IMultimodalParameters>()
            {
                Model = "qwen3.8-omni-flash",
                Input = new MultimodalInput() { Messages = messages },
                Parameters = new MultimodalParameters() { IncrementalOutput = true, }
            });
        var reply = new StringBuilder();
        var first = true;
        MultimodalTokenUsage? usage = null;
        await foreach (var chunk in completion)
        {
            var choice = chunk.Output.Choices[0];
            if (first)
            {
                first = false;
                Console.WriteLine();
                Console.Write("Assistant > ");
            }

            if (choice.Message.Content.Count == 0)
            {
                continue;
            }

            Console.Write(choice.Message.Content[0].Text);
            reply.Append(choice.Message.Content[0].Text);
            usage = chunk.Usage;
        }

        Console.WriteLine();
        messages.Add(MultimodalMessage.Assistant([MultimodalMessageContent.TextContent(reply.ToString())]));
        if (usage != null)
        {
            Console.WriteLine(
                $"Usage: in({usage.InputTokens})/out({usage.OutputTokens})/audio({usage.InputTokensDetails?.AudioTokens})/total({usage.TotalTokens})");
        }
    }
}

/*
File uploaded: oss://dashscope-instant/52afe077fb4825c6d74411758cb1ab98/2026-12-06/fd6ee64c-f551-9c08-882a-54896508abb5/noise.wav

Assistant > The audio clip features a loud, rhythmic metallic hammering or clanging sound that dominates the background. Over this noise, a man speaks in Mandarin Chinese, sounding frustrated. He complains, "Oh, how am I supposed to work quietly like this?" indicating that the constant hammering is disturbing his ability to concentrate. The hammering sound continues throughout the entire clip.
Usage: in(106)/out(296)/audio(44)/total(402)
 */
