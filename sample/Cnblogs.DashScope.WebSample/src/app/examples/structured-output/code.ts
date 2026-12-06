/** The C# equivalent of what this page runs, for SDK users to copy into their own projects. */
export const csharpSnippet = /* language=csharp */ `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

// qwen3.7-max is served by the text generation endpoint, the other models of the page by the
// multimodal generation endpoint, which takes MultimodalMessage / MultimodalParameters instead
// of the text types.

var request = new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
{
    Model = "qwen3.7-max",
    Input = new TextGenerationInput()
    {
        Messages =
        [
            TextChatMessage.System("从文本中提取姓名和城市，以 JSON 输出"),
            TextChatMessage.User("张三住在杭州，李四住在上海。请提取第一个人的信息。")
        ]
    },
    Parameters = new TextGenerationParameters()
    {
        ResultFormat = "message",
        ResponseFormat = DashScopeResponseFormat.JsonObject, // force a JSON reply
        IncrementalOutput = true
    }
};

var reply = new StringBuilder();
await foreach (var chunk in client.GetTextCompletionStreamAsync(request))
{
    var content = chunk.Output.Choices![0].Message.Content;
    Console.Write(content);
    reply.Append(content);
}

// The reply is a JSON document, e.g. {"name":"张三","city":"杭州"}
var parsed = JsonNode.Parse(reply.ToString());
Console.WriteLine($"\nname = {parsed?["name"]}, city = {parsed?["city"]}");
`;
