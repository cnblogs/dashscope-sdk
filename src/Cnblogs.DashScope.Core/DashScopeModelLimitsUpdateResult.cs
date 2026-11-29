namespace Cnblogs.DashScope.Core;

/// <summary>
/// The result of <see cref="IDashScopeClient.UpdateModelLimitsAsync"/>, the update itself has no
/// payload, query the new limits with <see cref="IDashScopeClient.ListModelLimitsAsync"/>.
/// </summary>
/// <param name="RequestId">The unique id of this request.</param>
public record DashScopeModelLimitsUpdateResult(string RequestId);
