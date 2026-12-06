/** The C# equivalent of what this page runs, for SDK users to copy into their own project. */
export const csharpSnippet = `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

// A local file has to be uploaded first: UploadTemporaryFileAsync(model, stream, "sample.mp4")
var videoUrl = "https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20251208/zpupby/3e81ef38-98f0-4d55-bbb6-259334ca18d0.mp4";
var messages = new List<MultimodalMessage>();
messages.Add(
    MultimodalMessage.User(
    [
        // fps = 2: one frame every half second becomes an input image
        MultimodalMessageContent.VideoContent(videoUrl, fps: 2),
        MultimodalMessageContent.TextContent("这段视频里发生了什么？")
    ]));
var completion = client.GetMultimodalGenerationStreamAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "qwen3.7-plus",
        Input = new MultimodalInput() { Messages = messages },
        Parameters = new MultimodalParameters() { IncrementalOutput = true }
    });
await foreach (var chunk in completion)
{
    var choice = chunk.Output.Choices[0];
    if (choice.Message.Content.Count > 0)
    {
        Console.Write(choice.Message.Content[0].Text);
    }
}`;
