namespace Cnblogs.DashScope.WebSample.Backend.Models;

// {
//   "model": "qwen-image-3.0",
//   "prompt": "把天空和太阳改成夜晚的星空和月亮",
//   "images": ["data:image/jpeg;base64,...", "https://..."],
//   "size": "1024*1024"?, "n": 1?
// }
// The images are public urls or base64 data uris; the size vocabulary differs per model
// (W*H, "auto", "1K"/"2K").
internal sealed record ImageEditingRequestDto(
    string Model,
    string Prompt,
    IReadOnlyList<string> Images,
    string? Size = null,
    int? N = null);
