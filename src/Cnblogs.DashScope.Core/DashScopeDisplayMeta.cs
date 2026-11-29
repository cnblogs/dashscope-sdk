namespace Cnblogs.DashScope.Core;

/// <summary>
/// A name and a description as the console shows them, see
/// <see cref="DashScopeDeploymentTemplate.DisplayMeta"/>.
/// </summary>
/// <param name="Name">The name.</param>
/// <param name="Desc">The description.</param>
public record DashScopeDisplayMeta(string? Name, string? Desc);
