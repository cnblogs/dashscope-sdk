using System.Runtime.InteropServices.JavaScript;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.WebSample.Backend.Models;

namespace Cnblogs.DashScope.WebSample.Backend;

// Image and video generation, both are async tasks: create the task, then let the frontend poll
// the task status until it leaves the pending/running states. Status strings are the raw
// DashScope task statuses (PENDING/RUNNING/SUCCEEDED/FAILED/UNKNOWN/...).
internal static partial class Bridge
{
    /// <summary>
    /// Create an image generation task (wan2.7-image, qwen-image-3.0: the task API of the image
    /// models that also answer synchronously), returns <c>{ taskId }</c>, throws on failure.
    /// </summary>
    [JSExport]
    internal static async Task<string> CreateImageSynthesisTaskAsync(string requestJson, string operationId)
    {
        var request = Deserialize<ImageSynthesisRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var response = await Client.CreateImageGenerationTaskAsync(
                new ModelRequest<ImageGenerationInput, IMultimodalParameters>
                {
                    Model = request.Model,
                    Input = new ImageGenerationInput
                    {
                        Messages = [MultimodalMessage.User([MultimodalMessageContent.TextContent(request.Prompt)])]
                    },
                    Parameters = new MultimodalParameters { Size = request.Size, N = request.N },
                },
                cancellationToken);
            return Serialize(new { taskId = response.Output.TaskId });
        }
        finally
        {
            EndOperation(operationId);
        }
    }

    /// <summary>
    /// Query an image generation task, returns
    /// <c>{ status, results?: [{ url }], usage?: { imageCount }, message? }</c>, throws on failure.
    /// </summary>
    [JSExport]
    internal static async Task<string> GetImageSynthesisTaskAsync(string taskId, string operationId)
    {
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var task = await Client.GetImageGenerationTaskAsync(taskId, cancellationToken);
            return Serialize(new
            {
                status = task.Output.TaskStatus.ToString().ToUpperInvariant(),
                results = task.Output.Choices?
                    .SelectMany(choice => choice.Message.Content)
                    .Where(content => string.IsNullOrWhiteSpace(content.Image) == false)
                    .Select(content => new { url = content.Image })
                    .ToList(),
                // the qwen-image-3.0 series counts the images in OutputImageCount instead
                usage = task.Usage is null
                    ? null
                    : new { imageCount = task.Usage.ImageCount ?? task.Usage.OutputImageCount },
                message = task.Output.Message,
            });
        }
        finally
        {
            EndOperation(operationId);
        }
    }

    /// <summary>
    /// Create a video synthesis task, returns <c>{ taskId }</c>, throws on failure.
    /// </summary>
    [JSExport]
    internal static async Task<string> CreateVideoSynthesisTaskAsync(string requestJson, string operationId)
    {
        var request = Deserialize<VideoSynthesisRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var response = await Client.CreateVideoSynthesisTaskAsync(
                new ModelRequest<VideoSynthesisInput, IVideoSynthesisParameters>
                {
                    Model = request.Model,
                    Input = new VideoSynthesisInput { Prompt = request.Prompt },
                    // the page sends what each model accepts: wan3.0-video starts at 480P, the
                    // wan2.7 models take 720P or 1080P only
                    Parameters = new VideoSynthesisParameters
                    {
                        Resolution = request.Resolution,
                        Ratio = request.Ratio,
                        Duration = request.Duration
                    },
                },
                cancellationToken);
            return Serialize(new { taskId = response.Output.TaskId });
        }
        finally
        {
            EndOperation(operationId);
        }
    }

    /// <summary>
    /// Query a video synthesis task, returns <c>{ status, videoUrl?, message? }</c>, throws on failure.
    /// </summary>
    [JSExport]
    internal static async Task<string> GetVideoSynthesisTaskAsync(string taskId, string operationId)
    {
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var task = await Client.GetVideoSynthesisTaskAsync(taskId, cancellationToken);
            return Serialize(new
            {
                status = task.Output.TaskStatus.ToString().ToUpperInvariant(),
                videoUrl = task.Output.VideoUrl ?? task.Output.OutputVideoUrl,
                message = task.Output.Message,
            });
        }
        finally
        {
            EndOperation(operationId);
        }
    }

    private static VideoSynthesisInput ToVideoSynthesisInput(VideoSynthesisRequestDto request)
    {
        var input = new VideoSynthesisInput { Prompt = request.Prompt };
        if (string.IsNullOrWhiteSpace(request.ImageUrl) == false)
        {
            // the first frame image of image-to-video, both models of the page take it as a media item
            input.Media = [new VideoSynthesisMedia("first_frame", request.ImageUrl)];
        }

        return input;
    }
}
