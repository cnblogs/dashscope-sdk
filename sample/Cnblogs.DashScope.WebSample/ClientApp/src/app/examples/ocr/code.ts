/** The C# equivalent of what this page runs, for SDK users to copy into their own project. */
export const csharpSnippet = `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

// A public url, or the bytes of a local image (sent as a base64 data uri); enableRotate helps
// with skewed scans.
var messages = new List<MultimodalMessage>();
messages.Add(
    MultimodalMessage.User(
    [
        MultimodalMessageContent.ImageContent(File.ReadAllBytes("doc-sample.png"), "image/png", enableRotate: true),
    ]));
var completion = client.GetMultimodalGenerationStreamAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "qwen3.5-ocr",
        Input = new MultimodalInput { Messages = messages },
        Parameters = new MultimodalParameters
        {
            IncrementalOutput = true,
            OcrOptions = new MultimodalOcrOptions
            {
                // text_recognition / advanced_recognition / table_parsing /
                // formula_recognition / document_parsing / key_information_extraction
                Task = "text_recognition"
            }
        }
    });
await foreach (var chunk in completion)
{
    var choice = chunk.Output.Choices[0];
    if (choice.Message.Content.Count > 0)
    {
        Console.Write(choice.Message.Content[0].Text);
    }
}`;
