namespace Cnblogs.DashScope.Core;

/// <summary>
/// The page data of a <see cref="IDashScopeClient.ListDeploymentsAsync"/> response.
/// </summary>
/// <param name="PageNo">The page index, starting from 1.</param>
/// <param name="PageSize">The page size of the request.</param>
/// <param name="Total">The number of deployments matching the filter.</param>
/// <param name="Deployments">The deployments of the page, empty when there is none or the page
/// is beyond the last one.</param>
public record DashScopeDeploymentPage(
    int PageNo,
    int PageSize,
    long Total,
    List<DashScopeDeploymentOutput> Deployments);
