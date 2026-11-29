namespace Cnblogs.DashScope.Core;

/// <summary>
/// A deployment, returned by <see cref="IDashScopeClient.CreateDeploymentAsync"/>,
/// <see cref="IDashScopeClient.GetDeploymentAsync"/> and every route that changes it.
/// </summary>
/// <param name="RequestId">The unique id of this request.</param>
/// <param name="Output">The deployment.</param>
public record DashScopeDeployment(string RequestId, DashScopeDeploymentOutput Output);
