using System.Diagnostics.CodeAnalysis;
using Cnblogs.DashScope.AI;
using Cnblogs.DashScope.Core;

// ReSharper disable once CheckNamespace
namespace Microsoft.Extensions.AI;

/// <summary>
/// Provides extension methods for working with <see cref="IDashScopeClient"/>s.</summary>
public static class DashScopeClientExtensions
{
    /// <summary>Gets an <see cref="IChatClient"/> for use with this <see cref="IDashScopeClient"/>.</summary>
    /// <param name="dashScopeClient">The client.</param>
    /// <param name="modelId">The model, <see cref="ChatOptions.ModelId"/> overrides it when set.</param>
    /// <param name="useVl">Whether to call the multimodal generation endpoint: <c>true</c> to call
    /// it for every request, <c>false</c> to call the text generation endpoint for every request.
    /// Leave the argument out to decide by the model of each request: the multimodal models (e.g.
    /// qwen3.5 / qwen3.6 series, qwen3.7-plus, qwen3.8-max, qwen3-vl-plus, gui-plus) go there, the
    /// other models go to the text generation endpoint.</param>
    /// <returns>An <see cref="IChatClient"/> that can be used to converse via the <see cref="IDashScopeClient"/>.</returns>
    public static IChatClient AsChatClient(this IDashScopeClient dashScopeClient, string modelId, bool useVl)
        => new DashScopeChatClient(dashScopeClient, modelId, useVl);

    /// <summary>Gets an <see cref="IChatClient"/> for use with this <see cref="IDashScopeClient"/>.</summary>
    /// <param name="dashScopeClient">The client.</param>
    /// <param name="modelId">The model, <see cref="ChatOptions.ModelId"/> overrides it when set.</param>
    /// <param name="options">The endpoint to call and whether to look the models up in the model
    /// list of the service, <c>null</c> (or leave it out) to decide the endpoint by the model of
    /// each request without looking models up, see <see cref="DashScopeChatClientOptions"/>.</param>
    /// <returns>An <see cref="IChatClient"/> that can be used to converse via the <see cref="IDashScopeClient"/>.</returns>
    public static IChatClient AsChatClient(
        this IDashScopeClient dashScopeClient,
        string modelId,
        DashScopeChatClientOptions? options = null)
        => new DashScopeChatClient(dashScopeClient, modelId, options);

    /// <summary>Gets an <see cref="IEmbeddingGenerator{String, Single}"/> for use with this <see cref="IDashScopeClient"/>.</summary>
    /// <param name="dashScopeClient">The client.</param>
    /// <param name="modelId">The model to use.</param>
    /// <param name="dimensions">The number of dimensions to generate in each embedding.</param>
    /// <param name="maxBatchSize">The most texts a request carries, more texts are split into several
    /// requests sent one after another. Defaults to <see cref="DashScopeTextEmbeddingGenerator.DefaultMaxBatchSize"/>,
    /// the smallest limit of the text embedding API.</param>
    /// <returns>An <see cref="IEmbeddingGenerator{String, Embedding}"/> that can be used to generate embeddings via the <see cref="IDashScopeClient"/>.</returns>
    public static IEmbeddingGenerator<string, Embedding<float>> AsEmbeddingGenerator(
        this IDashScopeClient dashScopeClient,
        string modelId,
        int? dimensions = null,
        int maxBatchSize = DashScopeTextEmbeddingGenerator.DefaultMaxBatchSize)
        => new DashScopeTextEmbeddingGenerator(dashScopeClient, modelId, dimensions, maxBatchSize);

    /// <summary>Gets an <see cref="ITextToSpeechClient"/> for use with this <see cref="IDashScopeClient"/>.</summary>
    /// <param name="dashScopeClient">The client.</param>
    /// <param name="modelId">The model, <see cref="TextToSpeechOptions.ModelId"/> overrides it when set.</param>
    /// <returns>An <see cref="ITextToSpeechClient"/> that synthesizes speech via the speech synthesizer websocket API of the <see cref="IDashScopeClient"/>, see <see cref="DashScopeTextToSpeechClient"/>.</returns>
    [Experimental("MEAI001")]
    public static ITextToSpeechClient AsTextToSpeechClient(this IDashScopeClient dashScopeClient, string modelId)
        => new DashScopeTextToSpeechClient(dashScopeClient, modelId);

    /// <summary>Gets an <see cref="ISpeechToTextClient"/> for use with this <see cref="IDashScopeClient"/>.</summary>
    /// <param name="dashScopeClient">The client.</param>
    /// <param name="modelId">The model, <see cref="SpeechToTextOptions.ModelId"/> overrides it when set.</param>
    /// <returns>An <see cref="ISpeechToTextClient"/> that transcribes speech via the real-time speech recognition websocket API of the <see cref="IDashScopeClient"/>, see <see cref="DashScopeSpeechToTextClient"/>.</returns>
    [Experimental("MEAI001")]
    public static ISpeechToTextClient AsSpeechToTextClient(this IDashScopeClient dashScopeClient, string modelId)
        => new DashScopeSpeechToTextClient(dashScopeClient, modelId);

    /// <summary>Gets an <see cref="IRealtimeClient"/> for use with this <see cref="IDashScopeClient"/>.</summary>
    /// <param name="dashScopeClient">The client.</param>
    /// <param name="modelId">The model, <see cref="RealtimeSessionOptions.Model"/> overrides it when set.</param>
    /// <returns>An <see cref="IRealtimeClient"/> that converses in real time via the omni realtime websocket API of the
    /// <see cref="IDashScopeClient"/>, see <see cref="DashScopeRealtimeClient"/>.</returns>
    [Experimental("MEAI001")]
    public static IRealtimeClient AsRealtimeClient(this IDashScopeClient dashScopeClient, string modelId)
        => new DashScopeRealtimeClient(dashScopeClient, modelId);

    /// <summary>Gets an <see cref="IImageGenerator"/> for use with this <see cref="IDashScopeClient"/>.</summary>
    /// <param name="dashScopeClient">The client.</param>
    /// <param name="modelId">The model, <see cref="ImageGenerationOptions.ModelId"/> overrides it when set.</param>
    /// <param name="options">The API to call, the polling of the tasks and the downloads, <c>null</c> (or
    /// leave it out) to pick the API by the model of each request and poll every 5 seconds, see
    /// <see cref="DashScopeImageGeneratorOptions"/>.</param>
    /// <returns>An <see cref="IImageGenerator"/> that generates and edits images via the image generation
    /// APIs of the <see cref="IDashScopeClient"/>, see <see cref="DashScopeImageGenerator"/>.</returns>
    [Experimental("MEAI001")]
    public static IImageGenerator AsImageGenerator(
        this IDashScopeClient dashScopeClient,
        string modelId,
        DashScopeImageGeneratorOptions? options = null)
        => new DashScopeImageGenerator(dashScopeClient, modelId, options);

    /// <summary>Gets an <see cref="IHostedFileClient"/> for use with this <see cref="IDashScopeClient"/>.</summary>
    /// <param name="dashScopeClient">The client.</param>
    /// <returns>An <see cref="IHostedFileClient"/> that uploads, downloads, lists and deletes the files of the account via the <see cref="IDashScopeClient"/>.</returns>
    [Experimental("MEAI001")]
    public static IHostedFileClient AsHostedFileClient(this IDashScopeClient dashScopeClient)
        => new DashScopeHostedFileClient(dashScopeClient);
}
