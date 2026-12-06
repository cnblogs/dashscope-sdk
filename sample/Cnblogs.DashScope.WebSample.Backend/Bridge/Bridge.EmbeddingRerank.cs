using System.Runtime.InteropServices.JavaScript;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.WebSample.Backend.Models;

namespace Cnblogs.DashScope.WebSample.Backend;

internal static partial class Bridge
{
    /// <summary>
    /// Compute the embedding of every text and return <c>{ vectors, usage }</c>, throws on
    /// failure.
    /// </summary>
    [JSExport]
    internal static async Task<string> GetEmbeddingsAsync(string requestJson, string operationId)
    {
        var request = Deserialize<EmbeddingRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var response = await Client.GetEmbeddingsAsync(
                new ModelRequest<TextEmbeddingInput, ITextEmbeddingParameters>
                {
                    Model = request.Model,
                    Input = new TextEmbeddingInput { Texts = request.Texts },
                },
                cancellationToken);
            return Serialize(new
            {
                vectors = response.Output.Embeddings
                    .OrderBy(e => e.TextIndex)
                    .Select(e => e.Embedding)
                    .ToList(),
                usage = response.Usage is null
                    ? null
                    : new
                    {
                        inputTokens = response.Usage.InputTokens,
                        totalTokens = response.Usage.TotalTokens,
                    },
            });
        }
        finally
        {
            EndOperation(operationId);
        }
    }

    /// <summary>
    /// Rank the documents against the query, most relevant first, and return
    /// <c>{ results: [{ index, relevanceScore, document }], usage }</c>, throws on failure.
    /// </summary>
    [JSExport]
    internal static async Task<string> RerankDocumentsAsync(string requestJson, string operationId)
    {
        var request = Deserialize<RerankRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var response = await Client.RerankDocumentsAsync(
                new ModelRequest<TextRerankInput, TextRerankParameters>
                {
                    Model = request.Model,
                    Input = new TextRerankInput
                    {
                        Query = request.Query,
                        Documents = request.Documents.Select(d => new TextRerankContent(d)).ToList(),
                    },
                    Parameters = new TextRerankParameters { ReturnDocuments = true },
                },
                cancellationToken);
            return Serialize(new
            {
                results = response.Output.Results
                    .Select(r => new
                    {
                        index = r.Index,
                        relevanceScore = r.RelevanceScore,
                        document = r.Document?.Text ?? request.Documents.ElementAtOrDefault(r.Index),
                    })
                    .ToList(),
                usage = response.Usage is null ? null : new { totalTokens = response.Usage.TotalTokens },
            });
        }
        finally
        {
            EndOperation(operationId);
        }
    }
}
