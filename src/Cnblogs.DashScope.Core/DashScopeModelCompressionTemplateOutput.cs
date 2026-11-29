namespace Cnblogs.DashScope.Core;

/// <summary>
/// The page data of a <see cref="IDashScopeClient.ListModelCompressionTemplatesAsync"/> response.
/// </summary>
/// <param name="BaseModels">The base models whose full parameter tuned models can be compressed.</param>
/// <param name="CustomModels">The custom models of the workspace that can be compressed, empty
/// while the workspace holds none and when the request carries no workspace header.</param>
public record DashScopeModelCompressionTemplateOutput(
    List<string> BaseModels,
    List<DashScopeCompressibleModel> CustomModels);
