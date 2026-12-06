namespace Cnblogs.DashScope.WebSample.Backend.Models;

// {
//   "model": "qwen3.5-ocr",
//   "task": "text_recognition",      (optional: built-in ocr task, plain extraction when null)
//   "imageUrl": "https://..."        (a publicly accessible image url)
//   "imageBase64": "...", "imageFormat": "image/png"   (a local file instead, a data uri media type)
//   "enableRotate": false            (rotate the image before recognition when true)
// }
internal sealed record TextRecognitionRequestDto(
    string Model,
    string? Task = null,
    string? ImageUrl = null,
    string? ImageBase64 = null,
    string? ImageFormat = null,
    bool? EnableRotate = null);
