namespace Cnblogs.DashScope.Core;

/// <summary>
/// The context snapshot a Qwen-Audio-Live session attaches to a delegated task, the
/// <see cref="AudioLiveServerEvent.Context"/> of a session.delegation.created event (and the
/// context of an entry of <see cref="AudioLiveServerEvent.Supplements"/>).
/// </summary>
public class AudioLiveDelegationContext
{
    /// <summary>
    /// The summary of the context.
    /// </summary>
    public string? Summary { get; set; }

    /// <summary>
    /// The messages of the context.
    /// </summary>
    public List<AudioLiveContextMessage>? Messages { get; set; }

    /// <summary>
    /// Whether the snapshot is incomplete.
    /// </summary>
    public bool? Incomplete { get; set; }

    /// <summary>
    /// Whether the snapshot was truncated.
    /// </summary>
    public bool? Truncated { get; set; }
}
