namespace Cnblogs.DashScope.WebSample.Backend.Models;

// { "model": "qwen-plus", "text": "..." }
internal sealed record TokenizationRequestDto(string Model, string Text);
