using System.Diagnostics;
using System.Globalization;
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

    [Fact]
    public async Task EmbeddingClient_RawParametersFromFactory_AreFilledByTheOptionsAsync()
    {
        // Arrange
        // the instruct goes with the query type of a real capture, the dimension is the one asked for
        var testCase = Snapshots.TextEmbedding.QwenNoSse;
        var dashScopeClient = CreateRecordingClient(testCase.ResponseModel, out var requests);
        var client = dashScopeClient.AsEmbeddingGenerator(testCase.RequestModel.Model, 1024);
        var raw = new TextEmbeddingParameters
        {
            TextType = "query",
            Instruct = "Given a user query, retrieve the most relevant document from the corpus"
        };

        // Act
        await client.GenerateAsync(
            testCase.RequestModel.Input.Texts,
            new EmbeddingGenerationOptions { Dimensions = 2560, RawRepresentationFactory = _ => raw });

        // Assert
        var parameters = Assert.IsType<TextEmbeddingParameters>(Assert.Single(requests).Parameters);
        Assert.Equal("query", parameters.TextType);
        Assert.Equal(raw.Instruct, parameters.Instruct);
        Assert.Equal(2560, parameters.Dimension);
        // the options are filled into a copy, the raw instance is left alone
        Assert.NotSame(raw, parameters);
        Assert.Null(raw.Dimension);
    }

    [Fact]
    public async Task EmbeddingClient_RawParameters_WinOverTheOptionsAsync()
    {
        // Arrange
        var testCase = Snapshots.TextEmbedding.QwenNoSse;
        var dashScopeClient = CreateRecordingClient(testCase.ResponseModel, out var requests);
        var client = dashScopeClient.AsEmbeddingGenerator(testCase.RequestModel.Model, 1024);

        // Act
        await client.GenerateAsync(
            testCase.RequestModel.Input.Texts,
            new EmbeddingGenerationOptions
            {
                Dimensions = 1024,
                AdditionalProperties = new AdditionalPropertiesDictionary { ["TextType"] = "document" },
                RawRepresentationFactory = _ => new TextEmbeddingParameters { Dimension = 768, TextType = "query" }
            });

        // Assert
        // the members the raw parameters set are sent as they are
        var parameters = Assert.IsType<TextEmbeddingParameters>(Assert.Single(requests).Parameters);
        Assert.Equal(768, parameters.Dimension);
        Assert.Equal("query", parameters.TextType);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task EmbeddingClient_WithoutDimensionsInOptions_UsesTheOnesOfTheGeneratorAsync(bool withOptions)
    {
        // Arrange
        var testCase = Snapshots.TextEmbedding.QwenNoSse;
        var dashScopeClient = CreateRecordingClient(testCase.ResponseModel, out var requests);
        var client = dashScopeClient.AsEmbeddingGenerator(testCase.RequestModel.Model, 1024);
        EmbeddingGenerationOptions? options = withOptions ? new() { ModelId = testCase.RequestModel.Model } : null;

        // Act
        await client.GenerateAsync(testCase.RequestModel.Input.Texts, options);

        // Assert
        // the dimensions of the generator apply when the options name none
        Assert.Equal(1024, Assert.IsType<TextEmbeddingParameters>(Assert.Single(requests).Parameters).Dimension);
    }

    [Fact]
    public async Task EmbeddingClient_RawParametersFromFactory_WinOverTheRawEntryAsync()
    {
        // Arrange
        var testCase = Snapshots.TextEmbedding.QwenNoSse;
        var dashScopeClient = CreateRecordingClient(testCase.ResponseModel, out var requests);
        var client = dashScopeClient.AsEmbeddingGenerator(testCase.RequestModel.Model);
        var options = new EmbeddingGenerationOptions
        {
            AdditionalProperties = new AdditionalPropertiesDictionary
            {
                ["raw"] = new TextEmbeddingParameters { TextType = "document" }
            },
            RawRepresentationFactory = _ => new TextEmbeddingParameters { TextType = "query" }
        };

        // Act
        await client.GenerateAsync(testCase.RequestModel.Input.Texts, options);

        // Assert
        Assert.Equal("query", Assert.IsType<TextEmbeddingParameters>(Assert.Single(requests).Parameters).TextType);
    }

    [Fact]
    public async Task EmbeddingClient_RawParametersInAdditionalProperties_AreFilledByTheOptionsAsync()
    {
        // Arrange
        var testCase = Snapshots.TextEmbedding.QwenNoSse;
        var dashScopeClient = CreateRecordingClient(testCase.ResponseModel, out var requests);
        var client = dashScopeClient.AsEmbeddingGenerator(testCase.RequestModel.Model);
        var raw = new TextEmbeddingParameters
        {
            Instruct = "Given a user query, retrieve the most relevant document from the corpus"
        };
        var options = new EmbeddingGenerationOptions
        {
            Dimensions = 2560,
            AdditionalProperties = new AdditionalPropertiesDictionary
            {
                ["raw"] = raw,
                ["TextType"] = "query"
            }
        };

        // Act
        await client.GenerateAsync(testCase.RequestModel.Input.Texts, options);

        // Assert
        var parameters = Assert.IsType<TextEmbeddingParameters>(Assert.Single(requests).Parameters);
        Assert.Equal(raw.Instruct, parameters.Instruct);
        Assert.Equal("query", parameters.TextType);
        Assert.Equal(2560, parameters.Dimension);
        Assert.NotSame(raw, parameters);
        Assert.Null(raw.Dimension);
    }

    [Fact]
    public async Task EmbeddingClient_MoreTextsThanTheBatchSize_SendsTenTextsPerRequestAsync()
    {
        // Arrange
        // text-embedding-v3 takes 10 texts per request
        var testCase = Snapshots.TextEmbedding.EmbeddingClientNoSse;
        var dashScopeClient = CreateRecordingClient(testCase.ResponseModel, out var requests);
        var client = dashScopeClient.AsEmbeddingGenerator(testCase.RequestModel.Model, 1024);
        var texts = NumberedTexts(25);

        // Act
        await client.GenerateAsync(texts);

        // Assert
        // the last request carries the texts left, every request carries the same parameters
        var expected = texts.Chunk(10).Select(batch => new ModelRequest<TextEmbeddingInput, ITextEmbeddingParameters>
        {
            Model = testCase.RequestModel.Model,
            Input = new TextEmbeddingInput { Texts = batch },
            Parameters = new TextEmbeddingParameters { Dimension = 1024 }
        }).ToList();
        Assert.Equal(3, requests.Count);
        for (var i = 0; i < expected.Count; i++)
        {
            Assert.Equivalent(expected[i], requests[i]);
        }
    }

    [Fact]
    public async Task EmbeddingClient_MoreTextsThanTheBatchSize_KeepsTheEmbeddingsWithTheirTextsAsync()
    {
        // Arrange
        // the embedding of a text carries the number of the text
        var dashScopeClient = CreateEchoClient(withUsage: true);
        var client = dashScopeClient.AsEmbeddingGenerator("text-embedding-v4", 1024);
        var texts = NumberedTexts(25);

        // Act
        var response = await client.GenerateAndZipAsync(texts);

        // Assert
        Assert.Equal(texts, response.Select(x => x.Value));
        Assert.Equal(Enumerable.Range(0, 25), response.Select(x => (int)x.Embedding.Vector.Span[0]));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task EmbeddingClient_MoreTextsThanTheBatchSize_SumsTheUsageOfTheRequestsAsync(bool withUsage)
    {
        // Arrange
        var dashScopeClient = CreateEchoClient(withUsage);
        var client = dashScopeClient.AsEmbeddingGenerator("text-embedding-v4", 1024);

        // Act
        var response = await client.GenerateAsync(NumberedTexts(25));

        // Assert
        // 25 texts, one token each
        if (withUsage)
        {
            Assert.Equal(25, response.Usage?.InputTokenCount);
            Assert.Equal(25, response.Usage?.TotalTokenCount);
            Assert.Null(response.Usage?.OutputTokenCount);
        }
        else
        {
            Assert.Null(response.Usage);
        }
    }

    [Fact]
    public async Task EmbeddingClient_OneRequest_ReportsItsRequestIdAsync()
    {
        // Arrange
        var dashScopeClient = CreateEchoClient(withUsage: true);
        var client = dashScopeClient.AsEmbeddingGenerator("text-embedding-v4", 1024);

        // Act
        var response = await client.GenerateAsync(NumberedTexts(10));

        // Assert
        Assert.Equal("request-1", response.AdditionalProperties?["RequestId"]);
    }

    [Fact]
    public async Task EmbeddingClient_SeveralRequests_ListsTheRequestIdsAsync()
    {
        // Arrange
        var dashScopeClient = CreateEchoClient(withUsage: true);
        var client = dashScopeClient.AsEmbeddingGenerator("text-embedding-v4", 1024);

        // Act
        var response = await client.GenerateAsync(NumberedTexts(25));

        // Assert
        var requestIds = Assert.IsType<string[]>(response.AdditionalProperties?["RequestId"]);
        Assert.Equal(["request-1", "request-2", "request-3"], requestIds);
    }

    [Fact]
    public async Task EmbeddingClient_WithoutTexts_SendsNoRequestAsync()
    {
        // Arrange
        var testCase = Snapshots.TextEmbedding.EmbeddingClientNoSse;
        var dashScopeClient = CreateRecordingClient(testCase.ResponseModel, out var requests);
        var client = dashScopeClient.AsEmbeddingGenerator(testCase.RequestModel.Model, 1024);

        // Act
        var response = await client.GenerateAsync([]);

        // Assert
        Assert.Empty(requests);
        Assert.Empty(response);
        Assert.Null(response.Usage);
        Assert.Null(response.AdditionalProperties);
    }

    [Fact]
    public async Task EmbeddingClient_MaxBatchSizeOfTheGenerator_SizesTheRequestsAsync()
    {
        // Arrange
        // qwen3.7-text-embedding takes 20 texts per request
        var testCase = Snapshots.TextEmbedding.QwenNoSse;
        var dashScopeClient = CreateRecordingClient(testCase.ResponseModel, out var requests);
        var client = dashScopeClient.AsEmbeddingGenerator(testCase.RequestModel.Model, 1024, maxBatchSize: 20);

        // Act
        await client.GenerateAsync(NumberedTexts(25));

        // Assert
        Assert.Equal(new[] { 20, 5 }, requests.Select(r => r.Input.Texts.Count()));
    }

    [Theory]
    [InlineData(7)]
    [InlineData("7")]
    public async Task EmbeddingClient_MaxBatchSizeInTheOptions_WinsOverTheOneOfTheGeneratorAsync(object maxBatchSize)
    {
        // Arrange
        var testCase = Snapshots.TextEmbedding.QwenNoSse;
        var dashScopeClient = CreateRecordingClient(testCase.ResponseModel, out var requests);
        var client = dashScopeClient.AsEmbeddingGenerator(testCase.RequestModel.Model, 1024, maxBatchSize: 20);

        // Act
        await client.GenerateAsync(
            NumberedTexts(25),
            new EmbeddingGenerationOptions
            {
                AdditionalProperties = new AdditionalPropertiesDictionary { ["maxBatchSize"] = maxBatchSize }
            });

        // Assert
        Assert.Equal(new[] { 7, 7, 7, 4 }, requests.Select(r => r.Input.Texts.Count()));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData("many")]
    [InlineData(null)]
    public async Task EmbeddingClient_InvalidMaxBatchSizeInTheOptions_UsesTheOneOfTheGeneratorAsync(object? maxBatchSize)
    {
        // Arrange
        var testCase = Snapshots.TextEmbedding.QwenNoSse;
        var dashScopeClient = CreateRecordingClient(testCase.ResponseModel, out var requests);
        var client = dashScopeClient.AsEmbeddingGenerator(testCase.RequestModel.Model, 1024, maxBatchSize: 20);

        // Act
        await client.GenerateAsync(
            NumberedTexts(25),
            new EmbeddingGenerationOptions
            {
                AdditionalProperties = new AdditionalPropertiesDictionary { ["maxBatchSize"] = maxBatchSize }
            });

        // Assert
        Assert.Equal(new[] { 20, 5 }, requests.Select(r => r.Input.Texts.Count()));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void EmbeddingClient_MaxBatchSizeBelowOne_Throws(int maxBatchSize)
    {
        // Arrange
        var dashScopeClient = Substitute.For<IDashScopeClient>();

        // Act
        var act = () => dashScopeClient.AsEmbeddingGenerator("text-embedding-v4", 1024, maxBatchSize);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    [Fact]
    public async Task EmbeddingClient_FailingRequest_StopsTheFollowingRequestsAsync()
    {
        // Arrange
        var testCase = Snapshots.TextEmbedding.QwenNoSse;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetEmbeddingsAsync(
                Arg.Any<ModelRequest<TextEmbeddingInput, ITextEmbeddingParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(
                Task.FromResult(testCase.ResponseModel),
                Task.FromException<ModelResponse<TextEmbeddingOutput, TextEmbeddingTokenUsage>>(
                    new InvalidOperationException("batch size is invalid")));
        var client = dashScopeClient.AsEmbeddingGenerator(testCase.RequestModel.Model, 1024);

        // Act
        var act = () => client.GenerateAsync(NumberedTexts(25));

        // Assert
        // the call fails as a whole, the texts of the third request are not sent
        await Assert.ThrowsAsync<InvalidOperationException>(act);
        _ = dashScopeClient.Received(2).GetEmbeddingsAsync(
            Arg.Any<ModelRequest<TextEmbeddingInput, ITextEmbeddingParameters>>(),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// The texts "0", "1" ... .
    /// </summary>
    private static List<string> NumberedTexts(int count)
        => Enumerable.Range(0, count).Select(i => i.ToString(CultureInfo.InvariantCulture)).ToList();

    /// <summary>
    /// A client that answers every embedding request with the response and records the requests.
    /// </summary>
    private static IDashScopeClient CreateRecordingClient(
        ModelResponse<TextEmbeddingOutput, TextEmbeddingTokenUsage> response,
        out List<ModelRequest<TextEmbeddingInput, ITextEmbeddingParameters>> requests)
    {
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        requests = [];
        dashScopeClient.Configure()
            .GetEmbeddingsAsync(
                Arg.Do<ModelRequest<TextEmbeddingInput, ITextEmbeddingParameters>>(requests.Add),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(response));
        return dashScopeClient;
    }

    /// <summary>
    /// A client that answers each embedding request with one embedding per text, the vector of a
    /// text carrying the number of the text, a request id of its own and as many tokens as texts,
    /// and records the requests.
    /// </summary>
    private static IDashScopeClient CreateEchoClient(
        bool withUsage)
    {
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var requestNumber = 0;
        List<ModelRequest<TextEmbeddingInput, ITextEmbeddingParameters>> requests = [];
        dashScopeClient.Configure()
            .GetEmbeddingsAsync(
                Arg.Do<ModelRequest<TextEmbeddingInput, ITextEmbeddingParameters>>(requests.Add),
                Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                requestNumber++;
                var request = call.ArgAt<ModelRequest<TextEmbeddingInput, ITextEmbeddingParameters>>(0);
                var items = request.Input.Texts.Select((text, index) => new TextEmbeddingItem(
                    index,
                    [float.Parse(text, CultureInfo.InvariantCulture)],
                    null));
                return Task.FromResult(new ModelResponse<TextEmbeddingOutput, TextEmbeddingTokenUsage>
                {
                    Output = new TextEmbeddingOutput(items.ToList()),
                    RequestId = $"request-{requestNumber}",
                    Usage = withUsage ? new TextEmbeddingTokenUsage(request.Input.Texts.Count()) : null
                });
            });
        return dashScopeClient;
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
