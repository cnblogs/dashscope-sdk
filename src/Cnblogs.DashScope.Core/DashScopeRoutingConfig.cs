namespace Cnblogs.DashScope.Core;

/// <summary>
/// The routing configuration of a model routing deployment (the <c>mr</c> plan), see
/// <see cref="DashScopeCreateDeploymentRequest.RoutingConfig"/> and
/// <see cref="DashScopeUpdateDeploymentRequest.RoutingConfig"/>.
/// </summary>
public class DashScopeRoutingConfig
{
    /// <summary>
    /// The routing model version, the
    /// <see cref="DashScopeRoutingModelVersion.RouteModelVersion"/>
    /// <see cref="IDashScopeClient.ListRoutingModelVersionsAsync"/> answers. The version the
    /// traffic is routed with; switching it switches the routing atomically.
    /// </summary>
    public string RouteModelVersion { get; set; } = string.Empty;

    /// <summary>
    /// The routing strategy: <c>EFFECT_FIRST</c> (quality before cost) or <c>COST_FIRST</c>
    /// (cost before quality).
    /// </summary>
    public string Strategy { get; set; } = string.Empty;

    /// <summary>
    /// The candidate models the traffic is routed between, at least one, the
    /// <see cref="DashScopeRoutingModelVersion.SupportedCandidateModelIds"/> of the routing
    /// model version. Duplicates are merged, the order carries no meaning.
    /// </summary>
    public List<string> CandidateModelIds { get; set; } = new();

    /// <summary>
    /// The models of the routing model version that went offline, answered by the deployment
    /// lookup only. Offline candidates are filtered out of the routing at call time.
    /// </summary>
    public List<string>? OfflineModelIds { get; set; }
}
