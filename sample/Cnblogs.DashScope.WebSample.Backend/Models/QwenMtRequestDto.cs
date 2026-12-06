namespace Cnblogs.DashScope.WebSample.Backend.Models;

// {
//   "model": "qwen-mt-flash",
//   "text": "机器学习正在改变世界。",
//   "sourceLang": "auto", "targetLang": "en",
//   "domains": "This is a tech blog."?,
//   "terms": [{ "source": "机器学习", "target": "machine learning" }]?
// }
internal sealed record QwenMtRequestDto(
    string Model,
    string Text,
    string SourceLang,
    string TargetLang,
    string? Domains = null,
    IReadOnlyList<Dictionary<string, string>>? Terms = null);
