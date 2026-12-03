namespace Cnblogs.DashScope.AI;

/// <summary>
/// The options of <see cref="DashScopeImageGenerator" />.
/// </summary>
public record DashScopeImageGeneratorOptions
{
    /// <summary>
    /// The API to call for every request, <c>null</c> to pick it by the model of the request:
    /// the models with a synchronous API go there (see <see cref="DashScopeImageGenerationEndpoint.MultimodalGeneration" />),
    /// the other known models go to the asynchronous API that serves them, and an unknown model
    /// goes to the synchronous API, where the service rejects the models it does not serve.
    /// Set it when the generator picks wrong, e.g. for a model released after the version of this SDK.
    /// </summary>
    public DashScopeImageGenerationEndpoint? Endpoint { get; init; }

    /// <summary>
    /// How long to wait between two queries of a task. The service allows 20 queries per second,
    /// and an image takes seconds to minutes. Defaults to 5 seconds.
    /// </summary>
    public TimeSpan PollingInterval { get; init; } = TimeSpan.FromSeconds(5);

    /// <summary>
    /// How long to wait for a task to finish at most, <c>null</c> (the default) to wait as long as
    /// the cancellation token allows. A task that is still running when the time passes keeps
    /// running on the service, it is not cancelled.
    /// </summary>
    public TimeSpan? TaskTimeout { get; init; }

    /// <summary>
    /// The clock that times the waits between two queries of a task. Defaults to the system clock.
    /// </summary>
    public TimeProvider TimeProvider { get; init; } = TimeProvider.System;
}
