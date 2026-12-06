namespace Cnblogs.DashScope.WebSample.Backend.Models;

// {
//   "model": "qwen3.7-max",
//   "messages": [{ "role": "user", "content": "..." }],
//   "temperature": 0.7?, "maxTokens": 2048?, "enableThinking": false?
// }
internal sealed record ChatCompletionRequestDto(
    string Model,
    IReadOnlyList<ChatMessageDto> Messages,
    float? Temperature = null,
    int? MaxTokens = null,
    bool? EnableThinking = null);
