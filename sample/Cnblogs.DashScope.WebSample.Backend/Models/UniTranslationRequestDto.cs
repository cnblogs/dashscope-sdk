namespace Cnblogs.DashScope.WebSample.Backend.Models;

// {
//   "sourceTexts": ["机器学习正在改变世界。"]?, "fileUrl": "https://..."?,
//   "sourceLang": "zh"?, "targetLang": "en",
//   "domainHint": "These sentences are from ...".?,
//   "formatHint": "image"?,
//   "glossary": [{ "source": "机器学习", "target": "ML" }]?,
//   "imageSegment": false?
// }
internal sealed record UniTranslationRequestDto(
    IReadOnlyList<string>? SourceTexts = null,
    string? FileUrl = null,
    string? SourceLang = null,
    string TargetLang = "",
    string? DomainHint = null,
    string? FormatHint = null,
    IReadOnlyList<Dictionary<string, string>>? Glossary = null,
    bool? ImageSegment = null);
