namespace Cnblogs.DashScope.WebSample.Backend.Models;

// {
//   "mediaUrl": "https://.../cherry.wav", "mediaType": "audio" | "video", "audioFormat": "wav"?,
//   "sourceLang": "zh" | "", "targetLang": "en",
//   "audioOutput": false, "outputVoice": "Cherry"?
// }
internal sealed record MediaTranslationRequestDto(
    string MediaUrl,
    string MediaType,
    string? AudioFormat = null,
    string SourceLang = "",
    string TargetLang = "",
    bool AudioOutput = false,
    string? OutputVoice = null);
