using System.Text.Json.Serialization;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// The model thought output.
/// </summary>
/// <param name="Thought">The thought content of the model.</param>
/// <param name="ActionType">Type of the action. e.g. <c>agentRag</c>, <c>reasoning</c>.</param>
/// <param name="ActionName">The name of the action.</param>
/// <param name="Action">The action been executed.</param>
/// <param name="ActionInputStream">The streaming result of action input.</param>
/// <param name="ActionInput">The input of the action.</param>
/// <param name="Observation">Lookup or plugin output.</param>
/// <param name="Response">Reasoning output when using DeepSeek-R1.</param>
/// <param name="Arguments">Arguments of the action.</param>
/// <param name="ReasoningContent">Reasoning content of the deep thinking model used by a workflow application, agent
/// applications answer it in <see cref="Thought"/> instead. Its wire name is camelCase, unlike the other members.</param>
/// <remarks>
/// As of 2026-11 the service answered the reasoning content of workflow applications inside the JSON of
/// <see cref="Response"/> (<c>full_thoughts</c> mode) or <see cref="ApplicationWorkflowMessage.Message"/>
/// (<c>message_format_plus</c> mode) rather than in <see cref="ReasoningContent"/>, so this member is usually <c>null</c>.
/// </remarks>
public record ApplicationOutputThought(
    string? Thought,
    string? ActionType,
    string? ActionName,
    string? Action,
    string? ActionInputStream,
    string? ActionInput,
    string? Observation,
    string? Response,
    string? Arguments,
    [property: JsonPropertyName("reasoningContent")] string? ReasoningContent = null);
