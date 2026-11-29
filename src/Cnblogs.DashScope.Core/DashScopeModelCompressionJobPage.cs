namespace Cnblogs.DashScope.Core;

/// <summary>
/// The page data of a <see cref="IDashScopeClient.ListModelCompressionJobsAsync"/> response.
/// </summary>
/// <param name="Total">The number of jobs matching the filter.</param>
/// <param name="PageNo">The page index, starting from 1.</param>
/// <param name="PageSize">The page size of the request.</param>
/// <param name="Jobs">The jobs of the page, empty when nothing matches or the page is beyond the last one.</param>
public record DashScopeModelCompressionJobPage(
    int Total,
    int PageNo,
    int PageSize,
    List<DashScopeModelCompressionJobOutput> Jobs);
