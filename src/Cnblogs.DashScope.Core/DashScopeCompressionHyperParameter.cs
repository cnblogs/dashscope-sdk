using System.Text.Json.Serialization;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// An adjustable hyper parameter of a compression template, see
/// <see cref="DashScopeCompressionTemplate.HyperParameters"/>.
/// </summary>
/// <param name="Name">The name of the parameter, the key of the override.</param>
/// <param name="Type">The type of the value: <c>number</c> (with <paramref name="DataRange"/> and
/// <paramref name="Step"/>), <c>string</c> or <c>select</c> (both with
/// <paramref name="SupportValues"/>; the calibration input of the NVFP4 template was answered as
/// a select).</param>
/// <param name="DisplayName">The display name of the parameter.</param>
/// <param name="Description">The description of the parameter.</param>
/// <param name="DefaultValue">The default value of the parameter, as text. Its wire name is
/// camelCase unlike every other member.</param>
/// <param name="RecommendValue">The recommended value of the parameter, as text.</param>
/// <param name="Required">Whether the parameter has to be passed.</param>
/// <param name="SupportValues">The accepted values of a string parameter.</param>
/// <param name="DataRange">The range of a number parameter, the lower and the upper bound as text.</param>
/// <param name="Step">The step of a number parameter.</param>
public record DashScopeCompressionHyperParameter(
    string Name,
    string? Type,
    string? DisplayName,
    string? Description,
    [property: JsonPropertyName("defaultValue")] string? DefaultValue,
    string? RecommendValue,
    bool? Required,
    List<string>? SupportValues,
    List<string>? DataRange,
    int? Step);
