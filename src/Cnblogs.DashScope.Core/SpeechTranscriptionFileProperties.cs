namespace Cnblogs.DashScope.Core;

/// <summary>
/// The properties of the source audio of a transcription task.
/// </summary>
/// <param name="AudioFormat">The audio encoding format, e.g. pcm_s16le.</param>
/// <param name="Channels">The channel indexes of the audio.</param>
/// <param name="OriginalSamplingRate">The sampling rate of the source audio, in Hz.</param>
/// <param name="OriginalDurationInMilliseconds">The duration of the source audio, in milliseconds.</param>
public record SpeechTranscriptionFileProperties(
    string? AudioFormat,
    List<int>? Channels,
    int? OriginalSamplingRate,
    int? OriginalDurationInMilliseconds);
