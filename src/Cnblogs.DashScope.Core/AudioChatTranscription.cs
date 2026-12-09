namespace Cnblogs.DashScope.Core;

/// <summary>
/// The input audio transcription configuration of an audio chat session (qwen-audio-3.x-realtime
/// models). Setting the language improves the recognition effect; the model detects the language
/// automatically when unset, and the hotwords still apply.
/// </summary>
/// <param name="Language">The language of the input audio, e.g. zh, en, ja.
/// qwen-audio-3.1-realtime-plus / flash only. Unset to detect automatically.</param>
/// <param name="Model">The transcription model. Server echo only, always fun-asr so far.</param>
/// <param name="Corpus">The instant hotword corpus of the transcription.</param>
public record AudioChatTranscription(
    string? Language = null,
    string? Model = null,
    AudioChatTranscriptionCorpus? Corpus = null);
