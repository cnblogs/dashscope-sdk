namespace Cnblogs.DashScope.WebSample.Backend.Models;

// {
//   "model": "qwen3.7-plus",
//   "videoUrl": "https://...mp4",   (a publicly accessible video url)
//   "question": "这段视频里发生了什么？",
//   "fps": 2,                        (optional: sample one frame every 1/fps seconds)
//   "maxFrames": 768                 (optional: cap the number of extracted frames)
// }
internal sealed record VideoUnderstandingRequestDto(
    string Model,
    string VideoUrl,
    string Question,
    int? Fps = null,
    int? MaxFrames = null);
