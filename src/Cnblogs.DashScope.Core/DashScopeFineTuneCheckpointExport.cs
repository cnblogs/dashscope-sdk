namespace Cnblogs.DashScope.Core;

/// <summary>
/// The result of <see cref="IDashScopeClient.ExportFineTuneJobCheckpointAsync"/>.
/// </summary>
/// <param name="RequestId">The unique id of this request.</param>
/// <param name="Output">Whether the export request was accepted, retry when it is false.</param>
public record DashScopeFineTuneCheckpointExport(string RequestId, bool Output);
