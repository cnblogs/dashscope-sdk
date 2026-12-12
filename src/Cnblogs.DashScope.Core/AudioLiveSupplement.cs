namespace Cnblogs.DashScope.Core;

/// <summary>
/// A supplement a Qwen-Audio-Live session accepted for a delegated task - the answer to an
/// <see cref="AudioLiveSocketSession.AppendInstructionAsync"/> question arrives as an entry of
/// the Supplements of the next session.delegation.created event.
/// </summary>
public class AudioLiveSupplement
{
    /// <summary>
    /// The summary of the supplement.
    /// </summary>
    public string? Summary { get; set; }

    /// <summary>
    /// The context snapshot the supplement was accepted with.
    /// </summary>
    public AudioLiveDelegationContext? Context { get; set; }
}
