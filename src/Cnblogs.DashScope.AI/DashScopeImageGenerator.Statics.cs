using System.Drawing;
using Cnblogs.DashScope.Core;
using Microsoft.Extensions.AI;

namespace Cnblogs.DashScope.AI;

public sealed partial class DashScopeImageGenerator
{
    /// <summary>
    /// The key of the additional properties of the options that carries the raw parameters.
    /// </summary>
    private const string RawPropertyKey = "raw";

    /// <summary>
    /// The key of the additional properties of the options that carries the raw input of the
    /// asynchronous text-to-image and image-to-image APIs.
    /// </summary>
    private const string InputPropertyKey = "input";

    /// <summary>
    /// The edit function of wanx2.1-imageedit that edits an image by the description of the
    /// prompt, the one an edit of Microsoft.Extensions.AI asks for.
    /// </summary>
    private const string DescriptionEditFunction = "description_edit";

    /// <summary>
    /// The model that edits by function: its edit functions (doodle, expand, super resolution ...)
    /// take one base image each.
    /// </summary>
    private const string FunctionEditModelPrefix = "wanx2.1-imageedit";

    /// <summary>
    /// The top-level media type of an image, the way the contents of the original images are
    /// told from the other contents.
    /// </summary>
    private const string ImageTopLevelMediaType = "image";

    /// <summary>
    /// The start of the media type of an image, the way a media type reported for an image is
    /// checked.
    /// </summary>
    private const string ImageMediaTypePrefix = "image/";

    /// <summary>
    /// The media type of an image whose url names no known extension: the service documents png
    /// for its image models.
    /// </summary>
    private const string DefaultImageMediaType = "image/png";

    /// <summary>
    /// The models that are not served by the synchronous multimodal generation API, with the
    /// asynchronous API that serves each of them for text-to-image and for editing. Add a model
    /// here only after verifying it against the real service. Every other model goes to the
    /// synchronous API, see <see cref="ResolveEndpoint" />.
    /// </summary>
    private static readonly (string[] ModelPrefixes, DashScopeImageGenerationEndpoint TextToImage, DashScopeImageGenerationEndpoint Editing)[]
        TaskModels =
        [
            // the image models supplied directly by kling and vidu
            (["kling/", "vidu/"], DashScopeImageGenerationEndpoint.ImageGenerationTask, DashScopeImageGenerationEndpoint.ImageGenerationTask),
            // the text-to-image models up to wan2.5: they edit on the image-to-image API if at all, the service decides
            (
                ["wanx-v1", "wanx2.0-t2i", "wanx2.1-t2i", "wan2.2-t2i", "wan2.5-t2i"],
                DashScopeImageGenerationEndpoint.ImageSynthesisTask,
                DashScopeImageGenerationEndpoint.Image2ImageSynthesisTask),
            (["wanx2.1-imageedit", "wan2.5-i2i"], DashScopeImageGenerationEndpoint.Image2ImageSynthesisTask, DashScopeImageGenerationEndpoint.Image2ImageSynthesisTask)
        ];

    /// <summary>
    /// Resolves the API a request goes to by its model: the asynchronous API that serves the
    /// models the synchronous one does not (see <see cref="TaskModels" />), the synchronous
    /// multimodal generation API for every other model, which rejects the models it does not
    /// serve. The model ids carry snapshot suffixes (e.g. <c>qwen-image-2.0-2026-03-03</c>), so
    /// they are matched by prefix and without regard to case.
    /// </summary>
    /// <param name="modelId">The model of the request.</param>
    /// <param name="editing">Whether the request edits original images.</param>
    /// <returns>The API to call.</returns>
    private static DashScopeImageGenerationEndpoint ResolveEndpoint(string modelId, bool editing)
    {
        foreach (var (prefixes, textToImage, edit) in TaskModels)
        {
            if (prefixes.Any(prefix => modelId.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
            {
                return editing ? edit : textToImage;
            }
        }

        return DashScopeImageGenerationEndpoint.MultimodalGeneration;
    }

    private static bool IsFunctionEdit(string modelId)
        => modelId.StartsWith(FunctionEditModelPrefix, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// The urls of the original images of a request, in their order: the url of a
    /// <see cref="UriContent" />, the bytes of a <see cref="DataContent" /> as a base64 data uri
    /// (the data uri of a <see cref="DataContent" /> is read off its bytes, whatever form it was
    /// created in). Both ways are taken by every image API of the service. Null when the request
    /// has no original image, which makes it a text-to-image request.
    /// </summary>
    /// <exception cref="NotSupportedException">An original image is anything but an image, or is
    /// an image without bytes.</exception>
    private static List<string>? ToImageUrls(IEnumerable<AIContent>? originalImages)
    {
        if (originalImages is null)
        {
            return null;
        }

        List<string>? urls = null;
        foreach (var content in originalImages)
        {
            var url = content switch
            {
                null => null,
                DataContent { Data.Length: > 0 } data when data.HasTopLevelMediaType(ImageTopLevelMediaType) =>
                    MultimodalMessageContent.ImageContent(data.Data.Span, data.MediaType).Image,
                UriContent uri when uri.HasTopLevelMediaType(ImageTopLevelMediaType) => uri.Uri.AbsoluteUri,
                _ => throw NotAnImage(content)
            };
            if (url is not null)
            {
                (urls ??= []).Add(url);
            }
        }

        return urls;
    }

    /// <summary>
    /// The error for a content of the original images that is no image an image API can read.
    /// </summary>
    private static NotSupportedException NotAnImage(AIContent content)
    {
        // the Uri of a DataContent is built lazily, an empty one would turn into an empty data uri
        var description = content switch
        {
            DataContent { Data.Length: 0 } data when data.HasTopLevelMediaType(ImageTopLevelMediaType) => "a DataContent without image bytes",
            DataContent data => $"a DataContent of the media type {data.MediaType}",
            UriContent uri => $"a UriContent of the media type {uri.MediaType}",
            _ => $"a {content.GetType().Name}"
        };
        return new NotSupportedException(
            "An original image of an image generation request has to be an image: a DataContent with image bytes or"
            + $" a UriContent of an image media type, not {description}.");
    }

    /// <summary>
    /// The contents of the user message of the synchronous API and of the image generation task:
    /// the original images first, the prompt last, the way the documentation of the service
    /// orders them.
    /// </summary>
    private static List<MultimodalMessageContent> ToMessageContents(List<string>? images, string prompt)
    {
        var contents = images?.Select(image => MultimodalMessageContent.ImageContent(image)).ToList() ?? [];
        contents.Add(MultimodalMessageContent.TextContent(prompt));
        return contents;
    }

    /// <summary>
    /// The images of the choices of a response, in the order of the service. A content that is
    /// no image (z-image answers the prompt back as a text content) is left out.
    /// </summary>
    private static List<(string Url, object Raw)> SelectImages(IEnumerable<MultimodalChoice>? choices)
        => choices?.SelectMany(choice => choice.Message.Content)
            .Where(content => string.IsNullOrEmpty(content.Image) == false)
            .Select(content => (content.Image!, (object)content))
            .ToList() ?? [];

    /// <summary>
    /// The images of the results of a task, in the order of the service: a result that failed
    /// carries a code and a message instead of the url.
    /// </summary>
    private static List<(string Url, object Raw)> SelectImages(IEnumerable<ImageSynthesisResult>? results)
        => results?.Where(result => string.IsNullOrEmpty(result.Url) == false)
            .Select(result => (result.Url!, (object)result))
            .ToList() ?? [];

    /// <summary>
    /// The images of the results of a style repaint task (wanx-style-repaint-v1).
    /// </summary>
    private static List<(string Url, object Raw)> SelectImages(IEnumerable<ImageGenerationResult>? results)
        => results?.Select(result => (result.Url, (object)result)).ToList() ?? [];

    /// <summary>
    /// The size of the options as the service reads it, <c>width*height</c>. A size tier of the
    /// wan2.6 / wan2.7 image models (e.g. <c>1K</c>) is not a size of the options and goes into
    /// the raw parameters instead.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The width or the height is below 1.</exception>
    private static string? ToSize(Size? size)
    {
        if (size is not { } value)
        {
            return null;
        }

        if (value.Width < 1 || value.Height < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(ImageGenerationOptions.ImageSize),
                value,
                "The image size is a number of pixels for the width and the height, 1 at least.");
        }

        return $"{value.Width}*{value.Height}";
    }
}
