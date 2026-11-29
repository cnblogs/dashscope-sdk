namespace Cnblogs.DashScope.Core;

/// <summary>
/// One page of model import jobs, returned by
/// <see cref="IDashScopeClient.ListModelImportJobsAsync"/>.
/// </summary>
/// <param name="RequestId">The unique id of this request.</param>
/// <param name="Output">The page: the total number of matching jobs, the page index and the jobs.</param>
public record DashScopeModelImportJobList(string RequestId, DashScopeModelImportJobPage Output);
