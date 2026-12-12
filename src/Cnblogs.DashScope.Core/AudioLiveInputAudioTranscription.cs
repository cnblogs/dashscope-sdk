namespace Cnblogs.DashScope.Core;

/// <summary>
/// The input audio transcription capability of a Qwen-Audio-Live session, the
/// <see cref="AudioLiveSession.InputAudioTranscription"/> of the session.created event.
/// </summary>
public class AudioLiveInputAudioTranscription
{
    /// <summary>
    /// The model that transcribes the input audio.
    /// </summary>
    public string? Model { get; set; }
}
