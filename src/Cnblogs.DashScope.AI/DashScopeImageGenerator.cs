using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Cnblogs.DashScope.AI.Internals;
using Cnblogs.DashScope.Core;
using Microsoft.Extensions.AI;

namespace Cnblogs.DashScope.AI;

/// <summary>
/// <see cref="IImageGenerator" /> implemented with the image generation APIs of DashScope.
/// </summary>
/// <remarks>
/// <para>
/// Every call answers the finished images. The API it calls is picked by the model of the request
/// (<see cref="ImageGenerationOptions.ModelId" />, or the model passed to the constructor): the
/// models with a synchronous API (the qwen-image models, the wan2.6 / wan2.7 image models,
/// z-image) are called there (<see cref="IDashScopeClient.GetMultimodalGenerationAsync" />); the
/// models that are served asynchronously only are called on the task API that serves them
/// (<see cref="IDashScopeClient.CreateImageGenerationTaskAsync" /> for kling and vidu,
/// <see cref="IDashScopeClient.CreateImageSynthesisTaskAsync" /> for the wanx2.0 / wanx2.1 /
/// wan2.2 / wan2.5 text-to-image models,
/// <see cref="IDashScopeClient.CreateImage2ImageSynthesisTaskAsync" /> for wan2.5-i2i-preview and
/// wanx2.1-imageedit), and the task is queried until it ends, with
/// <see cref="DashScopeImageGeneratorOptions.PollingInterval" /> between two queries. An unknown
/// model goes to the synchronous API, where the service rejects the models it does not serve;
/// <see cref="DashScopeImageGeneratorOptions.Endpoint" /> fixes the API instead.
/// </para>
/// <para>
/// A request without original images is a text-to-image call, one with original images edits
/// them by the prompt (the images come first, the prompt last). The images are sent the way the
/// service takes them: the url of a <see cref="UriContent" />, the bytes of a <see cref="DataContent" />
/// as a base64 data uri. Any other content of the original images throws a
/// <see cref="NotSupportedException" />. wanx2.1-imageedit edits one image by function: it gets it
/// as the base image and <c>description_edit</c> as the function unless the raw input names one,
/// and a request with other than exactly one image throws a <see cref="NotSupportedException" />.
/// </para>
/// <para>
/// <see cref="ImageGenerationOptions.Count" /> is sent as <c>n</c>, 1 when it is left out (the
/// service would default to 4 for the wan text-to-image models), and
/// <see cref="ImageGenerationOptions.ImageSize" /> as <c>size</c> (<c>width*height</c>). A size
/// tier of the wan2.6 / wan2.7 image models (e.g. <c>1K</c>) goes into the raw parameters. The
/// service answers png images only, so <see cref="ImageGenerationOptions.MediaType" /> has no
/// mapping, and neither has <see cref="ImageGenerationOptions.StreamingCount" />.
/// </para>
/// <para>
/// The settings the options don't expose (prompt_extend, seed, watermark, enable_thinking,
/// aspect_ratio ...) go into the parameters of the API the request goes to
/// (<see cref="MultimodalParameters" />, <see cref="ImageSynthesisParameters" /> or
/// <see cref="Image2ImageSynthesisParameters" />) returned by
/// <see cref="ImageGenerationOptions.RawRepresentationFactory" /> or passed as the <c>raw</c>
/// entry of <see cref="ImageGenerationOptions.AdditionalProperties" />. The members the
/// asynchronous text-to-image and image-to-image APIs read from their input instead
/// (negative_prompt, function, mask_image_url ...) go into an <see cref="ImageSynthesisInput" />
/// or an <see cref="Image2ImageSynthesisInput" /> passed as the <c>input</c> entry. The members
/// they leave unset are filled from the options, the prompt and the images of the request replace
/// theirs, and the instances are never edited in place.
/// </para>
/// <para>
/// The images come back as <see cref="UriContent" />s, the urls are valid for 24 hours. With
/// <see cref="ImageGenerationResponseFormat.Data" /> they are downloaded with
/// <see cref="IDashScopeClient.DownloadFromUrlAsync" /> and come back as <see cref="DataContent" />s;
/// <see cref="ImageGenerationResponseFormat.Hosted" /> is not supported and throws a
/// <see cref="NotSupportedException" />. The message content or the result
/// that carried an image is its <see cref="AIContent.RawRepresentation" />, the response of the
/// synchronous call or the last task query is the
/// <see cref="ImageGenerationResponse.RawRepresentation" />. The usage counts the generated
/// images in <c>AdditionalCounts["ImageCount"]</c>, plus the input images, the width, the height
/// and the token counts the model reports. A task that fails, is cancelled or produces no image
/// throws a <see cref="DashScopeException" /> with the code and the message of the service. The
/// generator holds no state, it can be shared and called concurrently.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// var generator = dashScopeClient.AsImageGenerator("qwen-image-3.0");
/// var response = await generator.GenerateImagesAsync(
///     "一只在月球上骑自行车的熊猫，水彩风格",
///     new ImageGenerationOptions { ImageSize = new Size(1024, 1024) });
/// foreach (var image in response.Contents.OfType&lt;UriContent&gt;())
/// {
///     Console.WriteLine(image.Uri);
/// }
/// </code>
/// </example>
[Experimental("MEAI001")]
public sealed partial class DashScopeImageGenerator : IImageGenerator
{
    /// <summary>
    /// The number of images asked for when the options name none, the way the OpenAI image
    /// generator of Microsoft.Extensions.AI does: the service would default to 4 for the wan
    /// text-to-image models, which costs four times the price of one image.
    /// </summary>
    private const int DefaultImageCount = 1;

    private readonly IDashScopeClient _dashScopeClient;
    private readonly string _modelId;
    private readonly DashScopeImageGeneratorOptions _options;
    private readonly ImageGeneratorMetadata _metadata;

    /// <summary>
    /// Initializes a new instance of the <see cref="DashScopeImageGenerator" /> with the default
    /// options.
    /// </summary>
    /// <param name="dashScopeClient">The DashScope client that sends the requests.</param>
    /// <param name="modelId">The model to use, <see cref="ImageGenerationOptions.ModelId" /> overrides
    /// it when set.</param>
    /// <exception cref="ArgumentNullException"><paramref name="dashScopeClient" /> or
    /// <paramref name="modelId" /> is <see langword="null" />.</exception>
    public DashScopeImageGenerator(IDashScopeClient dashScopeClient, string modelId)
        : this(dashScopeClient, modelId, null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DashScopeImageGenerator" />.
    /// </summary>
    /// <param name="dashScopeClient">The DashScope client that sends the requests.</param>
    /// <param name="modelId">The model to use, <see cref="ImageGenerationOptions.ModelId" /> overrides
    /// it when set.</param>
    /// <param name="options">The API to call, the polling of the tasks and the downloads, <c>null</c>
    /// for the defaults, see <see cref="DashScopeImageGeneratorOptions" />.</param>
    /// <exception cref="ArgumentNullException"><paramref name="dashScopeClient" /> or
    /// <paramref name="modelId" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="DashScopeImageGeneratorOptions.PollingInterval" />,
    /// or <see cref="DashScopeImageGeneratorOptions.TaskTimeout" /> of <paramref name="options" /> is not a
    /// positive span of time.</exception>
    /// <exception cref="ArgumentException"><see cref="DashScopeImageGeneratorOptions.TimeProvider" /> of
    /// <paramref name="options" /> is <see langword="null" />.</exception>
    public DashScopeImageGenerator(
        IDashScopeClient dashScopeClient,
        string modelId,
        DashScopeImageGeneratorOptions? options)
    {
        ArgumentNullException.ThrowIfNull(dashScopeClient);
        ArgumentNullException.ThrowIfNull(modelId);
        options ??= new DashScopeImageGeneratorOptions();
        if (options.PollingInterval <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(
                nameof(options),
                options.PollingInterval,
                "The polling interval is a positive span of time.");
        }

        if (options.TaskTimeout is { } timeout && timeout <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(
                nameof(options),
                timeout,
                "The task timeout is a positive span of time, or null to wait without a limit.");
        }

        if (options.TimeProvider is null)
        {
            throw new ArgumentException("The options name no clock.", nameof(options));
        }

        _dashScopeClient = dashScopeClient;
        _modelId = modelId;
        _options = options;
        _metadata = new ImageGeneratorMetadata("dashscope", dashScopeClient.BaseAddress, modelId);
    }

    /// <inheritdoc />
    public async Task<ImageGenerationResponse> GenerateAsync(
        ImageGenerationRequest request,
        ImageGenerationOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(request.Prompt);
        if (options?.ResponseFormat == ImageGenerationResponseFormat.Hosted)
        {
            throw new NotSupportedException(
                "The image generation APIs of DashScope answer urls to the generated images, they host none."
                + " Leave ResponseFormat out for UriContents, or set it to Data to download the images.");
        }

        var modelId = options?.ModelId ?? _modelId;
        var images = ToImageUrls(request.OriginalImages);
        var endpoint = _options.Endpoint ?? ResolveEndpoint(modelId, images is { Count: > 0 });
        var generated = endpoint switch
        {
            DashScopeImageGenerationEndpoint.MultimodalGeneration => await GenerateSynchronouslyAsync(
                modelId,
                request.Prompt,
                images,
                options,
                cancellationToken),
            DashScopeImageGenerationEndpoint.ImageGenerationTask => await GenerateWithImageGenerationTaskAsync(
                modelId,
                request.Prompt,
                images,
                options,
                cancellationToken),
            DashScopeImageGenerationEndpoint.ImageSynthesisTask => await GenerateWithImageSynthesisTaskAsync(
                modelId,
                request.Prompt,
                images,
                options,
                cancellationToken),
            DashScopeImageGenerationEndpoint.Image2ImageSynthesisTask =>
                await GenerateWithImage2ImageSynthesisTaskAsync(modelId, request.Prompt, images, options, cancellationToken),
            _ => throw new ArgumentOutOfRangeException(nameof(options), endpoint, "The image generation endpoint is unknown.")
        };
        return new ImageGenerationResponse(await ToContentsAsync(generated.Images, options?.ResponseFormat, cancellationToken))
        {
            Usage = generated.Usage,
            RawRepresentation = generated.RawResponse
        };
    }

    /// <inheritdoc />
    public object? GetService(Type serviceType, object? serviceKey = null)
    {
        return
            serviceKey is not null ? null :
            serviceType == typeof(ImageGeneratorMetadata) ? _metadata :
            serviceType == typeof(IDashScopeClient) ? _dashScopeClient :
            serviceType.IsInstanceOfType(this) ? this :
            null;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        // nothing to dispose, the client is not owned by this instance.
    }

    /// <summary>
    /// Calls the synchronous multimodal generation API, see
    /// <see cref="DashScopeImageGenerationEndpoint.MultimodalGeneration" />.
    /// </summary>
    /// <exception cref="DashScopeException">The call fails, or the service answers no image.</exception>
    private async Task<DashScopeGeneratedImages> GenerateSynchronouslyAsync(
        string modelId,
        string prompt,
        List<string>? images,
        ImageGenerationOptions? options,
        CancellationToken cancellationToken)
    {
        var response = await _dashScopeClient.GetMultimodalGenerationAsync(
            new ModelRequest<MultimodalInput, IMultimodalParameters>
            {
                Model = modelId,
                Input = new MultimodalInput
                {
                    Messages = new List<MultimodalMessage> { MultimodalMessage.User(ToMessageContents(images, prompt)) }
                },
                Parameters = ToMultimodalParameters(options)
            },
            cancellationToken);
        var generated = SelectImages(response.Output.Choices);
        if (generated.Count == 0)
        {
            throw NoImage(null, null, response.RequestId);
        }

        return new DashScopeGeneratedImages(generated, ToUsageDetails(response.Usage), response);
    }

    /// <summary>
    /// Creates an image generation task and waits for it, see
    /// <see cref="DashScopeImageGenerationEndpoint.ImageGenerationTask" />.
    /// </summary>
    /// <exception cref="DashScopeException">The task cannot be created, fails, is cancelled or
    /// produces no image.</exception>
    /// <exception cref="TimeoutException"><see cref="DashScopeImageGeneratorOptions.TaskTimeout" />
    /// passes before the task ends.</exception>
    private async Task<DashScopeGeneratedImages> GenerateWithImageGenerationTaskAsync(
        string modelId,
        string prompt,
        List<string>? images,
        ImageGenerationOptions? options,
        CancellationToken cancellationToken)
    {
        var created = await _dashScopeClient.CreateImageGenerationTaskAsync(
            new ModelRequest<ImageGenerationInput, IMultimodalParameters>
            {
                Model = modelId,
                Input = new ImageGenerationInput
                {
                    Messages = new List<MultimodalMessage> { MultimodalMessage.User(ToMessageContents(images, prompt)) }
                },
                Parameters = ToMultimodalParameters(options)
            },
            cancellationToken);
        var task = await WaitUntilFinishedAsync(
            created.Output.TaskId,
            _dashScopeClient.GetImageGenerationTaskAsync,
            cancellationToken);
        var generated = SelectImages(task.Output.Choices);
        generated.AddRange(SelectImages(task.Output.Results));
        if (generated.Count == 0)
        {
            throw NoImage(task.Output.Code, task.Output.Message, task.RequestId);
        }

        return new DashScopeGeneratedImages(generated, ToUsageDetails(task.Usage), task);
    }

    /// <summary>
    /// Creates a text-to-image task and waits for it, see
    /// <see cref="DashScopeImageGenerationEndpoint.ImageSynthesisTask" />.
    /// </summary>
    /// <exception cref="NotSupportedException">The request edits original images, which this API
    /// takes none of: they would be dropped silently.</exception>
    /// <exception cref="DashScopeException">The task cannot be created, fails, is cancelled or
    /// produces no image.</exception>
    /// <exception cref="TimeoutException"><see cref="DashScopeImageGeneratorOptions.TaskTimeout" />
    /// passes before the task ends.</exception>
    private async Task<DashScopeGeneratedImages> GenerateWithImageSynthesisTaskAsync(
        string modelId,
        string prompt,
        // ReSharper disable once ParameterOnlyUsedForPreconditionCheck.Local
        List<string>? images,
        ImageGenerationOptions? options,
        CancellationToken cancellationToken)
    {
        if (images is { Count: > 0 })
        {
            throw new NotSupportedException(
                $"The text-to-image API that serves {modelId} takes no original image: the images would be dropped."
                + " Edit with a model that edits, or fix the endpoint with DashScopeImageGeneratorOptions.Endpoint.");
        }

        var input = Copy(options?.AdditionalProperties?.GetValueOrDefault(InputPropertyKey) as ImageSynthesisInput)
                    ?? new ImageSynthesisInput();
        input.Prompt = prompt;
        var created = await _dashScopeClient.CreateImageSynthesisTaskAsync(
            new ModelRequest<ImageSynthesisInput, IImageSynthesisParameters>
            {
                Model = modelId,
                Input = input,
                Parameters = ToImageSynthesisParameters(options)
            },
            cancellationToken);
        var task = await WaitUntilFinishedAsync(
            created.Output.TaskId,
            _dashScopeClient.GetImageSynthesisTaskAsync,
            cancellationToken);
        return ToGeneratedImages(task, task.Output.Results);
    }

    /// <summary>
    /// Creates an image-to-image task and waits for it, see
    /// <see cref="DashScopeImageGenerationEndpoint.Image2ImageSynthesisTask" />. wanx2.1-imageedit
    /// edits one image by function: it gets it as the base image and <c>description_edit</c> as the
    /// function unless the raw input names one; the other models edit by instruction, with the
    /// images and the prompt.
    /// </summary>
    /// <exception cref="NotSupportedException">wanx2.1-imageedit is given no image or more than one.</exception>
    /// <exception cref="DashScopeException">The task cannot be created, fails, is cancelled or
    /// produces no image.</exception>
    /// <exception cref="TimeoutException"><see cref="DashScopeImageGeneratorOptions.TaskTimeout" />
    /// passes before the task ends.</exception>
    private async Task<DashScopeGeneratedImages> GenerateWithImage2ImageSynthesisTaskAsync(
        string modelId,
        string prompt,
        List<string>? images,
        ImageGenerationOptions? options,
        CancellationToken cancellationToken)
    {
        var input = Copy(options?.AdditionalProperties?.GetValueOrDefault(InputPropertyKey) as Image2ImageSynthesisInput)
                    ?? new Image2ImageSynthesisInput();
        input.Prompt = prompt;
        if (IsFunctionEdit(modelId))
        {
            if (images is not { Count: 1 })
            {
                throw new NotSupportedException(
                    $"The model {modelId} edits one image by function: pass exactly one original image (EditImageAsync).");
            }

            input.BaseImageUrl = images[0];
            input.Images = null;
            input.Function ??= DescriptionEditFunction;
        }
        else
        {
            input.Images = images;
        }

        var created = await _dashScopeClient.CreateImage2ImageSynthesisTaskAsync(
            new ModelRequest<Image2ImageSynthesisInput, IImage2ImageSynthesisParameters>
            {
                Model = modelId,
                Input = input,
                Parameters = ToImage2ImageSynthesisParameters(options)
            },
            cancellationToken);
        var task = await WaitUntilFinishedAsync(
            created.Output.TaskId,
            _dashScopeClient.GetImage2ImageSynthesisTaskAsync,
            cancellationToken);
        return ToGeneratedImages(task, task.Output.Results);
    }

    /// <summary>
    /// Queries a task until it ends, with the polling interval between two queries. The first
    /// query comes after the first interval: an image takes seconds to minutes, a query right
    /// after the creation would be wasted.
    /// </summary>
    /// <typeparam name="TOutput">The type of the task output.</typeparam>
    /// <typeparam name="TUsage">The type of the task usage.</typeparam>
    /// <param name="taskId">The id of the task, <see langword="null" /> when the service answered none.</param>
    /// <param name="query">The query of the task.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken" /> to monitor for cancellation requests.</param>
    /// <returns>The last query, the one that reported the task as succeeded.</returns>
    /// <exception cref="DashScopeException">A query fails or answers no task, the creation of the task
    /// answered no id, or the task fails, is cancelled or is unknown.</exception>
    /// <exception cref="TimeoutException"><see cref="DashScopeImageGeneratorOptions.TaskTimeout" />
    /// passes before the task ends; the task keeps running on the service.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancellationToken" /> is cancelled
    /// while the generator waits for the next query; the task keeps running on the service.</exception>
    private async Task<DashScopeTask<TOutput, TUsage>> WaitUntilFinishedAsync<TOutput, TUsage>(
        string? taskId,
        Func<string, CancellationToken, Task<DashScopeTask<TOutput, TUsage>>> query,
        CancellationToken cancellationToken)
        where TOutput : DashScopeTaskOutput
        where TUsage : class
    {
        if (string.IsNullOrEmpty(taskId))
        {
            throw new DashScopeException(null, 200, null, "The service answered no task id.");
        }

        // the timeout covers the polling only: the creation of the task is a request of its own
        DateTimeOffset? deadline = _options.TaskTimeout is { } timeout
            ? _options.TimeProvider.GetUtcNow() + timeout
            : null;
        while (true)
        {
            await Task.Delay(_options.PollingInterval, _options.TimeProvider, cancellationToken);
            var task = await query(taskId, cancellationToken);
            if (task.Output is null)
            {
                throw new DashScopeException(
                    null,
                    200,
                    new DashScopeError { RequestId = task.RequestId },
                    $"The query of the image generation task {taskId} answered no task.");
            }

            switch (task.Output.TaskStatus)
            {
                case DashScopeTaskStatus.Succeeded:
                    return task;
                case DashScopeTaskStatus.Failed:
                case DashScopeTaskStatus.Canceled:
                case DashScopeTaskStatus.Unknown:
                    throw TaskFailed(task.Output, task.RequestId);
            }

            if (deadline is { } && _options.TimeProvider.GetUtcNow() >= deadline)
            {
                throw new TimeoutException(
                    $"The image generation task {taskId} did not finish within {_options.TaskTimeout};"
                    + " it keeps running on the service.");
            }
        }
    }

    /// <summary>
    /// The images of a task that succeeded. A task of several images succeeds when at least one
    /// of them succeeded and the others carry the reason they failed; a task without any image is
    /// a failure with the reason of its first result.
    /// </summary>
    /// <exception cref="DashScopeException">The task produced no image.</exception>
    private static DashScopeGeneratedImages ToGeneratedImages<TOutput>(
        DashScopeTask<TOutput, ImageSynthesisUsage> task,
        List<ImageSynthesisResult>? results)
        where TOutput : DashScopeTaskOutput
    {
        var images = SelectImages(results);
        if (images.Count == 0)
        {
            var failed = results?.FirstOrDefault();
            throw NoImage(failed?.Code, failed?.Message, task.RequestId);
        }

        return new DashScopeGeneratedImages(images, ToUsageDetails(task.Usage), task);
    }

    /// <summary>
    /// The error of a task that did not succeed: the code and the message the service reports for
    /// a failed task, or the status for the others (a cancelled or unknown task reports none).
    /// </summary>
    private static DashScopeException TaskFailed(DashScopeTaskOutput output, string requestId)
    {
        var message = string.IsNullOrEmpty(output.Message)
            ? $"The image generation task {output.TaskId} ended with the status {output.TaskStatus}."
            : output.Message;
        return new DashScopeException(
            null,
            400,
            new DashScopeError
            {
                Code = output.Code ?? string.Empty,
                Message = output.Message ?? string.Empty,
                RequestId = requestId
            },
            message);
    }

    /// <summary>
    /// The error of a call the service answered without an image.
    /// </summary>
    private static DashScopeException NoImage(string? code, string? message, string requestId)
        => new(
            null,
            200,
            new DashScopeError
            {
                Code = code ?? string.Empty,
                Message = message ?? string.Empty,
                RequestId = requestId
            },
            string.IsNullOrEmpty(message) ? "The service answered no image." : message);

    /// <summary>
    /// Maps the options onto the parameters of the synchronous API and of the image generation
    /// task. The raw parameters are copied first: the options are filled into the copy, so an
    /// instance handed to several requests is never edited in place.
    /// </summary>
    private MultimodalParameters ToMultimodalParameters(ImageGenerationOptions? options)
    {
        var parameters = Copy(GetRaw<MultimodalParameters>(options)) ?? new MultimodalParameters();
        parameters.N ??= ToImageCount(options);
        parameters.Size ??= ToSize(options?.ImageSize);
        return parameters;
    }

    /// <summary>
    /// Maps the options onto the parameters of the text-to-image task, see
    /// <see cref="ToMultimodalParameters" />.
    /// </summary>
    private ImageSynthesisParameters ToImageSynthesisParameters(ImageGenerationOptions? options)
    {
        var parameters = Copy(GetRaw<ImageSynthesisParameters>(options)) ?? new ImageSynthesisParameters();
        parameters.N ??= ToImageCount(options);
        parameters.Size ??= ToSize(options?.ImageSize);
        return parameters;
    }

    /// <summary>
    /// Maps the options onto the parameters of the image-to-image task, see
    /// <see cref="ToMultimodalParameters" />.
    /// </summary>
    private Image2ImageSynthesisParameters ToImage2ImageSynthesisParameters(ImageGenerationOptions? options)
    {
        var parameters = Copy(GetRaw<Image2ImageSynthesisParameters>(options)) ?? new Image2ImageSynthesisParameters();
        parameters.N ??= ToImageCount(options);
        parameters.Size ??= ToSize(options?.ImageSize);
        return parameters;
    }

    /// <summary>
    /// The raw parameters of the options: the ones of <see cref="ImageGenerationOptions.RawRepresentationFactory" />,
    /// or the <c>raw</c> entry of <see cref="ImageGenerationOptions.AdditionalProperties" />. The
    /// parameters are typed by the API, so an object of another type is left out.
    /// </summary>
    private T? GetRaw<T>(ImageGenerationOptions? options)
        where T : class
        => options?.RawRepresentationFactory?.Invoke(this) as T
           ?? options?.AdditionalProperties?.GetValueOrDefault(RawPropertyKey) as T;

    /// <summary>
    /// Copies an object of the SDK through its json form.
    /// </summary>
    private static T? Copy<T>(T? value)
        where T : class
        => value is null
            ? null
            : JsonSerializer.Deserialize<T>(
                JsonSerializer.Serialize(value, DashScopeDefaults.SerializationOptions),
                DashScopeDefaults.SerializationOptions);

    /// <summary>
    /// The number of images of the options, the default when they name none.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="ImageGenerationOptions.Count" /> is
    /// below 1.</exception>
    private static int ToImageCount(ImageGenerationOptions? options)
    {
        var count = options?.Count ?? DefaultImageCount;
        if (count < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(ImageGenerationOptions.Count), count, "The image count is at least 1.");
        }

        return count;
    }

    /// <summary>
    /// Turns the generated images into the contents of the response: the urls as
    /// <see cref="UriContent" />s, or the downloaded images as <see cref="DataContent" />s when the
    /// response format is <see cref="ImageGenerationResponseFormat.Data" />.
    /// </summary>
    /// <exception cref="DashScopeException">An image cannot be downloaded.</exception>
    private async Task<List<AIContent>> ToContentsAsync(
        IReadOnlyList<(string Url, object Raw)> images,
        ImageGenerationResponseFormat? responseFormat,
        CancellationToken cancellationToken)
    {
        List<AIContent> contents = new(images.Count);
        if (responseFormat == ImageGenerationResponseFormat.Data)
        {
            foreach (var (url, raw) in images)
            {
                contents.Add(await DownloadAsync(url, raw, cancellationToken));
            }
        }
        else
        {
            foreach (var (url, raw) in images)
            {
                contents.Add(new UriContent(url, GetMediaType(url, null)) { RawRepresentation = raw });
            }
        }

        return contents;
    }

    /// <summary>
    /// Downloads a generated image. Its url is signed, so the download is left to the DashScope
    /// client, which reads such urls with the client that carries no api key.
    /// </summary>
    /// <exception cref="DashScopeException">The download fails.</exception>
    private async Task<DataContent> DownloadAsync(string url, object raw, CancellationToken cancellationToken)
    {
        await using var stream = await _dashScopeClient.DownloadFromUrlAsync(url, cancellationToken);
        using var buffer = new MemoryStream();
        await stream.CopyToAsync(buffer, cancellationToken);
        return new DataContent(buffer.ToArray(), GetMediaType(url, stream.MediaType)) { RawRepresentation = raw };
    }

    /// <summary>
    /// The media type of a generated image: the one the download named when it is an image (the
    /// service answers png images), else the one the extension of the url names, png for any other
    /// url since the service documents png for its image models.
    /// </summary>
    private static string GetMediaType(string url, string? reportedMediaType)
    {
        if (string.IsNullOrEmpty(reportedMediaType) == false
            && reportedMediaType.StartsWith(ImageMediaTypePrefix, StringComparison.OrdinalIgnoreCase))
        {
            return reportedMediaType;
        }

        var mediaType = Uri.TryCreate(url, UriKind.Absolute, out var uri)
            ? DashScopeMediaTypeMap.GetMediaType(uri.AbsolutePath)
            : null;
        return mediaType?.StartsWith(ImageMediaTypePrefix, StringComparison.OrdinalIgnoreCase) == true
            ? mediaType
            : DefaultImageMediaType;
    }

    /// <summary>
    /// Maps the usage of the synchronous API and of the image generation task. These models report
    /// image counts and sizes rather than tokens; the ones that report no tokens count as zero.
    /// </summary>
    private static UsageDetails? ToUsageDetails(MultimodalTokenUsage? usage)
    {
        if (usage is null)
        {
            return null;
        }

        var details = new UsageDetails
        {
            InputTokenCount = usage.InputTokens,
            OutputTokenCount = usage.OutputTokens,
            TotalTokenCount = usage.TotalTokens,
            AdditionalCounts = []
        };
        var counts = details.AdditionalCounts;
        // the qwen-image-3.0 series names the counts and the size of the output otherwise
        var (width, height) = ToDimensions(usage);
        AddCount(counts, nameof(MultimodalTokenUsage.ImageCount), usage.ImageCount ?? usage.OutputImageCount);
        AddCount(counts, nameof(MultimodalTokenUsage.InputImageCount), usage.InputImageCount);
        AddCount(counts, nameof(MultimodalTokenUsage.Width), width);
        AddCount(counts, nameof(MultimodalTokenUsage.Height), height);
        return details;
    }

    /// <summary>
    /// The size of the generated image: the width and the height the model reports, or the ones
    /// of its size string (<c>width*height</c>) when it reports no explicit ones (the wan2.6,
    /// kling and vidu models).
    /// </summary>
    private static (int? Width, int? Height) ToDimensions(MultimodalTokenUsage usage)
    {
        int? sizeWidth = null, sizeHeight = null;
        var dimensions = usage.Size?.Split('*');
        if (dimensions is { Length: 2 }
            && int.TryParse(dimensions[0], out var width)
            && int.TryParse(dimensions[1], out var height))
        {
            (sizeWidth, sizeHeight) = (width, height);
        }

        return (usage.Width ?? usage.OutputWidth ?? sizeWidth, usage.Height ?? usage.OutputHeight ?? sizeHeight);
    }

    /// <summary>
    /// Maps the usage of the text-to-image and image-to-image tasks: they report the image count only.
    /// </summary>
    private static UsageDetails? ToUsageDetails(ImageSynthesisUsage? usage)
        => usage is null
            ? null
            : new UsageDetails
            {
                AdditionalCounts = new AdditionalPropertiesDictionary<long>
                {
                    { nameof(ImageSynthesisUsage.ImageCount), usage.ImageCount }
                }
            };

    private static void AddCount(AdditionalPropertiesDictionary<long> counts, string key, int? value)
    {
        if (value is { } count)
        {
            counts.Add(key, count);
        }
    }
}
