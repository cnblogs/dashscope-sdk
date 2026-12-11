namespace Cnblogs.DashScope.Core;

/// <summary>
/// Parameters for structured output.
/// </summary>
public interface IStructuredOutputParameter
{
    /// <summary>
    /// The format of response message, must be <c>text</c>, <c>json_object</c> or <c>json_schema</c>.
    /// The sync calls of the qwen-image models also read <c>url</c> and <c>b64_json</c>.
    /// </summary>
    /// <remarks>
    /// This property is not ResultFormat(which is 'message' or 'text'). Be sure not to confuse them.
    /// </remarks>
    /// <example>
    /// Set response format to <c>json_object</c>.
    /// <code>
    ///     parameter.ResponseFormat = DashScopeResponseFormat.JsonObject;
    /// </code>
    /// Or use <c>json_schema</c> for strict structured output.
    /// <code>
    ///     parameter.ResponseFormat = DashScopeResponseFormat.JsonSchema(new DashScopeJsonSchema("answer", schema, Strict: true));
    /// </code>
    /// Ask the qwen-image sync calls to return the generated image as a base64 data url instead
    /// of a temporary signed url.
    /// <code>
    ///     parameter.ResponseFormat = DashScopeResponseFormat.B64Json;
    /// </code>
    /// </example>
    DashScopeResponseFormat? ResponseFormat { get; set; }
}
