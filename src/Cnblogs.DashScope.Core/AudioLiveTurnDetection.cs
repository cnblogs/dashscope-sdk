namespace Cnblogs.DashScope.Core;

/// <summary>
/// The turn detection configuration of a Qwen-Audio-Live session. The duplex type belongs to
/// qwen-audio-4.0-realtime-preview: the model handles the turns of a duplex conversation by
/// itself. The sessions of the server events carry a server_vad with its parameters instead.
/// </summary>
public class AudioLiveTurnDetection
{
    /// <summary>
    /// The type of turn detection: duplex for a duplex conversation with
    /// qwen-audio-4.0-realtime-preview, server_vad in the sessions of the server events.
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// The sensitivity of the server_vad. Server side only.
    /// </summary>
    public float? Threshold { get; set; }

    /// <summary>
    /// How much audio is kept before detected speech starts, in milliseconds. Server side only.
    /// </summary>
    public int? PrefixPaddingMs { get; set; }

    /// <summary>
    /// How long the silence lasts before the speech is considered finished, in milliseconds.
    /// Server side only.
    /// </summary>
    public int? SilenceDurationMs { get; set; }

    /// <summary>
    /// Whether a response is created when a turn ends. Server side only.
    /// </summary>
    public bool? CreateResponse { get; set; }

    /// <summary>
    /// Whether an ongoing response is interrupted when the user starts speaking again. Server
    /// side only.
    /// </summary>
    public bool? InterruptResponse { get; set; }
}
