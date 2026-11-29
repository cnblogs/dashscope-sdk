namespace Cnblogs.DashScope.Core;

/// <summary>
/// The page data of a <see cref="IDashScopeClient.GetFineTuneJobLogsAsync"/> response.
/// </summary>
/// <param name="Total">The total number of lines of the log.</param>
/// <param name="Logs">The lines read, fewer than requested when the log has no more lines.</param>
public record DashScopeFineTuneJobLogOutput(int Total, List<string> Logs);
