using System.Text.Json.Serialization;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// The page data of a <see cref="IDashScopeClient.ListModelImportJobsAsync"/> response.
/// </summary>
/// <param name="Total">The number of jobs matching the filter.</param>
/// <param name="PageNo">The page index, starting from 1.</param>
/// <param name="PageSize">The page size of the request.</param>
/// <param name="Jobs">The jobs of the page, empty when there is none or the page is beyond the last one.</param>
public record DashScopeModelImportJobPage(
    int Total,
    int PageNo,
    int PageSize,
    [property: JsonPropertyName("list")] List<DashScopeModelImportJobOutput> Jobs);
