namespace Cnblogs.DashScope.Core;

/// <summary>
/// The instant hotword corpus of the input audio transcription: the hotwords take effect
/// immediately without training the model. Sending a new corpus overwrites the previous one
/// entirely; an empty vocabulary clears the corpus. qwen-audio-3.x-realtime models.
/// </summary>
public class AudioChatTranscriptionCorpus
{
    /// <summary>
    /// The hotwords, the word as the key and its integer weight as the value. Normal hotwords
    /// weigh 1 - 5, a higher weight makes the transcription lean towards the word; a weight of
    /// 50 marks a super hotword, at most 50 of them. At most 2000 hotwords per update. The server
    /// rejects other weights and larger vocabularies with an error event.
    /// </summary>
    public Dictionary<string, int>? Vocabulary { get; set; }
}
