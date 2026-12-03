using System.Collections.Concurrent;
using System.Diagnostics;
using System.Drawing;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Tests.Shared.Utils;
using Microsoft.Extensions.AI;
using NSubstitute;
using NSubstitute.Extensions;
using Image2ImageSynthesisRequest = Cnblogs.DashScope.Core.ModelRequest<
    Cnblogs.DashScope.Core.Image2ImageSynthesisInput,
    Cnblogs.DashScope.Core.IImage2ImageSynthesisParameters>;
using Image2ImageSynthesisTask = Cnblogs.DashScope.Core.DashScopeTask<
    Cnblogs.DashScope.Core.Image2ImageSynthesisOutput,
    Cnblogs.DashScope.Core.ImageSynthesisUsage>;
using ImageGenerationRequestModel = Cnblogs.DashScope.Core.ModelRequest<
    Cnblogs.DashScope.Core.ImageGenerationInput,
    Cnblogs.DashScope.Core.IMultimodalParameters>;
using ImageGenerationTask = Cnblogs.DashScope.Core.DashScopeTask<
    Cnblogs.DashScope.Core.ImageGenerationOutput,
    Cnblogs.DashScope.Core.MultimodalTokenUsage>;
using ImageSynthesisRequest = Cnblogs.DashScope.Core.ModelRequest<
    Cnblogs.DashScope.Core.ImageSynthesisInput,
    Cnblogs.DashScope.Core.IImageSynthesisParameters>;
using ImageSynthesisTask = Cnblogs.DashScope.Core.DashScopeTask<
    Cnblogs.DashScope.Core.ImageSynthesisOutput,
    Cnblogs.DashScope.Core.ImageSynthesisUsage>;
using MultimodalRequest = Cnblogs.DashScope.Core.ModelRequest<
    Cnblogs.DashScope.Core.MultimodalInput,
    Cnblogs.DashScope.Core.IMultimodalParameters>;

namespace Cnblogs.DashScope.AI.UnitTests;

public class ImageGeneratorTests
{
    /// <summary>
    /// The name of the activity source the telemetry tests listen to. Each test class uses its own,
    /// so the classes running in parallel do not see each other's activities.
    /// </summary>
    private const string TelemetrySourceName = "Cnblogs.DashScope.AI.UnitTests.ImageGeneratorTests";

    private const string ModelId = "qwen-image-3.0";
    private const string ImageGenerationModelId = "kling/kling-v3-image-generation";
    private const string ImageSynthesisModelId = "wanx2.1-t2i-turbo";
    private const string Image2ImageModelId = "wan2.5-i2i-preview";
    private const string FunctionEditModelId = "wanx2.1-imageedit";
    private const string Prompt = "一只在月球上骑自行车的熊猫，水彩风格";
    private const string RequestId = "422e725f-a2dc-93d3-bd19-8e6f536cab2a";
    private const string TaskId = "0385dc79-5ff8-4d82-bcb6-xxxxxx";
    private const string ImageUrl = "https://dashscope-result-bj.oss-cn-beijing.aliyuncs.com/xxx.png?Expires=xxx";
    private const string SecondImageUrl = "https://dashscope-result-bj.oss-cn-beijing.aliyuncs.com/yyy.png?Expires=xxx";
    private const string ReferenceUrl = "https://example.com/reference.png";
    private static readonly TimeSpan PollingInterval = TimeSpan.FromSeconds(5);
    private static readonly byte[] ImageBytes = [0x89, 0x50, 0x4E, 0x47, 1, 2, 3];

    [Fact]
    public void Constructor_NullArguments_ThrowArgumentNullException()
    {
        // Arrange
        var dashScopeClient = Substitute.For<IDashScopeClient>();

        // Act
        var noClient = () => new DashScopeImageGenerator(null!, ModelId);
        var noModel = () => new DashScopeImageGenerator(dashScopeClient, null!);

        // Assert
        Assert.Throws<ArgumentNullException>(noClient);
        Assert.Throws<ArgumentNullException>(noModel);
    }

    [Fact]
    public void Constructor_InvalidOptions_Throw()
    {
        // Arrange
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var noInterval = () => dashScopeClient.AsImageGenerator(ModelId, new DashScopeImageGeneratorOptions { PollingInterval = TimeSpan.Zero });
        var negativeInterval = () => dashScopeClient.AsImageGenerator(ModelId, new DashScopeImageGeneratorOptions { PollingInterval = TimeSpan.FromSeconds(-1) });
        var noTimeout = () => dashScopeClient.AsImageGenerator(ModelId, new DashScopeImageGeneratorOptions { TaskTimeout = TimeSpan.Zero });
        var negativeTimeout = () => dashScopeClient.AsImageGenerator(ModelId, new DashScopeImageGeneratorOptions { TaskTimeout = TimeSpan.FromSeconds(-1) });
        var noClock = () => dashScopeClient.AsImageGenerator(ModelId, new DashScopeImageGeneratorOptions { TimeProvider = null! });

        // Act / Assert
        Assert.Throws<ArgumentOutOfRangeException>(noInterval);
        Assert.Throws<ArgumentOutOfRangeException>(negativeInterval);
        Assert.Throws<ArgumentOutOfRangeException>(noTimeout);
        Assert.Throws<ArgumentOutOfRangeException>(negativeTimeout);
        Assert.Throws<ArgumentException>(noClock);
    }

    [Fact]
    public async Task GenerateAsync_NullRequestOrPrompt_ThrowsArgumentNullExceptionAsync()
    {
        // Arrange
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var generator = dashScopeClient.AsImageGenerator(ModelId);

        // Act
        var noRequest = () => generator.GenerateAsync(null!);
        var noPrompt = () => generator.GenerateAsync(new ImageGenerationRequest(null!));

        // Assert
        await Assert.ThrowsAsync<ArgumentNullException>(noRequest);
        await Assert.ThrowsAsync<ArgumentNullException>(noPrompt);
        _ = dashScopeClient.DidNotReceiveWithAnyArgs().GetMultimodalGenerationAsync(null!, CancellationToken.None);
    }

    [Fact]
    public async Task GenerateAsync_SynchronousModel_SendsMultimodalGenerationAndReturnsImageUrisAsync()
    {
        // Arrange
        var first = MultimodalMessageContent.ImageContent(ImageUrl) with { Type = "image" };
        var second = MultimodalMessageContent.ImageContent(SecondImageUrl) with { Type = "image" };
        var response = CreateMultimodalResponse(
            new MultimodalTokenUsage { InputImageCount = 0, OutputImageCount = 2, OutputWidth = 1664, OutputHeight = 928 },
            first,
            second);
        var (dashScopeClient, requests) = CreateSynchronousClient(response);

        // Act
        var result = await dashScopeClient.AsImageGenerator(ModelId).GenerateImagesAsync(
            Prompt,
            new ImageGenerationOptions { Count = 2, ImageSize = new Size(1664, 928) });

        // Assert
        Assert.Equivalent(
            new MultimodalRequest
            {
                Model = ModelId,
                Input = new MultimodalInput { Messages = new List<MultimodalMessage> { MultimodalMessage.User(TextPrompt()) } },
                Parameters = new MultimodalParameters { N = 2, Size = "1664*928" }
            },
            Assert.Single(requests));
        _ = dashScopeClient.DidNotReceiveWithAnyArgs().CreateImageGenerationTaskAsync(null!, CancellationToken.None);
        _ = dashScopeClient.DidNotReceiveWithAnyArgs().CreateImageSynthesisTaskAsync(null!, CancellationToken.None);
        _ = dashScopeClient.DidNotReceiveWithAnyArgs().CreateImage2ImageSynthesisTaskAsync(null!, CancellationToken.None);

        // one UriContent per image, the content of the message being its raw representation
        var contents = result.Contents;
        Assert.Equal(2, contents.Count);
        var uri = Assert.IsType<UriContent>(contents[0]);
        Assert.Equal(ImageUrl, uri.Uri.AbsoluteUri);
        Assert.Equal("image/png", uri.MediaType);
        Assert.Same(first, uri.RawRepresentation);
        Assert.Equal(SecondImageUrl, Assert.IsType<UriContent>(contents[1]).Uri.AbsoluteUri);
        Assert.Same(response, result.RawRepresentation);

        // the qwen-image-3.0 series names the count and the size of the output its own way
        var usage = result.Usage!;
        Assert.Equal(0, usage.InputTokenCount);
        Assert.Equal(2, usage.AdditionalCounts!["ImageCount"]);
        Assert.Equal(0, usage.AdditionalCounts!["InputImageCount"]);
        Assert.Equal(1664, usage.AdditionalCounts!["Width"]);
        Assert.Equal(928, usage.AdditionalCounts!["Height"]);
    }

    [Fact]
    public async Task GenerateAsync_WithoutOptions_AsksForOneImageAndNoSizeAsync()
    {
        // Arrange
        var (dashScopeClient, requests) = CreateSynchronousClient(CreateMultimodalResponse(null, MultimodalMessageContent.ImageContent(ImageUrl)));

        // Act
        var result = await dashScopeClient.AsImageGenerator(ModelId).GenerateImagesAsync(Prompt);

        // Assert
        Assert.Equivalent(
            new MultimodalRequest
            {
                Model = ModelId,
                Input = new MultimodalInput { Messages = new List<MultimodalMessage> { MultimodalMessage.User(TextPrompt()) } },
                Parameters = new MultimodalParameters { N = 1 }
            },
            Assert.Single(requests));
        Assert.Single(result.Contents);
        Assert.Null(result.Usage);
    }

    [Fact]
    public async Task GenerateAsync_UnknownModel_GoesToTheSynchronousApiAsync()
    {
        // Arrange
        var (dashScopeClient, requests) = CreateSynchronousClient(CreateMultimodalResponse(null, MultimodalMessageContent.ImageContent(ImageUrl)));

        // Act
        _ = await dashScopeClient.AsImageGenerator("qwen-image-9.0-future").GenerateImagesAsync(Prompt);

        // Assert
        Assert.Equal("qwen-image-9.0-future", Assert.Single(requests).Model);
        _ = dashScopeClient.DidNotReceiveWithAnyArgs().CreateImageGenerationTaskAsync(null!, CancellationToken.None);
        _ = dashScopeClient.DidNotReceiveWithAnyArgs().CreateImageSynthesisTaskAsync(null!, CancellationToken.None);
    }

    [Fact]
    public async Task GenerateAsync_ModelIdInOptions_OverridesModelAndFollowsItToItsApiAsync()
    {
        // Arrange
        var clock = new FakeTimeProvider();
        var (dashScopeClient, created, queries) = CreateImageSynthesisTaskClient(CreateImageSynthesisTask(DashScopeTaskStatus.Succeeded, new ImageSynthesisResult(ImageUrl)));

        // Act
        var generation = dashScopeClient.AsImageGenerator(ModelId, PollingOptions(clock)).GenerateImagesAsync(
            Prompt,
            new ImageGenerationOptions { ModelId = ImageSynthesisModelId });
        clock.Advance(PollingInterval);
        var result = await generation;

        // Assert
        Assert.Equal(ImageSynthesisModelId, Assert.Single(created).Model);
        Assert.Single(queries);
        _ = dashScopeClient.DidNotReceiveWithAnyArgs().GetMultimodalGenerationAsync(null!, CancellationToken.None);
        Assert.Equal(ImageUrl, Assert.IsType<UriContent>(Assert.Single(result.Contents)).Uri.AbsoluteUri);
    }

    [Fact]
    public async Task GenerateAsync_OriginalImages_SendsTheImagesBeforeThePromptAsync()
    {
        // Arrange
        const string jpegDataUri = "data:image/jpeg;base64,/9j/4AAQ";
        const string webpUrl = "https://example.com/reference.webp";
        var (dashScopeClient, requests) = CreateSynchronousClient(CreateMultimodalResponse(
            new MultimodalTokenUsage { ImageCount = 1, InputImageCount = 3, Width = 1328, Height = 1328 },
            MultimodalMessageContent.ImageContent(ImageUrl)));

        // Act
        var result = await dashScopeClient.AsImageGenerator(ModelId).EditImagesAsync(
            [new DataContent(ImageBytes, "image/png"), new DataContent(jpegDataUri), new UriContent(webpUrl, "image/webp")],
            Prompt);

        // Assert
        Assert.Equivalent(
            new MultimodalRequest
            {
                Model = ModelId,
                Input = new MultimodalInput
                {
                    Messages = new List<MultimodalMessage>
                    {
                        MultimodalMessage.User(new List<MultimodalMessageContent>
                        {
                            // the bytes of a DataContent go out as a base64 data uri, a data uri and a url as they are
                            MultimodalMessageContent.ImageContent(ImageBytes, "image/png"),
                            MultimodalMessageContent.ImageContent(jpegDataUri),
                            MultimodalMessageContent.ImageContent(webpUrl),
                            MultimodalMessageContent.TextContent(Prompt)
                        })
                    }
                },
                Parameters = new MultimodalParameters { N = 1 }
            },
            Assert.Single(requests));
        var usage = result.Usage!;
        Assert.Equal(1, usage.AdditionalCounts!["ImageCount"]);
        Assert.Equal(3, usage.AdditionalCounts!["InputImageCount"]);
        Assert.Equal(1328, usage.AdditionalCounts!["Width"]);
        Assert.Equal(1328, usage.AdditionalCounts!["Height"]);
    }

    [Theory]
    [InlineData("text")]
    [InlineData("bytes of another media type")]
    [InlineData("no bytes")]
    [InlineData("a document url")]
    public async Task GenerateAsync_OriginalImageThatIsNoImage_ThrowsNotSupportedExceptionAsync(string notImageKind)
    {
        // Arrange
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var generator = dashScopeClient.AsImageGenerator(ModelId);
        AIContent notImage = notImageKind switch
        {
            "text" => new TextContent("a cat"),
            "bytes of another media type" => new DataContent(ImageBytes, "application/octet-stream"),
            // the Uri of a DataContent is built lazily, an empty one would become an empty data uri
            "no bytes" => new DataContent(ReadOnlyMemory<byte>.Empty, "image/png"),
            _ => new UriContent("https://example.com/doc.pdf", "application/pdf")
        };

        // Act
        var edit = () => generator.EditImagesAsync([notImage], Prompt);

        // Assert
        await Assert.ThrowsAsync<NotSupportedException>(edit);
        _ = dashScopeClient.DidNotReceiveWithAnyArgs().GetMultimodalGenerationAsync(null!, CancellationToken.None);
    }

    [Fact]
    public async Task GenerateAsync_HostedResponseFormat_ThrowsNotSupportedExceptionAsync()
    {
        // Arrange
        var dashScopeClient = Substitute.For<IDashScopeClient>();

        // Act
        var generate = () => dashScopeClient.AsImageGenerator(ModelId).GenerateImagesAsync(
            Prompt,
            new ImageGenerationOptions { ResponseFormat = ImageGenerationResponseFormat.Hosted });

        // Assert
        await Assert.ThrowsAsync<NotSupportedException>(generate);
        _ = dashScopeClient.DidNotReceiveWithAnyArgs().GetMultimodalGenerationAsync(null!, CancellationToken.None);
    }

    [Theory]
    [InlineData(0, 1024, 1024)]
    [InlineData(-1, 1024, 1024)]
    [InlineData(1, 0, 1024)]
    [InlineData(1, 1024, 0)]
    public async Task GenerateAsync_InvalidCountOrSize_ThrowsArgumentOutOfRangeExceptionAsync(int count, int width, int height)
    {
        // Arrange
        var dashScopeClient = Substitute.For<IDashScopeClient>();

        // Act
        var generate = () => dashScopeClient.AsImageGenerator(ModelId).GenerateImagesAsync(
            Prompt,
            new ImageGenerationOptions { Count = count, ImageSize = new Size(width, height) });

        // Assert
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(generate);
        _ = dashScopeClient.DidNotReceiveWithAnyArgs().GetMultimodalGenerationAsync(null!, CancellationToken.None);
    }

    [Fact]
    public async Task GenerateAsync_RawRepresentationFactory_KeepsRawMembersAndFillsTheRestAsync()
    {
        // Arrange
        var (dashScopeClient, requests) = CreateSynchronousClient(CreateMultimodalResponse(null, MultimodalMessageContent.ImageContent(ImageUrl)));
        // the raw parameters carry members the options don't expose
        var raw = new MultimodalParameters { PromptExtend = false, Watermark = true };

        // Act
        _ = await dashScopeClient.AsImageGenerator(ModelId).GenerateImagesAsync(
            Prompt,
            new ImageGenerationOptions
            {
                Count = 2,
                ImageSize = new Size(1024, 1024),
                RawRepresentationFactory = _ => raw
            });

        // Assert
        var request = Assert.Single(requests);
        Assert.Equivalent(new MultimodalParameters { PromptExtend = false, Watermark = true, N = 2, Size = "1024*1024" }, request.Parameters);

        // the raw instance is not edited in place
        Assert.Null(raw.N);
        Assert.Null(raw.Size);
    }

    [Fact]
    public async Task GenerateAsync_RawRepresentationFactoryWithCountAndSize_WinsOverTheOptionsAsync()
    {
        // Arrange
        var (dashScopeClient, requests) = CreateSynchronousClient(CreateMultimodalResponse(null, MultimodalMessageContent.ImageContent(ImageUrl)));

        // Act
        _ = await dashScopeClient.AsImageGenerator(ModelId).GenerateImagesAsync(
            Prompt,
            new ImageGenerationOptions
            {
                Count = 2,
                ImageSize = new Size(1024, 1024),
                // a size tier of the wan2.6 image models is no size of the options
                RawRepresentationFactory = _ => new MultimodalParameters { N = 3, Size = "1K" }
            });

        // Assert
        Assert.Equivalent(new MultimodalParameters { N = 3, Size = "1K" }, Assert.Single(requests).Parameters);
    }

    [Fact]
    public async Task GenerateAsync_RawAdditionalProperty_IsSentWithoutEditingTheInstanceAsync()
    {
        // Arrange
        var (dashScopeClient, requests) = CreateSynchronousClient(CreateMultimodalResponse(null, MultimodalMessageContent.ImageContent(ImageUrl)));
        var raw = new MultimodalParameters { Seed = 42 };

        // Act
        _ = await dashScopeClient.AsImageGenerator(ModelId).GenerateImagesAsync(
            Prompt,
            new ImageGenerationOptions { AdditionalProperties = new AdditionalPropertiesDictionary { { "raw", raw } } });

        // Assert
        Assert.Equivalent(new MultimodalParameters { N = 1, Seed = 42 }, Assert.Single(requests).Parameters);
        Assert.Null(raw.N);
    }

    [Fact]
    public async Task GenerateAsync_RawParametersOfAnotherApi_AreLeftOutAsync()
    {
        // Arrange
        var (dashScopeClient, requests) = CreateSynchronousClient(CreateMultimodalResponse(null, MultimodalMessageContent.ImageContent(ImageUrl)));

        // Act
        _ = await dashScopeClient.AsImageGenerator(ModelId).GenerateImagesAsync(
            Prompt,
            new ImageGenerationOptions { RawRepresentationFactory = _ => new ImageSynthesisParameters { Size = "1024*1024" } });

        // Assert
        Assert.Equivalent(new MultimodalParameters { N = 1 }, Assert.Single(requests).Parameters);
    }

    [Fact]
    public async Task GenerateAsync_SynchronousModel_AnswerWithoutImage_ThrowsDashScopeExceptionAsync()
    {
        // Arrange
        var (dashScopeClient, _) = CreateSynchronousClient(CreateMultimodalResponse(null, MultimodalMessageContent.TextContent("no image")));

        // Act
        var generate = () => dashScopeClient.AsImageGenerator(ModelId).GenerateImagesAsync(Prompt);

        // Assert
        var exception = await Assert.ThrowsAsync<DashScopeException>(generate);
        Assert.Equal(RequestId, exception.Error?.RequestId);
        Assert.Equal(200, exception.Status);
        Assert.Equal("The service answered no image.", exception.Message);
    }

    [Fact]
    public async Task GenerateAsync_ImageGenerationTask_CreatesTheTaskAndPollsUntilItSucceedsAsync()
    {
        // Arrange
        var running = CreateImageGenerationTask(DashScopeTaskStatus.Running);
        var succeeded = CreateImageGenerationTask(
            DashScopeTaskStatus.Succeeded,
            MultimodalMessageContent.ImageContent(ImageUrl) with { Type = "image" });
        succeeded = succeeded with { Usage = new MultimodalTokenUsage { ImageCount = 1, Size = "1024*1024" } };
        var clock = new FakeTimeProvider();
        var start = clock.Now;
        var (dashScopeClient, created, queries) = CreateImageGenerationTaskClient(running, running, succeeded);

        // Act
        var generation = dashScopeClient.AsImageGenerator(ImageGenerationModelId, PollingOptions(clock)).GenerateImagesAsync(
            Prompt,
            new ImageGenerationOptions { ImageSize = new Size(1024, 1024) });

        // the task is queried after the polling interval only
        Assert.Single(created);
        Assert.Empty(queries);
        Assert.Equal(1, clock.TimerCount);
        await PassPollingIntervalAsync(clock, queries, expectedQueries: 1);
        await PassPollingIntervalAsync(clock, queries, expectedQueries: 2);
        clock.Advance(PollingInterval);
        var result = await generation;

        // Assert
        Assert.Equivalent(
            new ImageGenerationRequestModel
            {
                Model = ImageGenerationModelId,
                Input = new ImageGenerationInput { Messages = new List<MultimodalMessage> { MultimodalMessage.User(TextPrompt()) } },
                Parameters = new MultimodalParameters { N = 1, Size = "1024*1024" }
            },
            created[0]);
        Assert.Equal(3, queries.Count);
        Assert.All(queries.ToArray(), taskId => Assert.Equal(TaskId, taskId));
        Assert.Equal(start + 3 * PollingInterval, clock.Now);
        _ = dashScopeClient.DidNotReceiveWithAnyArgs().GetMultimodalGenerationAsync(null!, CancellationToken.None);

        var uri = Assert.IsType<UriContent>(Assert.Single(result.Contents));
        Assert.Equal(ImageUrl, uri.Uri.AbsoluteUri);
        Assert.Same(succeeded, result.RawRepresentation);

        // kling reports the size of the image instead of a width and a height of its own
        var usage = result.Usage!;
        Assert.Equal(1, usage.AdditionalCounts!["ImageCount"]);
        Assert.Equal(1024, usage.AdditionalCounts!["Width"]);
        Assert.Equal(1024, usage.AdditionalCounts!["Height"]);
    }

    [Fact]
    public async Task GenerateAsync_ImageGenerationTask_Edit_SendsTheImageWithThePromptAsync()
    {
        // Arrange
        var clock = new FakeTimeProvider();
        var (dashScopeClient, created, _) = CreateImageGenerationTaskClient(CreateImageGenerationTask(DashScopeTaskStatus.Succeeded, MultimodalMessageContent.ImageContent(ImageUrl)));

        // Act
        var generation = dashScopeClient.AsImageGenerator(ImageGenerationModelId, PollingOptions(clock)).EditImagesAsync(
            [new UriContent(ReferenceUrl, "image/png")],
            Prompt);
        clock.Advance(PollingInterval);
        var result = await generation;

        // Assert
        Assert.Equivalent(
            new ImageGenerationRequestModel
            {
                Model = ImageGenerationModelId,
                Input = new ImageGenerationInput
                {
                    Messages = new List<MultimodalMessage>
                    {
                        MultimodalMessage.User(new List<MultimodalMessageContent>
                        {
                            MultimodalMessageContent.ImageContent(ReferenceUrl),
                            MultimodalMessageContent.TextContent(Prompt)
                        })
                    }
                },
                Parameters = new MultimodalParameters { N = 1 }
            },
            Assert.Single(created));
        Assert.Single(result.Contents);
    }

    [Theory]
    [InlineData(DashScopeTaskStatus.Failed, "InternalError", "An internal error has occurred.")]
    [InlineData(DashScopeTaskStatus.Canceled, null, null)]
    [InlineData(DashScopeTaskStatus.Unknown, null, null)]
    public async Task GenerateAsync_ImageGenerationTask_EndsWithoutSuccess_ThrowsDashScopeExceptionAsync(
        DashScopeTaskStatus status,
        string? code,
        string? message)
    {
        // Arrange
        var ended = new ImageGenerationTask(
            RequestId,
            new ImageGenerationOutput { TaskId = TaskId, TaskStatus = status, Code = code, Message = message });
        var clock = new FakeTimeProvider();
        var (dashScopeClient, _, queries) = CreateImageGenerationTaskClient(ended);
        var generation = dashScopeClient.AsImageGenerator(ImageGenerationModelId, PollingOptions(clock)).GenerateImagesAsync(Prompt);
        clock.Advance(PollingInterval);

        // Act
        var exception = await Assert.ThrowsAsync<DashScopeException>(() => generation);

        // Assert
        Assert.Equal(code ?? string.Empty, exception.Error?.Code);
        Assert.Equal(message ?? string.Empty, exception.Error?.Message);
        Assert.Equal(RequestId, exception.Error?.RequestId);
        Assert.Equal(400, exception.Status);
        Assert.Equal(message ?? $"The image generation task {TaskId} ended with the status {status}.", exception.Message);
        Assert.Single(queries);
    }

    [Fact]
    public async Task GenerateAsync_ImageGenerationTask_NotFinishedWithinTheTimeout_ThrowsTimeoutExceptionAsync()
    {
        // Arrange
        var clock = new FakeTimeProvider();
        var running = CreateImageGenerationTask(DashScopeTaskStatus.Running);
        var (dashScopeClient, _, queries) = CreateImageGenerationTaskClient(running);
        var options = PollingOptions(clock) with { TaskTimeout = PollingInterval * 2 + PollingInterval / 2 };
        var generation = dashScopeClient.AsImageGenerator(ImageGenerationModelId, options).GenerateImagesAsync(Prompt);

        // Act
        await PassPollingIntervalAsync(clock, queries, expectedQueries: 1);
        await PassPollingIntervalAsync(clock, queries, expectedQueries: 2);
        clock.Advance(PollingInterval);
        var exception = await Assert.ThrowsAsync<TimeoutException>(() => generation);

        // Assert
        // the timeout passes after the third query, which still finds the task running
        Assert.Equal(3, queries.Count);
        Assert.Contains(TaskId, exception.Message);
    }

    [Fact]
    public async Task GenerateAsync_ImageGenerationTask_CancelledWhileWaiting_ThrowsOperationCanceledExceptionAsync()
    {
        // Arrange
        var clock = new FakeTimeProvider();
        var running = CreateImageGenerationTask(DashScopeTaskStatus.Running);
        var (dashScopeClient, _, queries) = CreateImageGenerationTaskClient(running);
        using var cancellation = new CancellationTokenSource();
        var generation = dashScopeClient.AsImageGenerator(ImageGenerationModelId, PollingOptions(clock))
            .GenerateImagesAsync(Prompt, cancellationToken: cancellation.Token);
        await PassPollingIntervalAsync(clock, queries, expectedQueries: 1);

        // Act
        await cancellation.CancelAsync();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => generation);

        // Assert
        // the task is not queried any more
        clock.Advance(PollingInterval);
        Assert.Single(queries);
    }

    [Fact]
    public async Task GenerateAsync_ImageSynthesisTask_SendsThePromptAndPollsUntilItSucceedsAsync()
    {
        // Arrange
        var results = new List<ImageSynthesisResult>
        {
            new(ImageUrl, OrigPrompt: Prompt, ActualPrompt: "一只在月球上骑自行车的可爱的熊猫，水彩风格"),
            new(SecondImageUrl),
            new(Url: null, Code: "DataInspectionFailed", Message: "Output image data maybe inappropriate.")
        };
        var succeeded = CreateImageSynthesisTask(DashScopeTaskStatus.Succeeded, results.ToArray());
        var clock = new FakeTimeProvider();
        var (dashScopeClient, created, queries) = CreateImageSynthesisTaskClient(
            CreateImageSynthesisTask(DashScopeTaskStatus.Running),
            succeeded);
        var negativePrompt = new ImageSynthesisInput { NegativePrompt = "低分辨率" };

        // Act
        var generation = dashScopeClient.AsImageGenerator(ImageSynthesisModelId, PollingOptions(clock)).GenerateImagesAsync(
            Prompt,
            new ImageGenerationOptions
            {
                Count = 3,
                ImageSize = new Size(1024, 1024),
                AdditionalProperties = new AdditionalPropertiesDictionary { { "input", negativePrompt } }
            });
        await PassPollingIntervalAsync(clock, queries, expectedQueries: 1);
        clock.Advance(PollingInterval);
        var result = await generation;

        // Assert
        Assert.Equivalent(
            new ImageSynthesisRequest
            {
                Model = ImageSynthesisModelId,
                // the old text-to-image API reads the negative prompt from its input
                Input = new ImageSynthesisInput { Prompt = Prompt, NegativePrompt = "低分辨率" },
                Parameters = new ImageSynthesisParameters { N = 3, Size = "1024*1024" }
            },
            Assert.Single(created));
        Assert.Equal(2, queries.Count);
        _ = dashScopeClient.DidNotReceiveWithAnyArgs().GetMultimodalGenerationAsync(null!, CancellationToken.None);

        // the failed result carries no url and is left out, the results are the raw representations
        var contents = result.Contents;
        Assert.Equal(2, contents.Count);
        Assert.Same(results[0], Assert.IsType<UriContent>(contents[0]).RawRepresentation);
        Assert.Equal(SecondImageUrl, Assert.IsType<UriContent>(contents[1]).Uri.AbsoluteUri);
        Assert.Same(succeeded, result.RawRepresentation);
        var usage = result.Usage!;
        Assert.Equal(3, usage.AdditionalCounts!["ImageCount"]);
        Assert.Null(usage.InputTokenCount);

        // the input instance is not edited in place
        Assert.Equal(string.Empty, negativePrompt.Prompt);
    }

    [Fact]
    public async Task GenerateAsync_ImageSynthesisTask_EveryImageFailed_ThrowsDashScopeExceptionAsync()
    {
        // Arrange
        var succeeded = CreateImageSynthesisTask(
            DashScopeTaskStatus.Succeeded,
            new ImageSynthesisResult(Url: null, Code: "DataInspectionFailed", Message: "Output image data maybe inappropriate."));
        var clock = new FakeTimeProvider();
        var (dashScopeClient, _, _) = CreateImageSynthesisTaskClient(succeeded);
        var generation = dashScopeClient.AsImageGenerator(ImageSynthesisModelId, PollingOptions(clock)).GenerateImagesAsync(Prompt);
        clock.Advance(PollingInterval);

        // Act
        var exception = await Assert.ThrowsAsync<DashScopeException>(() => generation);

        // Assert
        Assert.Equal("DataInspectionFailed", exception.Error?.Code);
        Assert.Equal("Output image data maybe inappropriate.", exception.Error?.Message);
        Assert.Equal(RequestId, exception.Error?.RequestId);
        Assert.Equal(200, exception.Status);
        Assert.Equal("Output image data maybe inappropriate.", exception.Message);
    }

    [Fact]
    public async Task GenerateAsync_ImageSynthesisTask_RawRepresentationFactory_IsTypedForTheTaskAsync()
    {
        // Arrange
        var clock = new FakeTimeProvider();
        var (dashScopeClient, created, _) = CreateImageSynthesisTaskClient(CreateImageSynthesisTask(DashScopeTaskStatus.Succeeded, new ImageSynthesisResult(ImageUrl)));

        // Act
        var generation = dashScopeClient.AsImageGenerator(ImageSynthesisModelId, PollingOptions(clock)).GenerateImagesAsync(
            Prompt,
            new ImageGenerationOptions
            {
                Count = 2,
                RawRepresentationFactory = _ => new ImageSynthesisParameters { PromptExtend = false }
            });
        clock.Advance(PollingInterval);
        await generation;

        // Assert
        var request = Assert.Single(created);
        Assert.Equivalent(new ImageSynthesisParameters { N = 2, PromptExtend = false }, request.Parameters);
    }

    [Fact]
    public async Task GenerateAsync_Image2ImageSynthesisTask_SendsTheImagesWithThePromptAsync()
    {
        // Arrange
        var clock = new FakeTimeProvider();
        var (dashScopeClient, created, queries) = CreateImage2ImageSynthesisTaskClient(
            CreateImage2ImageTask(DashScopeTaskStatus.Pending),
            CreateImage2ImageTask(DashScopeTaskStatus.Succeeded, new ImageSynthesisResult(ImageUrl)));

        // Act
        var generation = dashScopeClient.AsImageGenerator(Image2ImageModelId, PollingOptions(clock)).EditImagesAsync(
            [new UriContent(ReferenceUrl, "image/png"), new DataContent(ImageBytes, "image/jpeg")],
            Prompt);
        await PassPollingIntervalAsync(clock, queries, expectedQueries: 1);
        clock.Advance(PollingInterval);
        var result = await generation;

        // Assert
        Assert.Equivalent(
            new Image2ImageSynthesisRequest
            {
                Model = Image2ImageModelId,
                Input = new Image2ImageSynthesisInput
                {
                    Prompt = Prompt,
                    Images = new List<string> { ReferenceUrl, "data:image/jpeg;base64," + Convert.ToBase64String(ImageBytes) }
                },
                Parameters = new Image2ImageSynthesisParameters { N = 1 }
            },
            Assert.Single(created));
        Assert.Equal(2, queries.Count);
        _ = dashScopeClient.DidNotReceiveWithAnyArgs().CreateImageSynthesisTaskAsync(null!, CancellationToken.None);
        _ = dashScopeClient.DidNotReceiveWithAnyArgs().GetMultimodalGenerationAsync(null!, CancellationToken.None);
        Assert.Equal(ImageUrl, Assert.IsType<UriContent>(Assert.Single(result.Contents)).Uri.AbsoluteUri);
    }

    [Fact]
    public async Task GenerateAsync_EditOnAnOldTextToImageModel_GoesToTheImage2ImageTaskAsync()
    {
        // Arrange
        var clock = new FakeTimeProvider();
        var (dashScopeClient, created, _) = CreateImage2ImageSynthesisTaskClient(CreateImage2ImageTask(DashScopeTaskStatus.Succeeded, new ImageSynthesisResult(ImageUrl)));

        // Act
        var generation = dashScopeClient.AsImageGenerator("wan2.5-t2i-preview", PollingOptions(clock)).EditImagesAsync(
            [new UriContent(ReferenceUrl, "image/png")],
            Prompt);
        clock.Advance(PollingInterval);
        await generation;

        // Assert
        Assert.Equal("wan2.5-t2i-preview", Assert.Single(created).Model);
        _ = dashScopeClient.DidNotReceiveWithAnyArgs().CreateImageSynthesisTaskAsync(null!, CancellationToken.None);
    }

    [Fact]
    public async Task GenerateAsync_FunctionEditModel_UsesTheDescriptionEditFunctionAndTheImageAsBaseAsync()
    {
        // Arrange
        var clock = new FakeTimeProvider();
        var (dashScopeClient, created, _) = CreateImage2ImageSynthesisTaskClient(CreateImage2ImageTask(DashScopeTaskStatus.Succeeded, new ImageSynthesisResult(ImageUrl)));

        // Act
        var generation = dashScopeClient.AsImageGenerator(FunctionEditModelId, PollingOptions(clock)).EditImageAsync(
            new DataContent(ImageBytes, "image/png"),
            Prompt);
        clock.Advance(PollingInterval);
        await generation;

        // Assert
        Assert.Equivalent(
            new Image2ImageSynthesisRequest
            {
                Model = FunctionEditModelId,
                Input = new Image2ImageSynthesisInput { Prompt = Prompt, Function = "description_edit", BaseImageUrl = MultimodalMessageContent.ImageContent(ImageBytes, "image/png").Image },
                Parameters = new Image2ImageSynthesisParameters { N = 1 }
            },
            Assert.Single(created));
    }

    [Fact]
    public async Task GenerateAsync_FunctionEditModelWithRawInput_KeepsTheFunctionAndTheOtherMembersAsync()
    {
        // Arrange
        const string maskUrl = "https://example.com/mask.png";
        var clock = new FakeTimeProvider();
        var (dashScopeClient, created, _) = CreateImage2ImageSynthesisTaskClient(CreateImage2ImageTask(DashScopeTaskStatus.Succeeded, new ImageSynthesisResult(ImageUrl)));
        var rawInput = new Image2ImageSynthesisInput { Function = "description_edit_with_mask", MaskImageUrl = maskUrl };

        // Act
        var generation = dashScopeClient.AsImageGenerator(FunctionEditModelId, PollingOptions(clock)).EditImagesAsync(
            [new UriContent(ReferenceUrl, "image/png")],
            Prompt,
            new ImageGenerationOptions { AdditionalProperties = new AdditionalPropertiesDictionary { { "input", rawInput } } });
        clock.Advance(PollingInterval);
        await generation;

        // Assert
        var request = Assert.Single(created);
        Assert.Equivalent(
            new Image2ImageSynthesisInput
            {
                Prompt = Prompt,
                Function = "description_edit_with_mask",
                MaskImageUrl = maskUrl,
                BaseImageUrl = ReferenceUrl
            },
            request.Input);

        // the input instance is not edited in place
        Assert.Null(rawInput.Prompt);
        Assert.Null(rawInput.BaseImageUrl);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public async Task GenerateAsync_FunctionEditModelWithOtherThanOneImage_ThrowsNotSupportedExceptionAsync(int imageCount)
    {
        // Arrange
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var generator = dashScopeClient.AsImageGenerator(FunctionEditModelId);
        AIContent[] images = [new UriContent(ReferenceUrl, "image/png"), new UriContent(SecondImageUrl, "image/png")];

        // Act
        var generate = () => generator.EditImagesAsync(images.Take(imageCount), Prompt);

        // Assert
        await Assert.ThrowsAsync<NotSupportedException>(generate);
        _ = dashScopeClient.DidNotReceiveWithAnyArgs().CreateImage2ImageSynthesisTaskAsync(null!, CancellationToken.None);
    }

    [Theory]
    [InlineData(ModelId, DashScopeImageGenerationEndpoint.ImageSynthesisTask)]
    [InlineData(ImageSynthesisModelId, DashScopeImageGenerationEndpoint.MultimodalGeneration)]
    [InlineData(ImageGenerationModelId, DashScopeImageGenerationEndpoint.MultimodalGeneration)]
    public async Task GenerateAsync_EndpointOption_OverridesTheEndpointOfTheModelAsync(
        string modelId,
        DashScopeImageGenerationEndpoint endpoint)
    {
        // Arrange
        var clock = new FakeTimeProvider();
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var synchronousRequests = new List<MultimodalRequest>();
        var created = new List<ImageSynthesisRequest>();
        dashScopeClient.Configure()
            .GetMultimodalGenerationAsync(Arg.Do<MultimodalRequest>(synchronousRequests.Add), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(CreateMultimodalResponse(null, MultimodalMessageContent.ImageContent(ImageUrl))));
        dashScopeClient.Configure()
            .CreateImageSynthesisTaskAsync(Arg.Do<ImageSynthesisRequest>(created.Add), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(CreateCreatedImageSynthesisTask()));
        dashScopeClient.Configure()
            .GetImageSynthesisTaskAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(CreateImageSynthesisTask(DashScopeTaskStatus.Succeeded, new ImageSynthesisResult(ImageUrl))));

        // Act
        var generation = dashScopeClient
            .AsImageGenerator(modelId, PollingOptions(clock) with { Endpoint = endpoint })
            .GenerateImagesAsync(Prompt);
        clock.Advance(PollingInterval);
        await generation;

        // Assert
        if (endpoint == DashScopeImageGenerationEndpoint.MultimodalGeneration)
        {
            Assert.Single(synchronousRequests);
            Assert.Empty(created);
        }
        else
        {
            Assert.Empty(synchronousRequests);
            Assert.Single(created);
        }
    }

    [Fact]
    public async Task GenerateAsync_TextToImageTaskWithOriginalImages_ThrowsNotSupportedExceptionAsync()
    {
        // Arrange
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        // the endpoint is fixed on a text-to-image API, which would drop the images silently
        var generator = dashScopeClient.AsImageGenerator(
            ImageSynthesisModelId,
            new DashScopeImageGeneratorOptions { Endpoint = DashScopeImageGenerationEndpoint.ImageSynthesisTask });

        // Act
        var edit = () => generator.EditImagesAsync([new UriContent(ReferenceUrl, "image/png")], Prompt);

        // Assert
        await Assert.ThrowsAsync<NotSupportedException>(edit);
        _ = dashScopeClient.DidNotReceiveWithAnyArgs().CreateImageSynthesisTaskAsync(null!, CancellationToken.None);
    }

    [Theory]
    // the media type the download named, the url of the image, the media type of the content
    [InlineData("image/png", "https://example.com/image", "image/png")]
    [InlineData("application/octet-stream", "https://example.com/a.jpeg", "image/jpeg")]
    [InlineData(null, "https://example.com/a.png?Expires=1&Signature=abc", "image/png")]
    [InlineData(null, "https://example.com/image", "image/png")]
    [InlineData("image/webp", "https://example.com/a.png", "image/webp")]
    public async Task GenerateAsync_ResponseFormatData_DownloadsTheImagesAsync(string? reportedMediaType, string url, string mediaType)
    {
        // Arrange
        var (dashScopeClient, _) = CreateSynchronousClient(CreateMultimodalResponse(null, MultimodalMessageContent.ImageContent(url)));
        // the urls are signed, the download is left to the DashScope client
        MemoryStream? download = null;
        dashScopeClient.Configure()
            .DownloadFromUrlAsync(url, Arg.Any<CancellationToken>())
            .Returns(_ => Task.FromResult(new DashScopeDownloadStream(download = new MemoryStream(ImageBytes), reportedMediaType)));

        // Act
        var result = await dashScopeClient.AsImageGenerator(ModelId).GenerateImagesAsync(
            Prompt,
            new ImageGenerationOptions { ResponseFormat = ImageGenerationResponseFormat.Data });

        // Assert
        var data = Assert.IsType<DataContent>(Assert.Single(result.Contents));
        Assert.Equal(ImageBytes, data.Data.ToArray());
        // an image type the download named wins, then the extension of the url, png for the rest
        Assert.Equal(mediaType, data.MediaType);
        _ = dashScopeClient.Received(1).DownloadFromUrlAsync(url, Arg.Any<CancellationToken>());

        // the stream of the download is disposed
        Assert.False(download!.CanRead);
    }

    [Fact]
    public async Task GenerateAsync_ResponseFormatData_DownloadFails_ThrowsDashScopeExceptionAsync()
    {
        // Arrange
        var (dashScopeClient, _) = CreateSynchronousClient(CreateMultimodalResponse(null, MultimodalMessageContent.ImageContent(ImageUrl)));
        var expired = new DashScopeException(ImageUrl, 403, null, "Request has expired");
        dashScopeClient.Configure()
            .DownloadFromUrlAsync(ImageUrl, Arg.Any<CancellationToken>())
            .Returns(Task.FromException<DashScopeDownloadStream>(expired));
        var generate = () => dashScopeClient.AsImageGenerator(ModelId).GenerateImagesAsync(
            Prompt,
            new ImageGenerationOptions { ResponseFormat = ImageGenerationResponseFormat.Data });

        // Act
        var exception = await Assert.ThrowsAsync<DashScopeException>(generate);

        // Assert
        // the failure of the download is the one of the DashScope client
        Assert.Same(expired, exception);
    }

    [Fact]
    public void GetService_ReturnsMetadataAndClients()
    {
        // Arrange
        var baseAddress = new Uri("https://dashscope.aliyuncs.com/api/v1/");
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.BaseAddress.Returns(baseAddress);
        var generator = dashScopeClient.AsImageGenerator(ModelId);
        IImageGenerator imageGenerator = generator;

        // Act
        var metadata = imageGenerator.GetService<ImageGeneratorMetadata>();
        var innerClient = imageGenerator.GetService<IDashScopeClient>();
        var self = imageGenerator.GetService<IImageGenerator>();
        var withKey = imageGenerator.GetService(typeof(ImageGeneratorMetadata), "key");

        // Assert
        Assert.Equal("dashscope", metadata?.ProviderName);
        Assert.Equal(baseAddress, metadata?.ProviderUri);
        Assert.Equal(ModelId, metadata?.DefaultModelId);
        Assert.Same(dashScopeClient, innerClient);
        Assert.Same(generator, self);
        Assert.Null(withKey);
    }

    [Fact]
    public async Task GenerateAsync_UseOpenTelemetry_ReportsProviderAndModelInActivityAsync()
    {
        // Arrange
        var baseAddress = new Uri("https://dashscope.aliyuncs.com/api/v1/");
        var response = CreateMultimodalResponse(null, MultimodalMessageContent.ImageContent(ImageUrl));
        var (dashScopeClient, _) = CreateSynchronousClient(response);
        dashScopeClient.BaseAddress.Returns(baseAddress);
        IImageGenerator generator = dashScopeClient
            .AsImageGenerator(ModelId)
            .AsBuilder()
            .UseOpenTelemetry(sourceName: TelemetrySourceName)
            .Build();
        var activities = new List<Activity>();
        using var listener = new ActivityListener();
        listener.ShouldListenTo = source => source.Name == TelemetrySourceName;
        listener.Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded;
        listener.ActivityStarted = activities.Add;
        ActivitySource.AddActivityListener(listener);

        // Act
        await generator.GenerateImagesAsync(Prompt, new ImageGenerationOptions { Count = 2, ImageSize = new Size(1024, 1024) });

        // Assert
        var activity = Assert.Single(activities);
        Assert.Equal($"generate_content {ModelId}", activity.OperationName);
        Assert.Equal("dashscope", activity.GetTagItem("gen_ai.provider.name"));
        Assert.Equal(ModelId, activity.GetTagItem("gen_ai.request.model"));
        Assert.Equal(baseAddress.Host, activity.GetTagItem("server.address"));
        Assert.Equal(baseAddress.Port, (int)activity.GetTagItem("server.port")!);
        Assert.Equal("image", activity.GetTagItem("gen_ai.output.type"));
    }

    /// <summary>
    /// The contents of the user message of a request without original images.
    /// </summary>
    private static List<MultimodalMessageContent> TextPrompt()
        => new() { MultimodalMessageContent.TextContent(Prompt) };

    private static ModelResponse<MultimodalOutput, MultimodalTokenUsage> CreateMultimodalResponse(
        MultimodalTokenUsage? usage,
        params MultimodalMessageContent[] contents)
        => new()
        {
            Output = new MultimodalOutput(new List<MultimodalChoice> { new("stop", MultimodalMessage.Assistant(contents)) }),
            RequestId = RequestId,
            Usage = usage
        };

    private static ModelResponse<ImageGenerationOutput, MultimodalTokenUsage> CreateCreatedImageGenerationTask()
        => new()
        {
            Output = new ImageGenerationOutput { TaskId = TaskId, TaskStatus = DashScopeTaskStatus.Pending },
            RequestId = RequestId
        };

    private static ImageGenerationTask CreateImageGenerationTask(DashScopeTaskStatus status, params MultimodalMessageContent[] contents)
        => new(
            RequestId,
            new ImageGenerationOutput
            {
                TaskId = TaskId,
                TaskStatus = status,
                Choices = contents.Length == 0
                    ? null
                    : new List<MultimodalChoice> { new("stop", MultimodalMessage.Assistant(contents)) }
            });

    private static ModelResponse<ImageSynthesisOutput, ImageSynthesisUsage> CreateCreatedImageSynthesisTask()
        => new()
        {
            Output = new ImageSynthesisOutput { TaskId = TaskId, TaskStatus = DashScopeTaskStatus.Pending },
            RequestId = RequestId
        };

    private static ImageSynthesisTask CreateImageSynthesisTask(DashScopeTaskStatus status, params ImageSynthesisResult[] results)
        => new(
            RequestId,
            new ImageSynthesisOutput { TaskId = TaskId, TaskStatus = status, Results = results.ToList() },
            new ImageSynthesisUsage(results.Length));

    private static ModelResponse<Image2ImageSynthesisOutput, ImageSynthesisUsage> CreateCreatedImage2ImageTask()
        => new()
        {
            Output = new Image2ImageSynthesisOutput { TaskId = TaskId, TaskStatus = DashScopeTaskStatus.Pending },
            RequestId = RequestId
        };

    private static Image2ImageSynthesisTask CreateImage2ImageTask(DashScopeTaskStatus status, params ImageSynthesisResult[] results)
        => new(
            RequestId,
            new Image2ImageSynthesisOutput { TaskId = TaskId, TaskStatus = status, Results = results.ToList() },
            new ImageSynthesisUsage(results.Length));

    private static DashScopeImageGeneratorOptions PollingOptions(FakeTimeProvider clock)
        => new() { TimeProvider = clock, PollingInterval = PollingInterval };

    /// <summary>
    /// Lets a polling interval pass and waits until the generator made the query it triggers and
    /// started to wait for the next one.
    /// </summary>
    private static Task PassPollingIntervalAsync(FakeTimeProvider clock, ConcurrentQueue<string> queries, int expectedQueries)
    {
        clock.Advance(PollingInterval);
        return WaitUtils.UntilAsync(() => queries.Count == expectedQueries && clock.TimerCount == expectedQueries + 1);
    }

    private static (IDashScopeClient Client, List<MultimodalRequest> Requests) CreateSynchronousClient(
        ModelResponse<MultimodalOutput, MultimodalTokenUsage> response)
    {
        var client = Substitute.For<IDashScopeClient>();
        var requests = new List<MultimodalRequest>();
        client.Configure()
            .GetMultimodalGenerationAsync(Arg.Do<MultimodalRequest>(requests.Add), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(response));
        return (client, requests);
    }

    private static (IDashScopeClient Client, List<ImageGenerationRequestModel> Created, ConcurrentQueue<string> Queries)
        CreateImageGenerationTaskClient(params ImageGenerationTask[] queries)
    {
        var client = Substitute.For<IDashScopeClient>();
        var created = new List<ImageGenerationRequestModel>();
        var queried = new ConcurrentQueue<string>();
        client.Configure()
            .CreateImageGenerationTaskAsync(Arg.Do<ImageGenerationRequestModel>(created.Add), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(CreateCreatedImageGenerationTask()));
        ReturnsInTurn(
            client.Configure().GetImageGenerationTaskAsync(Arg.Do<string>(queried.Enqueue), Arg.Any<CancellationToken>()),
            queries);
        return (client, created, queried);
    }

    private static (IDashScopeClient Client, List<ImageSynthesisRequest> Created, ConcurrentQueue<string> Queries)
        CreateImageSynthesisTaskClient(params ImageSynthesisTask[] queries)
    {
        var client = Substitute.For<IDashScopeClient>();
        var created = new List<ImageSynthesisRequest>();
        var queried = new ConcurrentQueue<string>();
        client.Configure()
            .CreateImageSynthesisTaskAsync(Arg.Do<ImageSynthesisRequest>(created.Add), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(CreateCreatedImageSynthesisTask()));
        ReturnsInTurn(
            client.Configure().GetImageSynthesisTaskAsync(Arg.Do<string>(queried.Enqueue), Arg.Any<CancellationToken>()),
            queries);
        return (client, created, queried);
    }

    private static (IDashScopeClient Client, List<Image2ImageSynthesisRequest> Created, ConcurrentQueue<string> Queries)
        CreateImage2ImageSynthesisTaskClient(params Image2ImageSynthesisTask[] queries)
    {
        var client = Substitute.For<IDashScopeClient>();
        var created = new List<Image2ImageSynthesisRequest>();
        var queried = new ConcurrentQueue<string>();
        client.Configure()
            .CreateImage2ImageSynthesisTaskAsync(Arg.Do<Image2ImageSynthesisRequest>(created.Add), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(CreateCreatedImage2ImageTask()));
        ReturnsInTurn(
            client.Configure()
                .GetImage2ImageSynthesisTaskAsync(Arg.Do<string>(queried.Enqueue), Arg.Any<CancellationToken>()),
            queries);
        return (client, created, queried);
    }

    /// <summary>
    /// Makes a call answered with the values in turn, the last one again and again.
    /// </summary>
    private static void ReturnsInTurn<T>(Task<T> call, IReadOnlyList<T> values)
        => call.Returns(Task.FromResult(values[0]), values.Skip(1).Select(value => Task.FromResult(value)).ToArray());
}
