using System.Diagnostics;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Tests.Shared.Utils;
using Microsoft.Extensions.AI;
using NSubstitute;
using NSubstitute.Extensions;

namespace Cnblogs.DashScope.AI.UnitTests;

public class EmbeddingClientTests
{
    /// <summary>
    /// The name of the activity source the telemetry tests listen to. Each test class uses its own,
    /// so the classes running in parallel do not see each other's activities.
    /// </summary>
    private const string TelemetrySourceName = "Cnblogs.DashScope.AI.UnitTests.EmbeddingClientTests";

    [Fact]
    public async Task EmbeddingClient_Text_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.TextEmbedding.EmbeddingClientNoSse;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetEmbeddingsAsync(
                Arg.Any<ModelRequest<TextEmbeddingInput, ITextEmbeddingParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(testCase.ResponseModel));
        var client = dashScopeClient.AsEmbeddingGenerator(testCase.RequestModel.Model, 1024);
        var content = testCase.RequestModel.Input.Texts.ToList();
        var parameter = testCase.RequestModel.Parameters;

        // Act
        var response = await client.GenerateAsync(
            content,
            new EmbeddingGenerationOptions
            {
                ModelId = testCase.RequestModel.Model, Dimensions = parameter?.Dimension
            });

        // Assert
        _ = dashScopeClient.Received().GetEmbeddingsAsync(
            Arg.Is<ModelRequest<TextEmbeddingInput, ITextEmbeddingParameters>>(m
                => m.IsEquivalent(testCase.RequestModel)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(
            testCase.ResponseModel.Output.Embeddings.Select(x => x.Embedding),
            response.Select(x => x.Vector.ToArray()));
    }

    [Fact]
    public async Task EmbeddingClient_TextWithoutModelIdInOptions_UsesModelIdFromConstructorAsync()
    {
        // Arrange
        var testCase = Snapshots.TextEmbedding.EmbeddingClientNoSse;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetEmbeddingsAsync(
                Arg.Any<ModelRequest<TextEmbeddingInput, ITextEmbeddingParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(testCase.ResponseModel));
        var client = dashScopeClient.AsEmbeddingGenerator(testCase.RequestModel.Model, 1024);
        var content = testCase.RequestModel.Input.Texts.ToList();
        var parameter = testCase.RequestModel.Parameters;

        // Act
        var response = await client.GenerateAsync(
            content,
            new EmbeddingGenerationOptions { Dimensions = parameter?.Dimension });

        // Assert
        _ = dashScopeClient.Received().GetEmbeddingsAsync(
            Arg.Is<ModelRequest<TextEmbeddingInput, ITextEmbeddingParameters>>(m
                => m.IsEquivalent(testCase.RequestModel)),
            Arg.Any<CancellationToken>());
        Assert.All(response, x => Assert.Equal(testCase.RequestModel.Model, x.ModelId));
    }

    [Fact]
    public async Task EmbeddingClient_TextWithModelIdInOptions_UsesModelIdFromOptionsAsync()
    {
        // Arrange
        var testCase = Snapshots.TextEmbedding.EmbeddingClientNoSse;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var actualRequests = new List<ModelRequest<TextEmbeddingInput, ITextEmbeddingParameters>>();
        dashScopeClient.Configure()
            .GetEmbeddingsAsync(
                Arg.Do<ModelRequest<TextEmbeddingInput, ITextEmbeddingParameters>>(actualRequests.Add),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(testCase.ResponseModel));
        var client = dashScopeClient.AsEmbeddingGenerator(testCase.RequestModel.Model, 1024);

        // Act
        var response = await client.GenerateAsync(
            ["你好"],
            new EmbeddingGenerationOptions { ModelId = "text-embedding-v4" });

        // Assert
        Assert.Equal("text-embedding-v4", Assert.Single(actualRequests).Model);
        Assert.All(response, x => Assert.Equal("text-embedding-v4", x.ModelId));
    }

    [Theory]
    [InlineData(1024)]
    [InlineData(null)]
    public void EmbeddingClient_GetService_ReturnsMetadataAndClients(int? dimensions)
    {
        // Arrange
        var baseAddress = new Uri("https://dashscope.aliyuncs.com/api/v1/");
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.BaseAddress.Returns(baseAddress);
        var client = dashScopeClient.AsEmbeddingGenerator("text-embedding-v4", dimensions);
        IEmbeddingGenerator<string, Embedding<float>> generator = client;

        // Act
        var metadata = generator.GetService<EmbeddingGeneratorMetadata>();
        var innerClient = generator.GetService<IDashScopeClient>();
        var self = generator.GetService<IEmbeddingGenerator<string, Embedding<float>>>();
        var withKey = generator.GetService(typeof(EmbeddingGeneratorMetadata), "key");

        // Assert
        Assert.Equal("dashscope", metadata?.ProviderName);
        Assert.Equal(baseAddress, metadata?.ProviderUri);
        Assert.Equal("text-embedding-v4", metadata?.DefaultModelId);
        Assert.Equal(dimensions, metadata?.DefaultModelDimensions);
        Assert.Same(dashScopeClient, innerClient);
        Assert.Same(client, self);
        Assert.Null(withKey);
    }

    [Fact]
    public async Task EmbeddingClient_UseOpenTelemetry_ReportsProviderAndDimensionsInActivityAsync()
    {
        // Arrange
        var testCase = Snapshots.TextEmbedding.EmbeddingClientNoSse;
        var baseAddress = new Uri("https://dashscope.aliyuncs.com/api/v1/");
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.BaseAddress.Returns(baseAddress);
        dashScopeClient.Configure()
            .GetEmbeddingsAsync(
                Arg.Any<ModelRequest<TextEmbeddingInput, ITextEmbeddingParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(testCase.ResponseModel));
        IEmbeddingGenerator<string, Embedding<float>> generator = dashScopeClient
            .AsEmbeddingGenerator(testCase.RequestModel.Model, 1024)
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
        // no dimensions in the options: the ones of the generator are reported
        await generator.GenerateAsync(["你好"]);

        // Assert
        var activity = Assert.Single(activities);
        Assert.Equal($"embeddings {testCase.RequestModel.Model}", activity.OperationName);
        Assert.Equal("dashscope", activity.GetTagItem("gen_ai.provider.name"));
        Assert.Equal(testCase.RequestModel.Model, activity.GetTagItem("gen_ai.request.model"));
        Assert.Equal(baseAddress.Host, activity.GetTagItem("server.address"));
        Assert.Equal(baseAddress.Port, (int)activity.GetTagItem("server.port")!);
        Assert.Equal(1024, (int)activity.GetTagItem("gen_ai.embeddings.dimension.count")!);
    }
}
