namespace Cnblogs.DashScope.Core;

/// <summary>
/// The page data of a <see cref="IDashScopeClient.ListRoutingModelVersionsAsync"/> response. The
/// server filters the servable versions before it pages them: a page beyond the last one answers
/// an empty <see cref="RouteModelVersions"/> and keeps the <see cref="Total"/>.
/// </summary>
/// <param name="PageNo">The page index, starting from 1.</param>
/// <param name="PageSize">The page size of the request.</param>
/// <param name="Total">The number of routing model versions matching the filter.</param>
/// <param name="TotalPage">The number of pages of the total.</param>
/// <param name="RouteModelVersions">The routing model versions of the page.</param>
public record DashScopeRoutingModelVersionPage(
    int PageNo,
    int PageSize,
    long Total,
    int TotalPage,
    List<DashScopeRoutingModelVersion> RouteModelVersions);
