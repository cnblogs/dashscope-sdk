using System.Globalization;
using System.Text.Json;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Sdk.TextEmbedding;
using Microsoft.Extensions.AI;

namespace Cnblogs.DashScope.AI;

/// <summary>
/// An <see cref="IEmbeddingGenerator{TInput,TEmbedding}"/> for a DashScope client.
/// </summary>
/// <remarks>
/// The settings the options don't expose (the instruct of the instruct models, the output type
/// of the sparse vectors ...) go into a <see cref="TextEmbeddingParameters" /> returned by
/// <see cref="EmbeddingGenerationOptions.RawRepresentationFactory" /> or passed as the <c>raw</c>
/// entry of <see cref="EmbeddingGenerationOptions.AdditionalProperties" />. The members it leaves
/// unset are filled from the options, and the instance is never edited in place.
/// <para>
/// The service limits the texts a request carries, so the texts of a call are split into requests
/// of at most <see cref="MaxBatchSize" /> texts, sent one after another. The call fails as a whole
/// when one of the requests fails. The <c>RequestId</c> entry of the additional properties of the
/// result carries the id of the request, or the ids of all the requests in their order when there
/// were several.
/// </para>
/// </remarks>
public sealed class DashScopeTextEmbeddingGenerator
    : IEmbeddingGenerator<string, Embedding<float>>
{
    /// <summary>
    /// The texts a request carries unless the generator is told otherwise. It is the smallest
    /// limit of the text embedding API: 10 texts for text-embedding-v3 / v4, 20 for the qwen3.7
    /// series, 25 for text-embedding-v1 / v2.
    /// </summary>
    public const int DefaultMaxBatchSize = 10;

    private const string RequestIdPropertyKey = "RequestId";
    private const string MaxBatchSizePropertyKey = "maxBatchSize";

    private readonly IDashScopeClient _dashScopeClient;
    private readonly string _modelId;
    private readonly TextEmbeddingParameters _parameters;
    private readonly EmbeddingGeneratorMetadata _metadata;

    /// <summary>
    /// The most texts a request carries, <see cref="DefaultMaxBatchSize" /> unless the generator
    /// was created with another number. The "maxBatchSize" additional property of the options of
    /// a request overrides it for that request.
    /// </summary>
    private int MaxBatchSize { get; }

    /// <summary>
    /// Initialize a new instance of the <see cref="DashScopeTextEmbeddingGenerator"/> class.
    /// </summary>
    /// <param name="dashScopeClient">The underlying client.</param>
    /// <param name="modelId">The model name used to generate embedding.</param>
    /// <param name="dimensions">The number of dimensions produced by the generator.</param>
    /// <param name="maxBatchSize">The most texts a request carries, more texts are split into
    /// several requests sent one after another. Defaults to <see cref="DefaultMaxBatchSize" />.</param>
    /// <exception cref="ArgumentNullException"><paramref name="dashScopeClient" /> or <paramref name="modelId" /> is <c>null</c>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxBatchSize" /> is less than 1.</exception>
    public DashScopeTextEmbeddingGenerator(
        IDashScopeClient dashScopeClient,
        string modelId,
        int? dimensions = null,
        int maxBatchSize = DefaultMaxBatchSize)
    {
        ArgumentNullException.ThrowIfNull(dashScopeClient);
        ArgumentNullException.ThrowIfNull(modelId);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxBatchSize, 1);

        _dashScopeClient = dashScopeClient;
        _modelId = modelId;
        _parameters = new TextEmbeddingParameters { Dimension = dimensions };
        MaxBatchSize = maxBatchSize;
        _metadata = new EmbeddingGeneratorMetadata("dashscope", dashScopeClient.BaseAddress, modelId, dimensions);
    }

    /// <inheritdoc />
    public async Task<GeneratedEmbeddings<Embedding<float>>> GenerateAsync(
        IEnumerable<string> values,
        EmbeddingGenerationOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var parameters = ToParameters(options);
        var modelId = options?.ModelId ?? _modelId;
        var embeddings = new List<Embedding<float>>();
        var requestIds = new List<string>();
        UsageDetails? usage = null;
        foreach (var batch in values.Chunk(GetMaxBatchSize(options)))
        {
            var rawResponse =
                await _dashScopeClient.GetTextEmbeddingsAsync(modelId, batch, parameters, cancellationToken);
            embeddings.AddRange(rawResponse.Output.Embeddings.Select(
                e => new Embedding<float>(e.Embedding) { ModelId = modelId, CreatedAt = DateTimeOffset.Now }));
            requestIds.Add(rawResponse.RequestId);
            if (rawResponse.Usage is { } rawUsage)
            {
                var batchUsage = new UsageDetails
                {
                    InputTokenCount = rawUsage.TotalTokens,
                    TotalTokenCount = rawUsage.TotalTokens
                };
                if (usage is null)
                {
                    usage = batchUsage;
                }
                else
                {
                    usage.Add(batchUsage);
                }
            }
        }

        var response = new GeneratedEmbeddings<Embedding<float>>(embeddings) { Usage = usage };
        if (requestIds.Count > 0)
        {
            // the id of the request, the ids of all of them in their order when there were several
            response.AdditionalProperties = new AdditionalPropertiesDictionary
            {
                { RequestIdPropertyKey, requestIds.Count == 1 ? requestIds[0] : requestIds.ToArray() }
            };
        }

        return response;
    }

    /// <inheritdoc />
    public object? GetService(Type serviceType, object? serviceKey = null)
    {
        return
            serviceKey is not null ? null :
            serviceType == typeof(EmbeddingGeneratorMetadata) ? _metadata :
            serviceType == typeof(IDashScopeClient) ? _dashScopeClient :
            serviceType.IsInstanceOfType(this) ? this :
            null;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        // Nothing to dispose. Implementation required for the IEmbeddingGenerator interface.
    }

    /// <summary>
    /// Maps the options onto the parameters. The raw parameters are the base of them, the options
    /// are filled into the copy, so an instance handed to several requests is never edited in place.
    /// </summary>
    /// <param name="options">The options of the request.</param>
    /// <returns>The parameters the request is sent with.</returns>
    private TextEmbeddingParameters ToParameters(EmbeddingGenerationOptions? options)
    {
        var raw = options?.RawRepresentationFactory?.Invoke(this) as TextEmbeddingParameters
                  ?? options?.AdditionalProperties?.GetValueOrDefault("raw") as TextEmbeddingParameters;
        var parameters = raw is null
            ? new TextEmbeddingParameters()
            : JsonSerializer.Deserialize<TextEmbeddingParameters>(
                JsonSerializer.Serialize(raw, DashScopeDefaults.SerializationOptions),
                DashScopeDefaults.SerializationOptions) ?? new TextEmbeddingParameters();

        // the dimensions of the generator apply when neither the raw parameters nor the options name any
        parameters.Dimension ??= options?.Dimensions ?? _parameters.Dimension;
        parameters.OutputType ??=
            options?.AdditionalProperties?.GetValueOrDefault(nameof(TextEmbeddingParameters.OutputType)) as string;
        parameters.TextType ??=
            options?.AdditionalProperties?.GetValueOrDefault(nameof(TextEmbeddingParameters.TextType)) as string;
        return parameters;
    }

    /// <summary>
    /// The most texts a request of the call carries: the "maxBatchSize" entry of the additional
    /// properties of the options when it is a positive whole number, otherwise the one of the generator.
    /// </summary>
    /// <param name="options">The options of the request.</param>
    /// <returns>The most texts a request of the call carries.</returns>
    private int GetMaxBatchSize(EmbeddingGenerationOptions? options)
    {
        var raw = options?.AdditionalProperties?.GetValueOrDefault(MaxBatchSizePropertyKey)?.ToString();
        return raw is not null
               && int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var maxBatchSize)
               && maxBatchSize > 0
            ? maxBatchSize
            : MaxBatchSize;
    }
}
