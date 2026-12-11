using System.Text.Json.Serialization;
using Cnblogs.DashScope.Core.Internals;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// Available formats for <see cref="IStructuredOutputParameter"/>.<see cref="IStructuredOutputParameter.ResponseFormat"/>
/// </summary>
[JsonConverter(typeof(DashScopeResponseFormatJsonConverter))]
public record DashScopeResponseFormat(
    string Type,
    [property: JsonPropertyName("json_schema")] DashScopeJsonSchema? Schema = null)
{
    /// <summary>
    /// Output should be text.
    /// </summary>
    public static readonly DashScopeResponseFormat Text = new("text");

    /// <summary>
    /// Output should be valid JSON object.
    /// </summary>
    public static readonly DashScopeResponseFormat JsonObject = new("json_object");

    /// <summary>
    /// Output should be valid JSON object.
    /// </summary>
    [Obsolete("Prefer using JsonObject instead.")]
    public static readonly DashScopeResponseFormat Json = JsonObject;

    /// <summary>
    /// The generated image is returned as a temporary signed url in
    /// <c>output.choices[].message.content[].image</c>, this is the default of the qwen-image sync calls.
    /// </summary>
    public static readonly DashScopeResponseFormat Url = new("url");

    /// <summary>
    /// The generated image is returned as a base64 data url in
    /// <c>output.choices[].message.content[].image</c>, e.g. <c>data:image/png;base64,...</c>.
    /// Only the sync calls of the qwen-image models read this value, async tasks fail with
    /// <c>InvalidParameter</c> when it is set.
    /// </summary>
    public static readonly DashScopeResponseFormat B64Json = new("b64_json");

    /// <summary>
    /// Output should be valid JSON that strictly follows the given schema.
    /// </summary>
    /// <param name="schema">The schema to follow.</param>
    /// <returns>A <see cref="DashScopeResponseFormat"/> with type <c>json_schema</c>.</returns>
    public static DashScopeResponseFormat JsonSchema(DashScopeJsonSchema schema) => new("json_schema", schema);
}
