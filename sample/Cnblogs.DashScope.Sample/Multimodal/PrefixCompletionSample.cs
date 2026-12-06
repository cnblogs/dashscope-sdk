using System.Text;
using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.Sample.Multimodal;

public class PrefixCompletionSample : MultimodalSample
{
    /// <inheritdoc />
    public override string Description => "Prefix completion (partial mode) with image input";

    /// <inheritdoc />
    public override async Task RunAsync(IDashScopeClient client)
    {
        var messages = new List<MultimodalMessage>
        {
            MultimodalMessage.User(
            [
                MultimodalMessageContent.ImageContent(
                    "https://img.alicdn.com/imgextra/i3/O1CN01zFX2Bs1Q0f9pESgPC_!!6000000001914-2-tps-450-450.png"),
                MultimodalMessageContent.TextContent("我要发社交媒体，请帮我想一下文案。")
            ]),
            MultimodalMessage.Assistant(
                [MultimodalMessageContent.TextContent("今天发现了一家宝藏咖啡馆")],
                partial: true)
        };
        Console.WriteLine($"User > {messages[0].Content.Last().Text}");
        Console.Write($"Assistant > {messages[1].Content[0].Text}");
        var completion = client.GetMultimodalGenerationStreamAsync(
            new ModelRequest<MultimodalInput, IMultimodalParameters>()
            {
                Model = "qwen3-vl-plus",
                Input = new MultimodalInput() { Messages = messages },
                Parameters = new MultimodalParameters() { IncrementalOutput = true, EnableThinking = false }
            });
        var reply = new StringBuilder();
        MultimodalTokenUsage? usage = null;
        await foreach (var chunk in completion)
        {
            var choice = chunk.Output.Choices[0];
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
                $"Usage: in({usage.InputTokens})/out({usage.OutputTokens})/image({usage.ImageTokens})/total({usage.TotalTokens})");
        }
    }
}
