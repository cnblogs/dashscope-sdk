namespace Cnblogs.DashScope.Core;

/// <summary>
/// The routing model versions, returned by
/// <see cref="IDashScopeClient.ListRoutingModelVersionsAsync"/>.
/// </summary>
/// <param name="RequestId">The unique id of this request.</param>
/// <param name="Output">The page: the total number of versions, the paging and the versions.</param>
public record DashScopeRoutingModelVersionList(string RequestId, DashScopeRoutingModelVersionPage Output);
