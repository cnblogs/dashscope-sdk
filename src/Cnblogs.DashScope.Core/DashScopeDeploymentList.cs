namespace Cnblogs.DashScope.Core;

/// <summary>
/// One page of deployments, returned by <see cref="IDashScopeClient.ListDeploymentsAsync"/>.
/// </summary>
/// <param name="RequestId">The unique id of this request.</param>
/// <param name="Output">The page: the total number of matching deployments, the page index and
/// the deployments.</param>
public record DashScopeDeploymentList(string RequestId, DashScopeDeploymentPage Output);
