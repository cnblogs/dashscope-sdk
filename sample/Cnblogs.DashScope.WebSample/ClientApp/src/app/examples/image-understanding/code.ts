/** The C# equivalent of what this page runs, for SDK users to copy into their own project. */
export const csharpSnippet = `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

// A public url, or the bytes of a local image (sent as a base64 data uri)
var messages = new List<MultimodalMessage>();
messages.Add(
    MultimodalMessage.User(
    [
        MultimodalMessageContent.ImageContent(
            "https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20250414/mqqmiy/animal_01.jpg"),
        MultimodalMessageContent.TextContent("这张图片里有什么？")
    ]));
var completion = client.GetMultimodalGenerationStreamAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "qwen3.7-plus",
        Input = new MultimodalInput() { Messages = messages },
        Parameters = new MultimodalParameters()
        {
            IncrementalOutput = true,
            EnableThinking = true,
            VlHighResolutionImages = true
        }
    });
await foreach (var chunk in completion)
{
    var choice = chunk.Output.Choices[0];
    if (string.IsNullOrEmpty(choice.Message.ReasoningContent) == false)
    {
        Console.Write(choice.Message.ReasoningContent);
        continue;
    }

    if (choice.Message.Content.Count > 0)
    {
        Console.Write(choice.Message.Content[0].Text);
    }
}`;
