using System.Text;
using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.Sample.Multimodal;

public class ThinkingSummarySample : MultimodalSample
{
    /// <inheritdoc />
    public override string Description => "Thinking summary with the encrypted thinking passed back (qwen4-max)";

    /// <inheritdoc />
    public override async Task RunAsync(IDashScopeClient client)
    {
        // qwen4-max summarizes its thinking, the complete thinking comes back as ciphertext.
        // Every turn asks for the summary again, and the ciphertext of the former turns travels
        // with the assistant messages of the history, so the model continues from their thinking.
        var messages = new List<MultimodalMessage>();
        foreach (var question in new[] { "请计算 17×23。", "再加 9。" })
        {
            messages.Add(MultimodalMessage.User([MultimodalMessageContent.TextContent(question)]));
            Console.WriteLine($"User > {question}");
            var completion = client.GetMultimodalGenerationStreamAsync(
                new ModelRequest<MultimodalInput, IMultimodalParameters>()
                {
                    Model = "qwen4-max",
                    Input = new MultimodalInput() { Messages = messages },
                    Parameters = new MultimodalParameters()
                    {
                        EnableThinking = true,
                        ThinkingDisplay = "summarized",
                        IncrementalOutput = true
                    }
                });
            Console.Write("Summary > ");
            var reply = new StringBuilder();
            string? encryptedContent = null;
            MultimodalTokenUsage? usage = null;
            var answering = false;
            await foreach (var chunk in completion)
            {
                var message = chunk.Output.Choices[0].Message;
                Console.Write(message.ReasoningContent);
                // the ciphertext arrives in one frame of its own, between the summary and the answer
                encryptedContent ??= message.EncryptedContent;
                if (answering == false && message.Content.Count > 0)
                {
                    answering = true;
                    Console.WriteLine();
                    Console.Write("Assistant > ");
                }

                Console.Write(message.Content.FirstOrDefault()?.Text);
                reply.Append(message.Content.FirstOrDefault()?.Text);
                usage = chunk.Usage;
            }

            Console.WriteLine();
            messages.Add(MultimodalMessage.Assistant(
                [MultimodalMessageContent.TextContent(reply.ToString())],
                encryptedContent: encryptedContent));
            if (usage != null)
            {
                Console.WriteLine(
                    $"Usage: in({usage.InputTokens})/out({usage.OutputTokens})/reasoning({usage.OutputTokensDetails?.ReasoningTokens})/total({usage.TotalTokens})");
            }
        }
    }
}
