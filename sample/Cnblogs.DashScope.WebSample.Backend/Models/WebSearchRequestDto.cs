namespace Cnblogs.DashScope.WebSample.Backend.Models;

// {
//   "model": "qwen3.7-max",
//   "question": "今天杭州的天气怎么样？",
//   "strategy": "standard"?
// }
internal sealed record WebSearchRequestDto(string Model, string Question, string? Strategy = null);
