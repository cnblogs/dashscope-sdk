/** The C# equivalent of what this page runs, for SDK users to copy into their own project. */
export const csharpSnippet = `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

// One call returns one page, pageSize is at most 200: raise pageNo to read the pages behind it.
// A filter that is not set is not sent; name matches loosely, a model with any of capabilities is listed.
var page = await client.ListModelsAsync(name: "qwen", capabilities: ["TG"], pageNo: 1, pageSize: 20);
foreach (var modelInfo in page.Output.Models)
{
    Console.WriteLine(
        $"{modelInfo.Model}: {string.Join(", ", modelInfo.Capabilities)}, "
        + $"context {modelInfo.ModelInfo.ContextWindow?.ToString() ?? "-"}");
}

Console.WriteLine($"{page.Output.Total} models");
`;
