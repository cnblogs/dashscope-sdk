namespace Cnblogs.DashScope.Core;

/// <summary>
/// A supplement a Qwen-Audio-Live session accepted for a delegated task - the answer to an
/// <see cref="AudioLiveSocketSession.AppendInstructionAsync"/> question. Documented to arrive
/// as an entry of the Supplements of a later session.delegation.created event, which handed the
/// task over again without one in the captures.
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
