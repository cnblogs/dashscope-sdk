namespace Cnblogs.DashScope.Core;

/// <summary>
/// One page of fine-tune jobs, returned by <see cref="IDashScopeClient.ListFineTuneJobsAsync"/>.
/// </summary>
/// <param name="RequestId">The unique id of this request.</param>
/// <param name="Output">The page: the total number of matching jobs, the page index and the jobs.</param>
public record DashScopeFineTuneJobList(string RequestId, DashScopeFineTuneJobPage Output);
