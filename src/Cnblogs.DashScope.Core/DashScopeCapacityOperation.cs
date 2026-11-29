namespace Cnblogs.DashScope.Core;

/// <summary>
/// A capacity operation of a throughput reservation, returned by
/// <see cref="IDashScopeClient.GetCapacityOperationAsync"/> and by every route that starts one.
/// </summary>
/// <param name="RequestId">The unique id of this request.</param>
/// <param name="Output">The capacity operation.</param>
public record DashScopeCapacityOperation(string RequestId, DashScopeCapacityOperationOutput Output);
