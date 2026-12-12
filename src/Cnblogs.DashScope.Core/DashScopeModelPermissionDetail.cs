namespace Cnblogs.DashScope.Core;

/// <summary>
/// The permissions of a model in a workspace, the <c>permissions</c> object of a
/// <see cref="IDashScopeClient.ListModelPermissionsAsync"/> row.
/// </summary>
/// <param name="Inference">Whether the workspace is authorized to call the model. The authorized
/// scope (<c>authorizationScope</c> of <see cref="IDashScopeClient.ListModelPermissionsAsync"/>
/// set to <c>AUTHORIZED</c>) only lists the models this is <c>true</c> for, in the authorizable
/// scope it is <c>false</c> (or null) for a model the workspace is not authorized for.</param>
/// <param name="FineTune">Whether the workspace is authorized to fine tune the model, null when it is not.</param>
/// <param name="Deploy">Whether the workspace is authorized to deploy the model, null when it is not.</param>
public record DashScopeModelPermissionDetail(bool? Inference, bool? FineTune, bool? Deploy);
