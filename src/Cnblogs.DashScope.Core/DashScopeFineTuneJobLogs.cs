namespace Cnblogs.DashScope.Core;

/// <summary>
/// The training log of a fine-tune job, returned by
/// <see cref="IDashScopeClient.GetFineTuneJobLogsAsync"/>.
/// </summary>
/// <param name="RequestId">The unique id of this request.</param>
/// <param name="Output">The lines read and the total number of lines the log holds.</param>
public record DashScopeFineTuneJobLogs(string RequestId, DashScopeFineTuneJobLogOutput Output);
