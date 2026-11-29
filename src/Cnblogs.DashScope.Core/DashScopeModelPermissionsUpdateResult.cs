namespace Cnblogs.DashScope.Core;

/// <summary>
/// The result of <see cref="IDashScopeClient.UpdateModelPermissionsAsync"/>, the update itself
/// has no payload, query <see cref="IDashScopeClient.ListModelPermissionsAsync"/> for the new
/// authorizations.
/// </summary>
/// <param name="RequestId">The unique id of this request.</param>
public record DashScopeModelPermissionsUpdateResult(string RequestId);
