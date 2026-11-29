namespace Cnblogs.DashScope.Core;

/// <summary>
/// Represents the request payload for updating a deployment via
/// <see cref="IDashScopeClient.UpdateDeploymentAsync"/>. The model unit deployments change their
/// rate limits with it, the DTU deployments change the model they serve.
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
}
