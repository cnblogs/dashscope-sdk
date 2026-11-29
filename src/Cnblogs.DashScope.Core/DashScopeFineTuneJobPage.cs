namespace Cnblogs.DashScope.Core;

/// <summary>
/// The page data of a <see cref="IDashScopeClient.ListFineTuneJobsAsync"/> response.
/// </summary>
/// <param name="PageNo">The page index, starting from 1.</param>
/// <param name="PageSize">The page size of the request.</param>
/// <param name="Total">The number of jobs matching the filter.</param>
/// <param name="Jobs">The jobs of the page, empty when nothing matches or the page is beyond the last one.</param>
public record DashScopeFineTuneJobPage(
    int PageNo,
    int PageSize,
    int Total,
    List<DashScopeFineTuneJobOutput> Jobs);
