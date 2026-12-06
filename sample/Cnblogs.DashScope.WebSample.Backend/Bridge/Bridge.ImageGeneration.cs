using System.Runtime.InteropServices.JavaScript;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.WebSample.Backend.Models;

namespace Cnblogs.DashScope.WebSample.Backend;

// The synchronous image APIs: text-to-image and image editing both run through
// GetMultimodalGenerationAsync with one user message (a text for generation, input images plus a
// text instruction for editing). The generated images come back as signed download urls inside
// the message content, so the frontend can show them directly.
internal static partial class Bridge
{
    /// <summary>
    /// Generate images from a text prompt through the synchronous multimodal generation API
    /// (z-image-turbo, the qwen-image models, wan2.7-image), returns
    /// <c>{ images: [{ url }], usage?, requestId }</c>, throws on failure.
    /// </summary>
    /// <param name="requestJson">
    /// <c>{ model, prompt, negativePrompt?, size?, n?, seed?, promptExtend?, watermark?, thinkingMode? }</c>,
    /// every optional member is only sent when present.
    /// </param>
    /// <param name="operationId">Id of the operation, lets the frontend cancel the request.</param>
    [JSExport]
    internal static async Task<string> GenerateImagesAsync(string requestJson, string operationId)
    {
        var request = Deserialize<ImageGenerationRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var response = await Client.GetMultimodalGenerationAsync(
                new ModelRequest<MultimodalInput, IMultimodalParameters>
                {
                    Model = request.Model,
                    Input = new MultimodalInput
                    {
                        Messages = [MultimodalMessage.User([MultimodalMessageContent.TextContent(request.Prompt)])]
                    },
                    Parameters = ImageGenerationParameters(
                        request.Size,
                        request.N,
                        request.NegativePrompt,
                        request.Seed,
                        request.PromptExtend,
                        request.Watermark,
                        request.ThinkingMode),
                },
                cancellationToken);
            return ImageGenerationResultJson(response);
        }
        finally
        {
            EndOperation(operationId);
        }
    }

    /// <summary>
    /// Edit one or more input images following a text instruction through the synchronous
    /// multimodal generation API (the qwen-image 2.0/2.1/3.0 series), returns
    /// <c>{ images: [{ url }], usage?, requestId }</c>, throws on failure.
    /// </summary>
    /// <param name="requestJson">
    /// <c>{ model, prompt, images: [url|dataUri, ...], size?, n? }</c>, one to a few input images
    /// before the text instruction, the count of outputs is usually 1.
    /// </param>
    /// <param name="operationId">Id of the operation, lets the frontend cancel the request.</param>
    [JSExport]
    internal static async Task<string> EditImagesAsync(string requestJson, string operationId)
    {
        var request = Deserialize<ImageEditingRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var contents = new List<MultimodalMessageContent>(request.Images.Count + 1);
            contents.AddRange(request.Images.Select(url => MultimodalMessageContent.ImageContent(url)));
            contents.Add(MultimodalMessageContent.TextContent(request.Prompt));
            var response = await Client.GetMultimodalGenerationAsync(
                new ModelRequest<MultimodalInput, IMultimodalParameters>
                {
                    Model = request.Model,
                    Input = new MultimodalInput { Messages = [MultimodalMessage.User(contents)] },
                    Parameters = ImageGenerationParameters(request.Size, request.N),
                },
                cancellationToken);
            return ImageGenerationResultJson(response);
        }
        finally
        {
            EndOperation(operationId);
        }
    }

    // Null members stay behind (WhenWritingNull), so a model only sees the parameters it was given.
    private static MultimodalParameters ImageGenerationParameters(
        string? size = null,
        int? n = null,
        string? negativePrompt = null,
        ulong? seed = null,
        bool? promptExtend = null,
        bool? watermark = null,
        bool? thinkingMode = null)
        => new()
        {
            Size = size,
            N = n,
            NegativePrompt = negativePrompt,
            Seed = seed,
            PromptExtend = promptExtend,
            Watermark = watermark,
            ThinkingMode = thinkingMode,
        };

    // z-image models also return the (rewritten) prompt as a text content: keep the image ones only.
    private static string ImageGenerationResultJson(ModelResponse<MultimodalOutput, MultimodalTokenUsage> response)
    {
        var urls = response.Output.Choices?
            .SelectMany(choice => choice.Message.Content)
            .Where(content => string.IsNullOrWhiteSpace(content.Image) == false)
            .Select(content => content.Image)
            .ToList();
        if (urls is not { Count: > 0 })
        {
            throw new InvalidOperationException("The response carried no image.");
        }

        var usage = response.Usage;
        return Serialize(new
        {
            images = urls.Select(url => new { url }).ToList(),
            usage = usage is null
                ? null
                : new
                {
                    imageCount = usage.ImageCount,
                    inputTokens = usage.InputTokens,
                    outputTokens = usage.OutputTokens,
                    totalTokens = usage.TotalTokens
                },
            requestId = response.RequestId,
        });
    }
}
