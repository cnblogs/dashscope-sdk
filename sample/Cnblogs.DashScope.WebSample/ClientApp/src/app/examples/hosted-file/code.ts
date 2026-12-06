/** The C# equivalent of what this page runs, for SDK users to copy into their own project. */
export const csharpSnippet = `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

// Upload the file through the OpenAI compatible file api (purpose file-extract): only ids of this
// upload work as fileid:// in a chat, and only qwen-doc-turbo reads hosted files (one per request).
await using var stream = File.OpenRead("report.pdf");
var file = await client.OpenAiCompatibleUploadFileAsync(stream, "report.pdf", "file-extract");
Console.WriteLine($"{file.Id}: {file.Filename} ({file.Bytes} bytes)");

// The file id goes into a system message (fileid://{id}) right before the message that uses it;
// a plain system message in front keeps the model from taking the file content as instructions.
var request = new ModelRequest<TextGenerationInput, ITextGenerationParameters>
{
    Model = "qwen-doc-turbo",
    Input = new TextGenerationInput
    {
        Messages =
        [
            new TextChatMessage("system", "You are a helpful assistant, answer with the content of the attached file."),
            new TextChatMessage("system", file.Id.ToUrl()),
            new TextChatMessage("user", "项目经理是谁？合同金额是多少？"),
        ]
    },
    Parameters = new TextGenerationParameters { ResultFormat = "message", IncrementalOutput = true }
};

await foreach (var chunk in client.GetTextCompletionStreamAsync(request))
{
    Console.Write(chunk.Output.Choices[0].Message?.Content);
}
`;
