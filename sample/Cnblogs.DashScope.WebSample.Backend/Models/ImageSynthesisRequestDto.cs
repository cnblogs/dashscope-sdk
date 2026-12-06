namespace Cnblogs.DashScope.WebSample.Backend.Models;

// {
//   "model": "qwen-image-3.0",
//   "prompt": "一只坐着的橘黄色的猫",
//   "size": "1024*1024"?, "n": 1?
// }
internal sealed record ImageSynthesisRequestDto(
    string Model,
    string Prompt,
    string? Size = null,
    int? N = null);
