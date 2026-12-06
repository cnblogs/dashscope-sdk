namespace Cnblogs.DashScope.WebSample.Backend.Models;

// {
//   "model": "qwen3.8-livetranslate-flash-realtime",
//   "sourceLanguage": null,        // null / "auto" = let the server detect the source language
//   "targetLanguage": "en",
//   "hotwords": { "博客园": "Cnblogs" }   // optional, source phrase -> fixed translation
// }
internal sealed record LiveTranslateRequestDto(
    string Model,
    string? SourceLanguage = null,
    string TargetLanguage = "en",
    Dictionary<string, string>? Hotwords = null);
