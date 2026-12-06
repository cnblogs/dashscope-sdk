namespace Cnblogs.DashScope.WebSample.Backend.Models;

// {
//   "model": "z-image-turbo",
//   "prompt": "一只坐着的橘黄色的猫，表情愉悦，活泼可爱，逼真准确。",
//   "negativePrompt": "低分辨率，低画质"?, "size": "512*512"?, "n": 1?, "seed": 233?,
//   "promptExtend": false?, "watermark": false?, "thinkingMode": false?
// }
// Every optional parameter is only sent when present: the supported set differs per model.
internal sealed record ImageGenerationRequestDto(
    string Model,
    string Prompt,
    string? NegativePrompt = null,
    string? Size = null,
    int? N = null,
    ulong? Seed = null,
    bool? PromptExtend = null,
    bool? Watermark = null,
    bool? ThinkingMode = null);
