namespace Cnblogs.DashScope.Core;

/// <summary>
/// One page of model compression jobs, returned by
/// <see cref="IDashScopeClient.ListModelCompressionJobsAsync"/>.
/// </summary>
/// <param name="RequestId">The unique id of this request.</param>
/// <param name="Output">The page: the total number of matching jobs, the page index and the jobs.</param>
public record DashScopeModelCompressionJobList(
    string RequestId,
    DashScopeModelCompressionJobPage Output);
