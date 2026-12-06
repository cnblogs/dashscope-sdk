/** The C# equivalent of what this page runs, for SDK users to copy into their own projects. */
export const csharpSnippet = /* language=csharp */ `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

// qwen3.7-max is served by the text generation endpoint, the other models of the page by the
// multimodal generation endpoint, which takes MultimodalMessage / MultimodalParameters instead
// of the text types.

// The conversation history: sent again on every turn.
var messages = new List<TextChatMessage> { TextChatMessage.System("你是一个乐于助人的助手。") };

while (true)
{
    var input = Console.ReadLine();
    if (string.IsNullOrEmpty(input))
    {
        return;
    }

    messages.Add(TextChatMessage.User(input));
    var completion = client.GetTextCompletionStreamAsync(
        new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
        {
            Model = "qwen3.7-max",
            Input = new TextGenerationInput() { Messages = messages },
            Parameters = new TextGenerationParameters()
            {
                ResultFormat = "message",
                EnableThinking = true,      // thinking models only
                IncrementalOutput = true
            }
        });
    var reply = new StringBuilder();
    TextGenerationTokenUsage? usage = null;
    await foreach (var chunk in completion)
    {
        usage = chunk.Usage; // arrives with the last chunk
        var message = chunk.Output.Choices![0].Message;
        if (string.IsNullOrEmpty(message.ReasoningContent) == false)
        {
            Console.Write(message.ReasoningContent); // reasoning
            continue;
        }

        Console.Write(message.Content);
        reply.Append(message.Content);
    }

    Console.WriteLine();
    Console.WriteLine($"Usage: {usage?.InputTokens} in / {usage?.OutputTokens} out");
    // Keep the reply only, never the reasoning content.
    messages.Add(TextChatMessage.Assistant(reply.ToString()));
}
`;
