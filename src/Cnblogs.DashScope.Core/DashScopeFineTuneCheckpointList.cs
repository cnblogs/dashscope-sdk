namespace Cnblogs.DashScope.Core;

/// <summary>
/// The checkpoints of a fine-tune job, returned by
/// <see cref="IDashScopeClient.ListFineTuneJobCheckpointsAsync"/>. Unlike the other fine-tune
/// responses the service answers the checkpoints as an array in <see cref="Output"/>.
/// </summary>
/// <param name="RequestId">The unique id of this request.</param>
/// <param name="Output">The checkpoints, ordered by step, the highest first.</param>
public record DashScopeFineTuneCheckpointList(string RequestId, List<DashScopeFineTuneCheckpoint> Output);
