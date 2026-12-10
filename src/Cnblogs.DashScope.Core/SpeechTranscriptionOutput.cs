using System.Text.Json.Serialization;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// Output for a speech transcription task.
/// </summary>
/// <param name="Result">The result of the task. qwen3-asr-flash-filetrans.</param>
/// <param name="Results">The per-file results of the task. Paraformer file transcription models.</param>
/// <param name="FileUrl">The url of the transcribed file, reported flat for single file tasks.
/// qwen-audio-3.1-captioner, duplicated by qwen-audio-3.x-asr-flash-filetrans.</param>
/// <param name="SubTaskStatus">The status of the file subtask, reported flat for single file
/// tasks. qwen-audio-3.1-captioner, duplicated by qwen-audio-3.x-asr-flash-filetrans.</param>
/// <param name="TranscriptionUrl">The url of the transcription result file (JSON), valid for
/// 24 hours, reported flat for single file tasks. qwen-audio-3.1-captioner, duplicated by
/// qwen-audio-3.x-asr-flash-filetrans.</param>
public record SpeechTranscriptionOutput(
    SpeechTranscriptionResult? Result,
    List<SpeechTranscriptionFileResult>? Results = null,
    string? FileUrl = null,
    [property: JsonPropertyName("subtask_status")] string? SubTaskStatus = null,
    string? TranscriptionUrl = null) : DashScopeTaskOutput;
