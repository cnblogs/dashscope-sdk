/** The C# equivalent of what this page runs, for SDK users to copy into their own projects. */
export const csharpSnippet = /* language=csharp */ `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

// Local images can also be sent as a base64 data uri (what this page does) or through the
// temporary upload api: UploadTemporaryFileAsync("qwen-image-3.0", stream, "scene.jpg").
var bytes = await File.ReadAllBytesAsync("scene.jpg");
var response = await client.GetMultimodalGenerationAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "qwen-image-3.0",
        Input = new MultimodalInput()
        {
            Messages = new List<MultimodalMessage>()
            {
                MultimodalMessage.User(
                [
                    MultimodalMessageContent.ImageContent(bytes, "image/jpeg"),
                    MultimodalMessageContent.TextContent("把天空和太阳改成夜晚的星空和月亮，草地和猫保持不变。")
                ])
            }
        },
        Parameters = new MultimodalParameters() { Size = "1024*1024" }
    });
var url = response.Output.Choices[0].Message.Content.First(c => c.Image is not null).Image;
Console.WriteLine($"Edited image url: {url}");
`;
