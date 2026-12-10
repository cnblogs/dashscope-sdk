namespace Cnblogs.DashScope.Core;

/// <summary>
/// The content of the transcription result file downloaded from
/// <see cref="SpeechTranscriptionResult.TranscriptionUrl"/> (the per-file results of
/// <see cref="SpeechTranscriptionFileResult"/> carry their own urls), deserialize the JSON with
/// <see cref="DashScopeDefaults.SerializationOptions"/>. Shared by the models on the file
/// transcription endpoint, <see cref="AudioFiles"/> is only present when the audio separation
/// of qwen-audio-3.1-captioner ran.
/// </summary>
/// <param name="FileUrl">The url of the transcribed file.</param>
/// <param name="Properties">The properties of the source audio.</param>
/// <param name="Transcripts">The per-channel results, each element stands for one channel.</param>
/// <param name="AudioFiles">The download urls of the separated tracks, one url for a multi
/// channel wav file holding every stem. Only present when the audio separation of
/// qwen-audio-3.1-captioner ran.</param>
/// <param name="Usage">The token usage of the task.</param>
public record SpeechTranscriptionResultFile(
    string? FileUrl,
    SpeechTranscriptionFileProperties? Properties,
    List<SpeechTranscriptionChannelTranscript>? Transcripts,
    List<string>? AudioFiles,
    SpeechTranscriptionUsage? Usage);
