/** The C# equivalent of what this page runs, for SDK users to copy into their own projects. */
export const csharpSnippet = /* language=csharp */ `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

var response = await client.GetMultimodalGenerationAsync(new ModelRequest<MultimodalInput, IMultimodalParameters>
{
    Model = "qwen3.8-omni-flash",
    Input = new MultimodalInput
    {
        Messages =
        [
            MultimodalMessage.User(
            [
                // a publicly accessible url; a local file goes as base64:
                // MultimodalMessageContent.AudioContent(File.ReadAllBytes("speech.wav"), "audio/wav")
                MultimodalMessageContent.AudioContent("https://dashscope.oss-cn-beijing.aliyuncs.com/audios/welcome.mp3"),
                MultimodalMessageContent.TextContent("这段音频里说了什么？")
            ])
        ]
    }
});

Console.WriteLine(response.Output.Choices[0].Message.Content[0].Text);
`;
