/** The C# equivalent of what this page runs, for SDK users to copy into their own projects. */
export const csharpSnippet = /* language=csharp */ `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

// qwen3.7-max is served by the text generation endpoint, the other models of the page by the
// multimodal generation endpoint, which takes MultimodalMessage / MultimodalParameters instead
// of the text types.

var request = new ModelRequest<TextGenerationInput, ITextGenerationParameters>
{
    Model = "qwen3.7-max",
    Input = new TextGenerationInput
    {
        Messages = new List<TextChatMessage> { TextChatMessage.User("用一句话介绍你自己") }
    },
    Parameters = new TextGenerationParameters
    {
        ResultFormat = "message",
        IncrementalOutput = true,
        EnableThinking = true
    }
};

await foreach (var chunk in client.GetTextCompletionStreamAsync(request))
{
    var choice = chunk.Output.Choices![0];
    if (string.IsNullOrEmpty(choice.Message.ReasoningContent) == false)
    {
        Console.Write(choice.Message.ReasoningContent); // reasoning
        continue;
    }

    Console.Write(choice.Message.Content);              // answer
}
`;
