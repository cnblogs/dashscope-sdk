/** The C# equivalent of what this page runs, for SDK users to copy into their own project. */
export const csharpSnippet = `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

// One call returns one page, PageSize is at most 200: raise PageNo to read the pages behind it.
// A filter that is not set is not sent; Name matches loosely, a model with any of Capabilities is listed.
var page = await client.ListModelsAsync(new ModelListQuery
{
    Name = "qwen",
    Capabilities = ["TG"],
    PageNo = 1,
    PageSize = 20
});
foreach (var modelInfo in page.Output.Models)
{
    Console.WriteLine(
        $"{modelInfo.Model}: {string.Join(", ", modelInfo.Capabilities)}, "
        + $"context {modelInfo.ModelInfo.ContextWindow?.ToString() ?? "-"}");
}

Console.WriteLine($"{page.Output.Total} models");
`;
