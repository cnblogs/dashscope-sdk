namespace Cnblogs.DashScope.Core.Internals;

/// <summary>
/// The wire shape of the model permissions update request body.
/// </summary>
internal record UpdateModelPermissionsRequest(
    IReadOnlyList<DashScopeUpdateModelPermission>? Models,
    string? AccessAllEntities);
