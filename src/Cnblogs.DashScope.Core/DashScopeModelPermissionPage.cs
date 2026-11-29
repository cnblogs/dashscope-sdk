namespace Cnblogs.DashScope.Core;

/// <summary>
/// One page of the model permissions, the page data of a
/// <see cref="IDashScopeClient.ListModelPermissionsAsync"/> response.
/// </summary>
/// <param name="Total">The number of models matching the filters.</param>
/// <param name="PageNo">The page index, starting from 1.</param>
/// <param name="PageSize">The page size of the request.</param>
/// <param name="Permissions">The models of the page, empty when nothing matches.</param>
public record DashScopeModelPermissionPage(
    int Total,
    int PageNo,
    int PageSize,
    List<DashScopeModelPermission> Permissions);
