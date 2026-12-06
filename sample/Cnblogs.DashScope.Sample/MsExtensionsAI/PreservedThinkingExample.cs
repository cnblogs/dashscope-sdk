using Cnblogs.DashScope.Core;
using Microsoft.Extensions.AI;

namespace Cnblogs.DashScope.Sample.MsExtensionsAI;

public class PreservedThinkingExample : MsExtensionsAiSample
{
    /// <inheritdoc />
    public override string Description => "Multi-turn chat that keeps the earlier thinking, with Microsoft.Extensions.AI";

    /// <inheritdoc />
    public override async Task RunAsync(IDashScopeClient client)
    {
        // A TextReasoningContent of the history is sent back as the reasoning of its assistant
        // message. qwen3.8-flash reads it by default (preserve_thinking), so keeping the whole answer
        // in the history lets the model go on from its earlier thinking.
        var chatClient = client.AsChatClient("qwen3.8-flash");
        var messages = new List<ChatMessage>();
        foreach (var question in new[] { "请计算 17×23。", "再加 9。" })
        {
            messages.Add(new ChatMessage(ChatRole.User, question));
            Console.WriteLine($"User > {question}");
            var response = await chatClient.GetResponseAsync(messages);
            Console.WriteLine($"Reasoning > {ReasoningText(response)}");
            Console.WriteLine($"Assistant > {response.Text}");
            messages.AddRange(response.Messages);
            Console.WriteLine($"Usage: in({response.Usage?.InputTokenCount})/out({response.Usage?.OutputTokenCount})");
        }

        // qwen4-max summarizes its thinking: Reasoning.Output asks for the summary, the ciphertext of
        // the complete thinking travels in the ProtectedData of the reasoning content and goes back
        // with it in the next turn
        var summarizingClient = client.AsChatClient("qwen4-max");
        messages = [];
        foreach (var question in new[] { "请计算 17×23。", "再加 9。" })
        {
            messages.Add(new ChatMessage(ChatRole.User, question));
            Console.WriteLine($"User > {question}");
            var response = await summarizingClient.GetResponseAsync(
                messages,
                new ChatOptions { Reasoning = new ReasoningOptions { Output = ReasoningOutput.Summary } });
            var reasoning = response.Messages[0].Contents.OfType<TextReasoningContent>().FirstOrDefault();
            Console.WriteLine($"Summary > {reasoning?.Text}");
            Console.WriteLine($"Ciphertext > {(reasoning?.ProtectedData is null ? "none" : $"{reasoning.ProtectedData.Length} characters")}");
            Console.WriteLine($"Assistant > {response.Text}");
            messages.AddRange(response.Messages);
            Console.WriteLine($"Usage: in({response.Usage?.InputTokenCount})/out({response.Usage?.OutputTokenCount})");
        }
    }

    private static string ReasoningText(ChatResponse response)
        => response.Messages[0].Contents.OfType<TextReasoningContent>().FirstOrDefault()?.Text ?? "none";
}

/*
User > 请计算 17×23。
Reasoning > We need answer user Chinese: "请计算 17×23。" Need compute. 17*23 = 17*20 +17*3=340+51=391. Final in Chinese concise.
Assistant > 17×23 = 391
Usage: in(70)/out(68)
User > 再加 9。
Reasoning > We need answer in Chinese likely. User says "再加 9。" Context previous result 391. Need compute 391+9=400. Keep concise.
Assistant > 391 + 9 = 400
Usage: in(154)/out(53)
User > 请计算 17×23。
Summary > 我需要计算用户给出的数学表达式，即 17 乘以 23。计算得出：17×23 = 391。
Ciphertext > 172 characters
Assistant > 17 × 23 = **391**

计算过程:
- 17 × 20 = 340
- 17 × 3 = 51
- 340 + 51 = 391
Usage: in(31)/out(70)
User > 再加 9。
Summary > 我需要先分析用户提供的计算要求与已知信息。我先算17×23得到391。
Ciphertext > 174 characters
Assistant > 391 + 9 = **400**
Usage: in(115)/out(26)
 */
