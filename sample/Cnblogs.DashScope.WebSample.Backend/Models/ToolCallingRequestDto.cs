namespace Cnblogs.DashScope.WebSample.Backend.Models;

// {
//   "model": "qwen3.7-max",
//   "question": "杭州今天天气怎么样？",
//   "tools": ["weather", "calculate", "time"]
// }
internal sealed record ToolCallingRequestDto(
    string Model,
    string Question,
    IReadOnlyList<string> Tools);
