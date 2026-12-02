namespace Cnblogs.DashScope.Core;

/// <summary>
/// Metadata of the websocket response.
/// </summary>
/// <param name="TaskId">TaskId of the task.</param>
/// <param name="Event">Event name.</param>
/// <param name="ErrorCode">Error code when <paramref name="Event"/> is task-failed.</param>
/// <param name="ErrorMessage">Error message when <paramref name="Event"/> is task-failed.</param>
/// <param name="Attributes">Optional attributes. The task-failed events of the speech synthesis tasks come without them, the value is null then.</param>
/// <param name="TaskUuid">Server side uuid of the task, returned in the task-started event of Sambert models and qwen-audio-asr-flash-streaming models. Not listed in the Bailian documentation yet.</param>
public record DashScopeWebSocketResponseHeader(
    string TaskId,
    string Event,
    string? ErrorCode,
    string? ErrorMessage,
    DashScopeWebSocketResponseHeaderAttributes? Attributes,
    string? TaskUuid = null);
