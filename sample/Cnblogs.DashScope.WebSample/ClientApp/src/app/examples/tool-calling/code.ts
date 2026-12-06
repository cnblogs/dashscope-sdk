/** The C# equivalent of what this page runs, for SDK users to copy into their own projects. */
export const csharpSnippet = /* language=csharp */ `using System.Text;
using System.Text.Json;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Sdk;

var client = new DashScopeClient(apiKey);

// qwen3.7-max is served by the text generation endpoint, the other models of the page by the
// multimodal generation endpoint, which takes MultimodalMessage / MultimodalParameters instead
// of the text types.

// 1. Describe the tools with JSON Schema parameter maps.
var tools = new List<ToolDefinition>
{
    new(
        ToolTypes.Function,
        new FunctionDefinition(
            "get_current_weather",
            "获得指定城市当前的天气",
            new
            {
                type = "object",
                properties = new { city = new { type = "string", description = "城市名称，例如杭州" } },
                required = new List<string> { "city" }
            })),
    new(
        ToolTypes.Function,
        new FunctionDefinition(
            "calculate",
            "计算一个只含数字和四则运算符的算术表达式，返回结果",
            new
            {
                type = "object",
                properties = new
                {
                    expression = new { type = "string", description = "算术表达式，例如 (1+2)*3" }
                },
                required = new List<string> { "expression" }
            })),
};

var messages = new List<TextChatMessage> { TextChatMessage.User("杭州今天天气怎么样？") };
while (true)
{
    var arguments = new Dictionary<int, StringBuilder>();
    var toolCalls = new List<ToolCall>();
    var reply = new StringBuilder();
    var completion = client.GetTextCompletionStreamAsync(
        new ModelRequest<TextGenerationInput, ITextGenerationParameters>
        {
            Model = "qwen3.7-max",
            Input = new TextGenerationInput { Messages = messages },
            Parameters = new TextGenerationParameters
            {
                ResultFormat = "message",
                IncrementalOutput = true,
                Tools = tools,
                ToolChoice = ToolChoice.AutoChoice,
                ParallelToolCalls = true
            }
        });
    await foreach (var chunk in completion)
    {
        var choice = chunk.Output.Choices![0];
        if (choice.Message.ToolCalls is { Count: > 0 })
        {
            // arguments stream incrementally, collect them by the call index.
            foreach (var call in choice.Message.ToolCalls)
            {
                if (arguments.TryGetValue(call.Index, out var partial) == false)
                {
                    partial = new StringBuilder();
                    arguments[call.Index] = partial;
                    toolCalls.Add(call);
                }

                partial.Append(call.Function.Arguments);
            }

            continue;
        }

        reply.Append(choice.Message.Content);
    }

    if (toolCalls.Count == 0)
    {
        Console.Write(reply); // final answer
        break;
    }

    foreach (var call in toolCalls)
    {
        call.Function.Arguments = arguments[call.Index].ToString();
        Console.WriteLine($"调用：{call.Function.Name}({call.Function.Arguments})");
    }

    // Keep the request and the tool calls in the conversation, then answer with tool results.
    messages.Add(TextChatMessage.Assistant(reply.ToString(), toolCalls: toolCalls));
    foreach (var call in toolCalls)
    {
        var result = ExecuteTool(call.Function.Name, call.Function.Arguments);
        Console.WriteLine($"结果：{result}");
        messages.Add(TextChatMessage.Tool(result, call.Id));
    }
}

string ExecuteTool(string name, string arguments)
{
    var city = JsonDocument.Parse(arguments).RootElement.GetProperty("city").GetString();
    return $"{city} 晴，22 摄氏度，微风"; // replace with your own implementation
}
`;
