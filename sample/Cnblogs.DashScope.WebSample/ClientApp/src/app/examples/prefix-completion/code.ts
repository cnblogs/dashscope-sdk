/** The C# equivalent of what this page runs, for SDK users to copy into their own projects. */
export const csharpSnippet = /* language=csharp */ `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

// The prefix to continue goes last, as an assistant message with partial = true.
var messages = new List<TextChatMessage>
{
    TextChatMessage.User("请补全这个 C# 函数，不要添加其他内容"),
    TextChatMessage.Assistant("public int Fibonacci(int n)", partial: true)
};

var completion = client.GetTextCompletionStreamAsync(
    new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
    {
        Model = "qwen3.7-max",
        Input = new TextGenerationInput() { Messages = messages },
        Parameters = new TextGenerationParameters()
        {
            ResultFormat = "message",
            IncrementalOutput = true
        }
    });

Console.Write(messages[1].Content); // show the prefix, then the continuation
await foreach (var chunk in completion)
{
    Console.Write(chunk.Output.Choices![0].Message.Content);
}
`;
