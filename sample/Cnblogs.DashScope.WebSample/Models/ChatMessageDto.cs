namespace Cnblogs.DashScope.WebSample.Models;

// { "role": "user" | "assistant" | "system", "content": "..." }
internal sealed record ChatMessageDto(string Role, string Content);
