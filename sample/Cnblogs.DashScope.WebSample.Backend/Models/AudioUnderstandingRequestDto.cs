namespace Cnblogs.DashScope.WebSample.Backend.Models;

// {
//   "model": "qwen3.8-omni-flash",
//   "question": "这段音频里说了什么？",
//   "audioUrl": "https://..."             (a publicly accessible audio url)
//   "audioBase64": "...", "audioFormat": "audio/wav"   (a local file instead)
// }
internal sealed record AudioUnderstandingRequestDto(
    string Model,
    string Question,
    string? AudioUrl = null,
    string? AudioBase64 = null,
    string? AudioFormat = null);
