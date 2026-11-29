namespace Cnblogs.DashScope.Core;

/// <summary>
/// One page of the model limits, returned by <see cref="IDashScopeClient.ListModelLimitsAsync"/>.
/// </summary>
/// <param name="RequestId">The unique id of this request.</param>
/// <param name="Output">The page: the total number of matching models, the page index and the quotas.</param>
public record DashScopeModelLimitList(string RequestId, DashScopeModelQuotaPage Output);
