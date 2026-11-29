namespace Cnblogs.DashScope.Core;

/// <summary>
/// A service site (region group) a deployment template is available in, see
/// <see cref="DashScopeDeploymentTemplate.SupportedServiceSites"/>.
/// </summary>
/// <param name="Code">The code of the site, e.g. <c>asia-pacific-china</c>.</param>
/// <param name="Name">The name of the site.</param>
public record DashScopeServiceSite(string? Code, string? Name);
