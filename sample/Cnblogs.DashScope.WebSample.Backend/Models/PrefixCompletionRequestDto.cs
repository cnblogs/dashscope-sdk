namespace Cnblogs.DashScope.WebSample.Backend.Models;

// {
//   "model": "qwen3.7-max",
//   "prompt": "请补全这个 C# 函数…",
//   "prefix": "public int Fibonacci(int n)",
//   "temperature": 0.7?
// }
internal sealed record PrefixCompletionRequestDto(
    string Model,
    string Prompt,
    string Prefix,
    float? Temperature = null);
