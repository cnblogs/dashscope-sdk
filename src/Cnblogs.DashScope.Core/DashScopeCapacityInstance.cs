namespace Cnblogs.DashScope.Core;

/// <summary>
/// A capacity instance of a throughput reservation, returned by
/// <see cref="IDashScopeClient.GetCapacityInstanceAsync"/>.
/// </summary>
/// <param name="RequestId">The unique id of this request.</param>
/// <param name="Output">The capacity instance.</param>
public record DashScopeCapacityInstance(string RequestId, DashScopeCapacityInstanceOutput Output);
