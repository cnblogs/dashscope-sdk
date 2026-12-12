namespace Cnblogs.DashScope.Core;

/// <summary>
/// One routing model version of the model routing service, answered by
/// <see cref="IDashScopeClient.ListRoutingModelVersionsAsync"/>.
/// </summary>
/// <param name="RouteModelVersion">The version, the value to submit as the
/// <see cref="DashScopeRoutingConfig.RouteModelVersion"/> of a create or an update.</param>
/// <param name="SupportedStrategies">The routing strategies the version serves:
/// <c>EFFECT_FIRST</c> (quality before cost) and <c>COST_FIRST</c> (cost before quality).</param>
/// <param name="SupportedCandidateModelIds">The candidate models the version serves and that are
/// online. A model of the list is not necessarily authorized to the workspace; unauthorized ones
/// are filtered out of the routing at call time.</param>
/// <param name="OfflineModelIds">The models of the version that went offline, empty when there
/// is none.</param>
public record DashScopeRoutingModelVersion(
    string RouteModelVersion,
    List<string> SupportedStrategies,
    List<string> SupportedCandidateModelIds,
    List<string> OfflineModelIds);
