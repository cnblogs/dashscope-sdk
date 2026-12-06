/** The C# equivalent of what this page runs, for SDK users to copy into their own projects. */
export const csharpSnippet = /* language=csharp */ `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

// qwen3.7-max is served by the text generation endpoint, the other models of the page by the
// multimodal generation endpoint, which takes MultimodalMessage / MultimodalParameters instead
// of the text types.

var request = new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
{
    Model = "qwen3.7-max",
    Input = new TextGenerationInput() { Messages = [TextChatMessage.User("今天杭州的天气怎么样？")] },
    Parameters = new TextGenerationParameters()
    {
        ResultFormat = "message",
        EnableSearch = true,
        SearchOptions = new SearchOptions()
        {
            SearchStrategy = "standard",   // turbo/standard/max
            EnableCitation = true,         // the answer cites sources as [1], [2], ...
            EnableSource = true            // return the source list in SearchInfo
        },
        IncrementalOutput = true
    }
};

await foreach (var chunk in client.GetTextCompletionStreamAsync(request))
{
    var search = chunk.Output.SearchInfo;
    if (search != null)
    {
        foreach (var result in search.SearchResults)
        {
            Console.WriteLine($"[{result.Index}] {result.Title} - {result.SiteName}, {result.Url}");
        }
    }

    Console.Write(chunk.Output.Choices![0].Message.Content);
    if (chunk.Usage is { } usage)
    {
        Console.WriteLine($"\nUsage: {usage.InputTokens} in / {usage.OutputTokens} out, "
            + $"searches: {usage.Plugins?.Search?.Count}");
    }
}
`;
