using System.Runtime.InteropServices.JavaScript;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.WebSample.Backend.Models;

namespace Cnblogs.DashScope.WebSample.Backend;

// The model catalog (GET /api/v1/models). Only reachable from the workspace domain from a
// browser: the shared domain answers the CORS preflight of the route with 403.
internal static partial class Bridge
{
    /// <summary>
    /// Query one page of the Bailian model list, returns
    /// <c>{ requestId, total, pageNo, pageSize, models: [{ model, name, provider, capabilities,
    /// features, contextWindow, maxInputTokens, maxOutputTokens, publishedTime }] }</c>, throws on
    /// failure.
    /// </summary>
    /// <param name="requestJson"><c>{ name?, capability?, pageNo, pageSize }</c>, <c>name</c> is a
    /// fuzzy match, <c>capability</c> a single code like <c>TG</c> or <c>VU</c>; empty values are
    /// not sent.</param>
    /// <param name="operationId">Cancellation handle of the call.</param>
    [JSExport]
    internal static async Task<string> ListModelsAsync(string requestJson, string operationId)
    {
        var request = Deserialize<ModelCatalogQueryDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var page = await Client.ListModelsAsync(
                new ModelListQuery
                {
                    Name = ModelCatalogNullOrWhiteSpace(request.Name),
                    Capabilities = ModelCatalogNullOrWhiteSpace(request.Capability) is { } capability
                        ? [capability]
                        : null,
                    PageNo = request.PageNo < 1 ? 1 : request.PageNo,
                    PageSize = request.PageSize is < 1 or > 200 ? 20 : request.PageSize,
                },
                cancellationToken);
            return Serialize(new
            {
                requestId = page.RequestId,
                total = page.Output.Total,
                pageNo = page.Output.PageNo,
                pageSize = page.Output.PageSize,
                models = page.Output.Models
                    .Select(m => new
                    {
                        model = m.Model,
                        name = m.Name,
                        provider = m.Provider,
                        capabilities = m.Capabilities,
                        features = m.Features,
                        contextWindow = m.ModelInfo.ContextWindow,
                        maxInputTokens = m.ModelInfo.MaxInputTokens,
                        maxOutputTokens = m.ModelInfo.MaxOutputTokens,
                        publishedTime = m.PublishedTime,
                    })
                    .ToList()
            });
        }
        finally
        {
            EndOperation(operationId);
        }
    }

    private static string? ModelCatalogNullOrWhiteSpace(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
