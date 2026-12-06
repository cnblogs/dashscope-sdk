/** The C# equivalent of what this page runs, for SDK users to copy into their own projects. */
export const csharpSnippet = /* language=csharp */ `using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Sdk;

var client = new DashScopeClient(apiKey);

// qwen3.7-max is served by the text generation endpoint, the other models of the page by the
// multimodal generation endpoint, which takes MultimodalMessage / MultimodalParameters instead
// of the text types. The qwen3.8 and qwen4 models do not support the code interpreter.

var messages = new List<TextChatMessage> { TextChatMessage.User("123的21次方是多少？") };
var completion = client.GetTextCompletionStreamAsync(
    new ModelRequest<TextGenerationInput, ITextGenerationParameters>
    {
        Model = "qwen3.7-max",
        Input = new TextGenerationInput { Messages = messages },
        Parameters = new TextGenerationParameters
        {
            ResultFormat = "message",
            EnableThinking = true,
            EnableCodeInterpreter = true,
            IncrementalOutput = true
        }
    });

// The executed code arrives in chunk.Output.ToolInfo, it is repeated on every
// chunk afterwards so only the first report is shown.
var reply = new StringBuilder();
var codeReported = false;
TextGenerationTokenUsage? usage = null;
await foreach (var chunk in completion)
{
    var choice = chunk.Output.Choices![0];
    var tool = chunk.Output.ToolInfo?.FirstOrDefault();
    if (codeReported == false && tool?.CodeInterpreter != null)
    {
        Console.WriteLine($"Code > {tool.CodeInterpreter.Code}");
        codeReported = true;
    }

    if (string.IsNullOrEmpty(choice.Message.ReasoningContent) == false)
    {
        Console.Write(choice.Message.ReasoningContent); // thinking
        continue;
    }

    Console.Write(choice.Message.Content);
    reply.Append(choice.Message.Content);
    usage = chunk.Usage;
}

Console.WriteLine();
// How often the code interpreter ran: usage.Plugins.CodeInterpreter.Count
`;
