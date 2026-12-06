/** The C# equivalent of what this page runs, for SDK users to copy into their own projects. */
export const csharpSnippet = /* language=csharp */ `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

// The prefix to continue goes last, as an assistant message with partial = true.
// The multimodal generation API serves the partial mode of the qwen3-vl models.
var messages = new List<MultimodalMessage>
{
    MultimodalMessage.User(
    [
        MultimodalMessageContent.TextContent("请补全这个 C# 函数，不要添加其他内容")
    ]),
    MultimodalMessage.Assistant(
        [MultimodalMessageContent.TextContent("public int Fibonacci(int n)")],
        partial: true)
};

var completion = client.GetMultimodalGenerationStreamAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "qwen3-vl-plus",
        Input = new MultimodalInput() { Messages = messages },
        Parameters = new MultimodalParameters() { IncrementalOutput = true }
    });

Console.Write(messages[1].Content[0].Text); // show the prefix, then the continuation
await foreach (var chunk in completion)
{
    Console.Write(chunk.Output.Choices[0].Message.Content.FirstOrDefault()?.Text);
}
`;
