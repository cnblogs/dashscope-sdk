namespace Cnblogs.DashScope.Core;

/// <summary>
/// The transcript of one channel of a transcription task.
/// </summary>
/// <param name="ChannelId">The channel index of the transcript, starting from 0.</param>
/// <param name="ContentDurationInMilliseconds">The annotated duration of the channel, in milliseconds.</param>
/// <param name="Text">The transcript text of the channel. File transcription models answer with
/// plain text, qwen-audio-3.1-captioner answers with the annotation result JSON-encoded as a
/// string.</param>
/// <param name="Sentences">The timestamped segments of the channel.</param>
public record SpeechTranscriptionChannelTranscript(
    int? ChannelId,
    int? ContentDurationInMilliseconds,
    string? Text,
    List<SpeechTranscriptionSentence>? Sentences);
