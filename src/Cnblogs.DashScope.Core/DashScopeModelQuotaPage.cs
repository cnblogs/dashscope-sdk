namespace Cnblogs.DashScope.Core;

/// <summary>
/// One page of the model limits, the page data of a
/// <see cref="IDashScopeClient.ListModelLimitsAsync"/> response.
/// </summary>
/// <param name="Total">The number of models matching the filters.</param>
/// <param name="PageNo">The page index, starting from 1.</param>
/// <param name="PageSize">The page size of the request.</param>
/// <param name="Quotas">The quotas of the page, empty when nothing matches or the page is beyond the last one.</param>
public record DashScopeModelQuotaPage(int Total, int PageNo, int PageSize, List<DashScopeModelQuota> Quotas);
