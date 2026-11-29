namespace Cnblogs.DashScope.Core;

/// <summary>
/// A compression template: the combination of a model architecture, a precision and the model
/// units the compressed model can be deployed with.
/// </summary>
/// <param name="TemplateId">The id of the template, pass it to
/// <see cref="IDashScopeClient.CreateModelCompressionJobAsync"/>.</param>
/// <param name="TemplateName">The name of the template.</param>
/// <param name="Description">The description of the template.</param>
/// <param name="CompressType">The compression type, <c>quantization</c>.</param>
/// <param name="HyperParameters">The adjustable hyper parameters of the template, empty when
/// there are none.</param>
public record DashScopeCompressionTemplate(
    string TemplateId,
    string? TemplateName,
    string? Description,
    string? CompressType,
    List<DashScopeCompressionHyperParameter>? HyperParameters);
