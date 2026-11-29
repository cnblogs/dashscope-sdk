namespace Cnblogs.DashScope.Core;

/// <summary>
/// One page of the model permissions, returned by
/// <see cref="IDashScopeClient.ListModelPermissionsAsync"/>.
/// </summary>
/// <param name="RequestId">The unique id of this request.</param>
/// <param name="Output">The page: the total number of matching models, the page index and the authorizations.</param>
public record DashScopeModelPermissionList(string RequestId, DashScopeModelPermissionPage Output);
