namespace Cnblogs.DashScope.WebSample.Backend.Models;

// {
//   "model": "qwen3.8-omni-flash",
//   "question": "图片里有什么？",
//   "imageUrl": "https://..."                          (a publicly accessible image url)    or
//   "imageBase64": "...", "imageFormat": "image/jpeg", (a local image file instead)
//   "audioUrl": "https://..."                          (a publicly accessible audio url)    or
//   "audioBase64": "...", "audioFormat": "audio/wav",  (a local audio file instead)
//   "enableThinking": true?
// }
internal sealed record OmniUnderstandingRequestDto(
    string Model,
    string Question,
    string? ImageUrl = null,
    string? ImageBase64 = null,
    string? ImageFormat = null,
    string? AudioUrl = null,
    string? AudioBase64 = null,
    string? AudioFormat = null,
    bool? EnableThinking = null);
