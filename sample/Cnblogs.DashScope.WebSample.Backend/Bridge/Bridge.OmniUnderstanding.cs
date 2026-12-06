using System.Runtime.InteropServices.JavaScript;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.WebSample.Backend.Models;

namespace Cnblogs.DashScope.WebSample.Backend;

internal static partial class Bridge
{
    /// <summary>
    /// Stream an omni understanding through the DashScope multimodal endpoint: the question plus
    /// an optional image and an optional audio clip form one user message, every incremental
    /// frame arrives through <paramref name="onChunk"/> as an event envelope
    /// <c>{ type: 'delta', content, reasoning, usage, requestId }</c>, terminated by
    /// <c>{ type: 'done' }</c> / <c>{ type: 'cancelled' }</c> / <c>{ type: 'error', message }</c>.
    /// The thinking models deliver their thoughts in <c>reasoning</c>.
    /// </summary>
    /// <param name="requestJson">An <see cref="OmniUnderstandingRequestDto"/> as JSON.</param>
    /// <param name="operationId">The id that cancels the stream through <see cref="Cancel"/>.</param>
    /// <param name="onChunk">The callback that receives the event envelopes.</param>
    [JSExport]
    internal static async Task UnderstandOmniAsync(
        string requestJson,
        string operationId,
        [JSMarshalAs<JSType.Function<JSType.String>>] Action<string> onChunk)
    {
        var request = Deserialize<OmniUnderstandingRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var stream = Client.GetMultimodalGenerationStreamAsync(
                new ModelRequest<MultimodalInput, IMultimodalParameters>
                {
                    Model = request.Model,
                    Input = new MultimodalInput
                    {
                        Messages = [MultimodalMessage.User(OmniUnderstandingContents(request))]
                    },
                    Parameters = new MultimodalParameters
                    {
                        IncrementalOutput = true,
                        EnableThinking = request.EnableThinking
                    }
                },
                cancellationToken);
            await foreach (var frame in stream.WithCancellation(cancellationToken))
            {
                var choice = frame.Output.Choices is { Count: > 0 } choices ? choices[0] : null;
                var content = choice?.Message?.Content.FirstOrDefault()?.Text;
                var reasoning = choice?.Message?.ReasoningContent;
                var usage = frame.Usage;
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
                            totalTokens = usage.TotalTokens
                        },
                    requestId = frame.RequestId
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

    // image first, then audio, the text question last: the order the models read the contents in
    private static List<MultimodalMessageContent> OmniUnderstandingContents(
        OmniUnderstandingRequestDto request)
    {
        var contents = new List<MultimodalMessageContent>();
        if (request.ImageUrl is { Length: > 0 } imageUrl)
        {
            contents.Add(MultimodalMessageContent.ImageContent(imageUrl));
        }
        else if (request.ImageBase64 is { Length: > 0 } imageBase64)
        {
            contents.Add(MultimodalMessageContent.ImageContent(
                Convert.FromBase64String(imageBase64),
                OmniUnderstandingImageMediaType(request.ImageFormat)));
        }

        if (request.AudioUrl is { Length: > 0 } audioUrl)
        {
            contents.Add(MultimodalMessageContent.AudioContent(audioUrl));
        }
        else if (request.AudioBase64 is { Length: > 0 } audioBase64)
        {
            contents.Add(MultimodalMessageContent.AudioContent(
                Convert.FromBase64String(audioBase64),
                OmniUnderstandingAudioMediaType(request.AudioFormat)));
        }

        contents.Add(MultimodalMessageContent.TextContent(request.Question));
        return contents;
    }

    private static string OmniUnderstandingImageMediaType(string? format) => format?.Trim().ToLowerInvariant() switch
    {
        "png" or "image/png" => "image/png",
        "webp" or "image/webp" => "image/webp",
        "gif" or "image/gif" => "image/gif",
        "bmp" or "image/bmp" => "image/bmp",
        "jpg" or "jpeg" or "image/jpeg" => "image/jpeg",
        _ when format != null && format.Trim().ToLowerInvariant().StartsWith("image/") => format.Trim().ToLowerInvariant(),
        _ => "image/jpeg" // the upload input of the page only offers image/* files
    };

    private static string OmniUnderstandingAudioMediaType(string? format) => format?.Trim().ToLowerInvariant() switch
    {
        "wav" or "audio/wav" or "audio/x-wav" => "audio/wav",
        "mp3" or "audio/mp3" or "audio/mpeg" => "audio/mpeg",
        "m4a" or "audio/mp4" or "audio/m4a" => "audio/mp4",
        "aac" or "audio/aac" => "audio/aac",
        "opus" or "audio/opus" or "audio/ogg" => "audio/ogg",
        "flac" or "audio/flac" => "audio/flac",
        _ when format != null && format.Trim().ToLowerInvariant().StartsWith("audio/") => format.Trim().ToLowerInvariant(),
        _ => "audio/mpeg"
    };
}
