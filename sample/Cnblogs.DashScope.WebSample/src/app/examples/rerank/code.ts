/** The C# equivalent of what this page runs, for SDK users to copy into their own projects. */
export const csharpSnippet = /* language=csharp */ `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

var response = await client.RerankDocumentsAsync(
    new ModelRequest<TextRerankInput, TextRerankParameters>
    {
        Model = "qwen3-rerank",
        Input = new TextRerankInput
        {
            Query = "什么是文本重排模型？",
            Documents = ["文档一", "文档二", "文档三"]
        },
        Parameters = new TextRerankParameters
        {
            TopN = 3, // the top ranked documents to return, all when unset
            ReturnDocuments = true // echo each document in its result, false by default
        }
    });
foreach (var result in response.Output.Results)
{
    Console.WriteLine($"{result.Index}: {result.RelevanceScore:F4} {result.Document?.Text}");
}
`;
