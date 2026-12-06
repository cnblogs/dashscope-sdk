/** The C# equivalent of what this page runs, for SDK users to copy into their own projects. */
export const csharpSnippet = /* language=csharp */ `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

var request = new ModelRequest<MultimodalInput, IMultimodalParameters>
{
    Model = "qwen3.8-omni-flash",
    Input = new MultimodalInput
    {
        Messages =
        [
            MultimodalMessage.User(
            [
                // a publicly accessible url; a local file goes as base64:
                // MultimodalMessageContent.ImageContent(File.ReadAllBytes("scene.jpg"), "image/jpeg")
                MultimodalMessageContent.ImageContent("https://dashscope.oss-cn-beijing.aliyuncs.com/images/dog_and_girl.jpeg"),
                // MultimodalMessageContent.AudioContent(File.ReadAllBytes("speech.wav"), "audio/wav")
                MultimodalMessageContent.TextContent("图片里有什么？请用一句话回答。")
            ])
        ]
    },
    Parameters = new MultimodalParameters
    {
        IncrementalOutput = true,
        EnableThinking = true // qwen3.8-omni-flash thinks by default, false turns it off
    }
};

await foreach (var frame in client.GetMultimodalGenerationStreamAsync(request))
{
    var message = frame.Output.Choices[0].Message;
    if (string.IsNullOrEmpty(message.ReasoningContent) == false)
    {
        Console.Write(message.ReasoningContent); // reasoning of the thinking models
        continue;
    }

    Console.Write(message.Content[0].Text);      // answer
}
`;
