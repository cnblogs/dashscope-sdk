namespace Cnblogs.DashScope.Core;

/// <summary>
/// The authorization of one model in a workspace, one row of a
/// <see cref="IDashScopeClient.ListModelPermissionsAsync"/> page.
/// </summary>
/// <param name="Model">The model id.</param>
/// <param name="Name">The display name of the model, e.g. <c>Qwen-Plus</c>.</param>
/// <param name="Permissions">The permissions of the workspace for the model.</param>
public record DashScopeModelPermission(
    string Model,
    string Name,
    DashScopeModelPermissionDetail Permissions);
