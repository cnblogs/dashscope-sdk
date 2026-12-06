using System.Runtime.InteropServices.JavaScript;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.WebSample.Backend.Models;

namespace Cnblogs.DashScope.WebSample.Backend;

// Multimodal embeddings: texts and images (url or base64 data uri) vectorized into one space.
internal static partial class Bridge
{
    /// <summary>
    /// Compute one embedding per non-empty text and image, returns
    /// <c>{ requestId, items: [{ index, type, dimensions }], vectors: [float[]], usage?:
    /// { inputTokens, outputTokens?, totalTokens?, imageTokens? } }</c>, throws on failure.
    /// The order of <c>items</c> and <c>vectors</c> is texts first, then images.
    /// </summary>
    /// <param name="requestJson"><c>{ model, texts: [string], images: [string] }</c>, an image is
    /// a publicly accessible url or a base64 data uri; empty entries are skipped. The models of
    /// this endpoint compute one vector per content and expect one member in each.</param>
    /// <param name="operationId">Cancellation handle of the call.</param>
    [JSExport]
    internal static async Task<string> GetMultimodalEmbeddingsAsync(string requestJson, string operationId)
    {
        var request = Deserialize<MultimodalEmbeddingRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var contents = request.Texts
                .Where(t => string.IsNullOrWhiteSpace(t) == false)
                .Select(t => new MultimodalEmbeddingContent(t.Trim()))
                .Concat(request.Images
                    .Where(i => string.IsNullOrWhiteSpace(i) == false)
                    .Select(i => new MultimodalEmbeddingContent(Image: i.Trim())))
                .ToList();
            if (contents.Count == 0)
            {
                throw new InvalidOperationException("The request carries no text and no image.");
            }

            var response = await Client.GetMultimodalEmbeddingsAsync(
                new ModelRequest<MultimodalEmbeddingInput, MultimodalEmbeddingParameters>
                {
                    Model = request.Model,
                    Input = new MultimodalEmbeddingInput { Contents = contents },
                },
                cancellationToken);
            var embeddings = response.Output.Embeddings.OrderBy(e => e.Index).ToList();
            return Serialize(new
            {
                requestId = response.RequestId,
                items = embeddings
                    .Select(e => new { index = e.Index, type = e.Type, dimensions = e.Embedding.Length })
                    .ToList(),
                vectors = embeddings.Select(e => e.Embedding).ToList(),
                usage = response.Usage is null
                    ? null
                    : new
                    {
                        inputTokens = response.Usage.InputTokens,
                        outputTokens = response.Usage.OutputTokens,
                        totalTokens = response.Usage.TotalTokens,
                        imageTokens = response.Usage.ImageTokens
                    }
            });
        }
        finally
        {
            EndOperation(operationId);
        }
    }
}
