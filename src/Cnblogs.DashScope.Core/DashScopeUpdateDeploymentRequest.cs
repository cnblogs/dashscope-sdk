namespace Cnblogs.DashScope.Core;

/// <summary>
/// Represents the request payload for updating a deployment via
/// <see cref="IDashScopeClient.UpdateDeploymentAsync"/>. The model unit deployments change their
/// rate limits with it, the DTU deployments change the model they serve, the model routing
/// deployments replace their routing configuration.
/// </summary>
public class DashScopeUpdateDeploymentRequest
{
    /// <summary>
    /// The new limit of requests a minute, for the model unit deployments. At least one of the
    /// limits is required.
    /// </summary>
    public long? RpmLimit { get; set; }

    /// <summary>
    /// The new limit of tokens a minute, for the model unit deployments.
    /// </summary>
    public long? TpmLimit { get; set; }

    /// <summary>
    /// The fine-tuned model a DTU deployment switches to, for the DTU deployments. It has to be
    /// tuned from the same base model and version as the current one.
    /// </summary>
    public string? NewModelName { get; set; }

    /// <summary>
    /// The routing configuration a model routing deployment (the <c>mr</c> plan) switches to,
    /// required by it. It replaces the saved one as a whole: all three members are required, the
    /// deployment has to run, and the name cannot be changed along.
    /// </summary>
    public DashScopeRoutingConfig? RoutingConfig { get; set; }
}
