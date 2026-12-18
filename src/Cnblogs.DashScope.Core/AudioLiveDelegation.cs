namespace Cnblogs.DashScope.Core;

/// <summary>
/// How a Qwen-Audio-Live session executes the tasks the frontend model delegates: the
/// application executes them (client) and reports the progress and the result back through
/// <see cref="AudioLiveSocketSession.AppendThinkingAsync"/>,
/// <see cref="AudioLiveSocketSession.AppendInstructionAsync"/> and
/// <see cref="AudioLiveSocketSession.AppendCommentaryAsync"/>, or the backend Responses model
/// configured in <see cref="Responses"/> runs them (responses).
/// </summary>
public class AudioLiveDelegation
{
    /// <summary>
    /// The delegation mode: client or responses.
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// The configuration of the backend Responses model, required in the responses mode. The
    /// configuration is passed to the backend model as it is.
    /// </summary>
    public AudioLiveDelegationResponses? Responses { get; set; }

    /// <summary>
    /// Who handles a delegated task, backend in the responses mode. Undocumented. Server side
    /// only.
    /// </summary>
    public string? TaskControl { get; set; }
}
