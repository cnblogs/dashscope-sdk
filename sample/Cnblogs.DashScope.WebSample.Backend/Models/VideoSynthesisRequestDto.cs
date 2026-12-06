namespace Cnblogs.DashScope.WebSample.Backend.Models;

// {
//   "model": "wan3.0-video",
//   "prompt": "一只猫在草地上奔跑",
//   "imageUrl": "https://..."?,        (a first frame makes the task image-to-video)
//   "resolution": "480P"?, "ratio": "16:9"?, "duration": 5?   (what each model accepts, the page knows)
// }
internal sealed record VideoSynthesisRequestDto(
    string Model,
    string Prompt,
    string? ImageUrl = null,
    string? Resolution = null,
    string? Ratio = null,
    int? Duration = null);
