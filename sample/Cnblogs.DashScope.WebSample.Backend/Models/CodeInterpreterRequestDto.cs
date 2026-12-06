namespace Cnblogs.DashScope.WebSample.Backend.Models;

// {
//   "model": "qwen3.7-max",
//   "question": "123的21次方是多少？",
//   "enableThinking": false
// }
internal sealed record CodeInterpreterRequestDto(
    string Model,
    string Question,
    bool? EnableThinking = null);
