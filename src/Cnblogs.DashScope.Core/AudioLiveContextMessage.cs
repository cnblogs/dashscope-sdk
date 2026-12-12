namespace Cnblogs.DashScope.Core;

/// <summary>
/// A message of the context snapshot of a delegated task, an entry of
/// <see cref="AudioLiveDelegationContext.Messages"/>.
/// </summary>
public class AudioLiveContextMessage
{
    /// <summary>
    /// The index of the message within the context.
    /// </summary>
    public int? Seq { get; set; }

    /// <summary>
    /// The id of the message item.
    /// </summary>
    public string? ItemId { get; set; }

    /// <summary>
    /// The role of the sender of the message.
    /// </summary>
    public string? Role { get; set; }

    /// <summary>
    /// The source of the message.
    /// </summary>
    public string? Source { get; set; }

    /// <summary>
    /// Where the audio of the message starts on the session timeline, in milliseconds.
    /// </summary>
    public int? AudioStartMs { get; set; }

    /// <summary>
    /// Where the audio of the message ends on the session timeline, in milliseconds.
    /// </summary>
    public int? AudioEndMs { get; set; }

    /// <summary>
    /// The playback state of the audio.
    /// </summary>
    public string? Playback { get; set; }

    /// <summary>
    /// The text of the message.
    /// </summary>
    public string? Content { get; set; }
}
