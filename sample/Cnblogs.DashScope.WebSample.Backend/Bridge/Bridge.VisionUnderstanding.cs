using System.Runtime.InteropServices.JavaScript;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.WebSample.Backend.Models;

namespace Cnblogs.DashScope.WebSample.Backend;

internal static partial class Bridge
{
    /// <summary>
    /// Stream an answer about an uploaded or linked image, each incremental chunk arrives through
    /// <paramref name="onChunk"/> as an envelope <c>{ type: 'delta', content?, reasoning?, usage?,
    /// requestId? }</c>, finished by <c>{ type: 'done' }</c>, <c>{ type: 'cancelled' }</c> or
    /// <c>{ type: 'error', message }</c>. Reasoning deltas are only present when the model emits
    /// them (thinking enabled).
    /// </summary>
    /// <param name="requestJson">
    /// <c>{ model, question, imageUrl | (imageBase64 + imageFormat), enableThinking? }</c>, the
    /// image is either a public url or a data uri media type plus the base64 of the file bytes.
    /// </param>
    /// <param name="operationId">Cancels the stream via <see cref="Cancel"/>.</param>
    /// <param name="onChunk">Called with one envelope json string per chunk.</param>
    [JSExport]
    internal static Task UnderstandImagesAsync(
        string requestJson,
        string operationId,
        [JSMarshalAs<JSType.Function<JSType.String>>] Action<string> onChunk)
    {
        var request = Deserialize<ImageUnderstandingRequestDto>(requestJson);
        var parameters = new MultimodalParameters { IncrementalOutput = true };
        if (request.EnableThinking.HasValue)
        {
            parameters.EnableThinking = request.EnableThinking;
        }

        return VisionUnderstandingStreamAsync(
            new ModelRequest<MultimodalInput, IMultimodalParameters>
            {
                Model = request.Model,
                Input = new MultimodalInput
                {
                    Messages =
                    [
                        MultimodalMessage.User(
                        [
                            VisionUnderstandingImageContent(request.ImageUrl, request.ImageBase64, request.ImageFormat),
                            MultimodalMessageContent.TextContent(request.Question)
                        ])
                    ]
                },
                Parameters = parameters
            },
            operationId,
            onChunk);
    }

    /// <summary>
    /// Stream an answer about a public video, envelopes as in <see cref="UnderstandImagesAsync"/>.
    /// The frames are sampled every 1/fps seconds when <c>fps</c> is set, the frame count is
    /// capped by <c>maxFrames</c> when set.
    /// </summary>
    /// <param name="requestJson"><c>{ model, videoUrl, question, fps?, maxFrames? }</c>.</param>
    /// <param name="operationId">Cancels the stream via <see cref="Cancel"/>.</param>
    /// <param name="onChunk">Called with one envelope json string per chunk.</param>
    [JSExport]
    internal static Task UnderstandVideoAsync(
        string requestJson,
        string operationId,
        [JSMarshalAs<JSType.Function<JSType.String>>] Action<string> onChunk)
    {
        var request = Deserialize<VideoUnderstandingRequestDto>(requestJson);
        return VisionUnderstandingStreamAsync(
            new ModelRequest<MultimodalInput, IMultimodalParameters>
            {
                Model = request.Model,
                Input = new MultimodalInput
                {
                    Messages =
                    [
                        MultimodalMessage.User(
                        [
                            new MultimodalMessageContent(
                                Video: MultimodalMessageVideoContent.Video(request.VideoUrl),
                                Fps: request.Fps,
                                MaxFrames: request.MaxFrames),
                            MultimodalMessageContent.TextContent(request.Question)
                        ])
                    ]
                },
                Parameters = new MultimodalParameters { IncrementalOutput = true }
            },
            operationId,
            onChunk);
    }

    /// <summary>
    /// Stream the text of an image with the qwen3.5-ocr model, envelopes as in
    /// <see cref="UnderstandImagesAsync"/>. An optional built-in task (text_recognition,
    /// advanced_recognition, table_parsing, formula_recognition, document_parsing,
    /// key_information_extraction) steers the extraction; the task result is returned as text
    /// only, the structured <c>OcrResult</c> of the sdk needs a non-streaming call.
    /// </summary>
    /// <param name="requestJson">
    /// <c>{ model, task?, imageUrl | (imageBase64 + imageFormat), enableRotate? }</c>.
    /// </param>
    /// <param name="operationId">Cancels the stream via <see cref="Cancel"/>.</param>
    /// <param name="onChunk">Called with one envelope json string per chunk.</param>
    [JSExport]
    internal static Task RecognizeTextAsync(
        string requestJson,
        string operationId,
        [JSMarshalAs<JSType.Function<JSType.String>>] Action<string> onChunk)
    {
        var request = Deserialize<TextRecognitionRequestDto>(requestJson);
        MultimodalOcrOptions? ocrOptions = null;
        if (string.IsNullOrWhiteSpace(request.Task) == false)
        {
            ocrOptions = new MultimodalOcrOptions { Task = request.Task };
        }

        return VisionUnderstandingStreamAsync(
            new ModelRequest<MultimodalInput, IMultimodalParameters>
            {
                Model = request.Model,
                Input = new MultimodalInput
                {
                    Messages =
                    [
                        MultimodalMessage.User(
                        [
                            VisionUnderstandingImageContent(request.ImageUrl, request.ImageBase64, request.ImageFormat, request.EnableRotate)
                        ])
                    ]
                },
                Parameters = new MultimodalParameters { IncrementalOutput = true, OcrOptions = ocrOptions }
            },
            operationId,
            onChunk);
    }

    // Pump a multimodal generation stream as delta envelopes, shared by the three
    // vision-understanding bridge methods.
    private static async Task VisionUnderstandingStreamAsync(
        ModelRequest<MultimodalInput, IMultimodalParameters> modelRequest,
        string operationId,
        Action<string> onChunk)
    {
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var stream = Client.GetMultimodalGenerationStreamAsync(modelRequest, cancellationToken);
            await foreach (var chunk in stream.WithCancellation(cancellationToken))
            {
                var choice = chunk.Output.Choices is { Count: > 0 } choices ? choices[0] : null;
                var content = choice?.Message?.Content is { Count: > 0 } contents ? contents[0].Text : null;
                var reasoning = choice?.Message?.ReasoningContent;
                var usage = chunk.Usage;
                onChunk(Serialize(new
                {
                    type = "delta",
                    content,
                    reasoning,
                    usage = usage is null
                        ? null
                        : new
                        {
                            inputTokens = usage.InputTokens,
                            outputTokens = usage.OutputTokens,
                            totalTokens = usage.TotalTokens,
                            reasoningTokens = usage.OutputTokensDetails?.ReasoningTokens,
                            imageTokens = usage.ImageTokens,
                            videoTokens = usage.VideoTokens
                        },
                    requestId = chunk.RequestId
                }));
            }

            onChunk(Serialize(new { type = "done" }));
        }
        catch (OperationCanceledException)
        {
            onChunk(Serialize(new { type = "cancelled" }));
        }
        catch (Exception exception)
        {
            onChunk(Serialize(new { type = "error", message = Describe(exception) }));
        }
        finally
        {
            EndOperation(operationId);
        }
    }

    private static MultimodalMessageContent VisionUnderstandingImageContent(
        string? url,
        string? base64,
        string? mediaType,
        bool? enableRotate = null)
    {
        if (string.IsNullOrWhiteSpace(base64) == false)
        {
            return MultimodalMessageContent.ImageContent(
                Convert.FromBase64String(base64),
                string.IsNullOrWhiteSpace(mediaType) ? "image/jpeg" : mediaType,
                enableRotate: enableRotate);
        }

        return MultimodalMessageContent.ImageContent(
            url ?? throw new ArgumentException("An image url or an image base64 is required.", nameof(url)),
            enableRotate: enableRotate);
    }
}
