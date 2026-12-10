namespace Cnblogs.DashScope.Core;

/// <summary>
/// A timestamped segment of a transcription result file.
/// </summary>
/// <param name="BeginTime">Start timestamp of the segment, in milliseconds.</param>
/// <param name="EndTime">End timestamp of the segment, in milliseconds.</param>
/// <param name="Text">Text of the segment, plain text for file transcription models, or the
/// annotation result JSON-encoded as a string for qwen-audio-3.1-captioner.</param>
/// <param name="SpeakerId">The speaker index of the segment, null when the model does not
/// report one.</param>
public record SpeechTranscriptionSentence(
    int? BeginTime,
    int? EndTime,
    string? Text,
    int? SpeakerId = null);
