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
/// </remarks>
public sealed class DashScopeTextEmbeddingGenerator
    : IEmbeddingGenerator<string, Embedding<float>>
{
    private readonly IDashScopeClient _dashScopeClient;
    private readonly string _modelId;
    private readonly TextEmbeddingParameters _parameters;
    private readonly EmbeddingGeneratorMetadata _metadata;

    /// <summary>
    /// Initialize a new instance of the <see cref="DashScopeTextEmbeddingGenerator"/> class.
    /// </summary>
    /// <param name="dashScopeClient">The underlying client.</param>
    /// <param name="modelId">The model name used to generate embedding.</param>
    /// <param name="dimensions">The number of dimensions produced by the generator.</param>
    public DashScopeTextEmbeddingGenerator(IDashScopeClient dashScopeClient, string modelId, int? dimensions = null)
    {
        ArgumentNullException.ThrowIfNull(dashScopeClient);
        ArgumentNullException.ThrowIfNull(modelId);

        _dashScopeClient = dashScopeClient;
        _modelId = modelId;
        _parameters = new TextEmbeddingParameters { Dimension = dimensions };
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
        var rawResponse =
            await _dashScopeClient.GetTextEmbeddingsAsync(modelId, values, parameters, cancellationToken);
        var embeddings = rawResponse.Output.Embeddings.Select(
            e => new Embedding<float>(e.Embedding) { ModelId = modelId, CreatedAt = DateTimeOffset.Now });
        var rawUsage = rawResponse.Usage;
        var usage = rawUsage != null
            ? new UsageDetails { InputTokenCount = rawUsage.TotalTokens, TotalTokenCount = rawUsage.TotalTokens }
            : null;
        return new GeneratedEmbeddings<Embedding<float>>(embeddings)
        {
            Usage = usage,
            AdditionalProperties =
                new AdditionalPropertiesDictionary { { nameof(rawResponse.RequestId), rawResponse.RequestId } }
        };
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
}
