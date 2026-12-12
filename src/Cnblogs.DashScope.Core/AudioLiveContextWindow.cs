namespace Cnblogs.DashScope.Core;

/// <summary>
/// The context window usage of a Qwen-Audio-Live session, the ContextWindow of a
/// session.usage.updated event.
/// </summary>
public class AudioLiveContextWindow
{
    /// <summary>
    /// The token usage divided by the context limit, possibly lagging behind.
    /// </summary>
    public double? UsageRatio { get; set; }
}
