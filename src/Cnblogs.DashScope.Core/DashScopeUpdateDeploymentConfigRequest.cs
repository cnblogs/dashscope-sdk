namespace Cnblogs.DashScope.Core;

/// <summary>
/// Represents the request payload for changing the rate limits of a deployment via
/// <see cref="IDashScopeClient.UpdateDeploymentConfigAsync"/>. The documentation reserves the
/// route for the DTU deployments, a running model unit deployment accepted it too. Both limits
/// are required, from 1 to 2147483647.
/// </summary>
public class DashScopeUpdateDeploymentConfigRequest
{
    /// <summary>
    /// The new limit of requests a minute. Pass one of this and
    /// <see cref="RpmLimit"/>.
    /// </summary>
    public long? QpmLimit { get; set; }

    /// <summary>
    /// The new limit of requests a minute, an alias of <see cref="QpmLimit"/>.
    /// </summary>
    public long? RpmLimit { get; set; }

    /// <summary>
    /// The new limit of tokens a minute.
    /// </summary>
    public long? TpmLimit { get; set; }
}
