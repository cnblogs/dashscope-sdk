namespace Cnblogs.DashScope.WebSample.Models;

// { "model": "qwen-plus", "text": "..." }
internal sealed record TokenizationRequestDto(string Model, string Text);
