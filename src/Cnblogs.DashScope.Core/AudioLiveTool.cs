namespace Cnblogs.DashScope.Core;

/// <summary>
/// A tool of a Qwen-Audio-Live session, an entry of the tools of the session configuration or
/// of the backend Responses model configuration. The frontend tools are executed by the
/// application, the model asks for one with a session.event event.
/// </summary>
/// <param name="Type">The type of the tool, function for a custom function.</param>
/// <param name="Name">The name of the function.</param>
/// <param name="Description">What the function does, the model picks the function by it.</param>
/// <param name="Parameters">The JSON schema of the arguments as an object, e.g.
/// <c>new { type = "object", properties = new { item = new { type = "string" } }, required = new[] { "item" } }</c>.
/// Unset when the function takes no arguments.</param>
public record AudioLiveTool(
    string? Type = null,
    string? Name = null,
    string? Description = null,
    object? Parameters = null);
