namespace Cnblogs.DashScope.Core;

/// <summary>
/// The configuration of the backend Responses model of a Qwen-Audio-Live session in the
/// responses delegation mode, e.g. qwen4-max. With an api key of another workspace than the
/// one of the session this mode needs the X-DashScope-WorkSpace header on the handshake, which
/// the SDK sends outside a browser: without the header every delegated task fails with an
/// InternalError (the inner delegation.completed event arrives with a failed status), so a
/// WebAssembly app needs an api key created in the workspace of the session for this mode.
/// </summary>
public class AudioLiveDelegationResponses
{
    /// <summary>
    /// The Responses model that processes the delegated tasks, e.g. qwen4-max.
    /// </summary>
    public string? Model { get; set; }

    /// <summary>
    /// The instructions of the backend model. When unset Bailian provides no built in backend
    /// prompt.
    /// </summary>
    public string? Instructions { get; set; }

    /// <summary>
    /// The tools declared for the backend model, e.g. the function tools of the Responses API.
    /// </summary>
    public List<AudioLiveTool>? Tools { get; set; }
}
