namespace Cnblogs.DashScope.WebSample.Backend.Models;

// {
//   "model": "qwen3.7-max",
//   "instruction": "从文本中提取姓名和城市…",
//   "input": "张三住在杭州…",
//   "schema": "{\"type\":\"object\",...}"?
// }
internal sealed record StructuredOutputRequestDto(
    string Model,
    string Instruction,
    string Input,
    string? Schema = null);
