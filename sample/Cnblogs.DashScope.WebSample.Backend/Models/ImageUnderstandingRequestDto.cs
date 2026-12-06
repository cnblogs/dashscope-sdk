namespace Cnblogs.DashScope.WebSample.Backend.Models;

// {
//   "model": "qwen3.7-plus",
//   "question": "这张图片里有什么？",
//   "imageUrl": "https://..."                        (a publicly accessible image url)
//   "imageBase64": "...", "imageFormat": "image/jpeg"  (a local file instead, a data uri media type)
//   "enableThinking": true
// }
internal sealed record ImageUnderstandingRequestDto(
    string Model,
    string Question,
    string? ImageUrl = null,
    string? ImageBase64 = null,
    string? ImageFormat = null,
    bool? EnableThinking = null);
