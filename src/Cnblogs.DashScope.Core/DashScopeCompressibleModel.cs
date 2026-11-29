namespace Cnblogs.DashScope.Core;

/// <summary>
/// A custom model that can be compressed, with the compression templates it supports. The
/// documentation lists full parameter tuned models only, the live API listed a LoRA model as well.
/// </summary>
/// <param name="Model">The id of the custom model, pass it as the model of a compression job.</param>
/// <param name="ModelName">The display name of the model. When the list is filtered by the id of
/// the model itself, the service answers the id instead of the display name.</param>
/// <param name="BaseModel">The id of the base model, the templates are the ones of it.</param>
/// <param name="Templates">The compression templates of the model.</param>
public record DashScopeCompressibleModel(
    string Model,
    string? ModelName,
    string? BaseModel,
    List<DashScopeCompressionTemplate> Templates);
