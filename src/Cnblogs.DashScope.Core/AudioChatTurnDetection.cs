namespace Cnblogs.DashScope.Core;

/// <summary>
/// The turn detection configuration of an audio chat session. A non-null value enables the
/// automatic turn detection: <c>server_vad</c> (acoustic only), <c>smart_turn</c> (acoustic
/// plus semantic, meaningless sounds such as "um" do not trigger a turn) or
/// <c>smart_turn_v2</c> (smart_turn plus a better understanding of the dialogue context, less
/// false replies and interruptions from other speakers, recommended); a null
/// <see cref="AudioChatSession.TurnDetection"/> switches to the push-to-talk mode. The smart_turn
/// and smart_turn_v2 modes end a turn only on the audio arriving after the speech, see
/// <see cref="AudioChatSocketSession.AppendAudioAsync(ReadOnlyMemory{byte}, CancellationToken)"/>.
/// </summary>
public class AudioChatTurnDetection
{
    /// <summary>
    /// Stands for leaving the turn_detection member out of the session.update event, the default
    /// of <see cref="AudioChatSession.TurnDetection"/>: the server keeps the turn detection it
    /// applies by itself (server_vad). Recognized by reference, do not modify it.
    /// </summary>
    public static readonly AudioChatTurnDetection Omit = new();

    /// <summary>
    /// The type of the turn detection: server_vad (default), smart_turn, or smart_turn_v2
    /// (recommended for the multi-speaker scenarios).
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// The sensitivity of the VAD, range [-1.0, 1.0], defaults to 0.5. Lower values are more
    /// sensitive. Applies to server_vad, smart_turn and smart_turn_v2.
    /// </summary>
    public float? Threshold { get; set; }

    /// <summary>
    /// The minimal silence (milliseconds) after speech before the turn ends, range [200, 6000],
    /// defaults to 800. server_vad only.
    /// </summary>
    public int? SilenceDurationMs { get; set; }

    /// <summary>
    /// The urls of the pre-recorded audio of the target speaker (16kHz pcm or wav, at most 5),
    /// used for speaker enhancement: the model locks onto the target speaker and ignores other
    /// voices. smart_turn / smart_turn_v2 only, and only the first session.update takes effect.
    /// </summary>
    public List<string>? VoiceprintAudioUrls { get; set; }
}
