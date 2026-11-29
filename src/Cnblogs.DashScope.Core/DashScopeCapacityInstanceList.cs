namespace Cnblogs.DashScope.Core;

/// <summary>
/// One page of the capacity instances of a throughput reservation, returned by
/// <see cref="IDashScopeClient.ListCapacityInstancesAsync"/>.
/// </summary>
/// <param name="RequestId">The unique id of this request.</param>
/// <param name="Output">The page.</param>
public record DashScopeCapacityInstanceList(string RequestId, DashScopeCapacityInstancePage Output);
