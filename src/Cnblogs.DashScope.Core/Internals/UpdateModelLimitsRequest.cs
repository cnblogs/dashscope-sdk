namespace Cnblogs.DashScope.Core.Internals;

/// <summary>
/// The wire shape of the model limits update request body.
/// </summary>
internal record UpdateModelLimitsRequest(IReadOnlyList<DashScopeUpdateModelLimit> Models);
