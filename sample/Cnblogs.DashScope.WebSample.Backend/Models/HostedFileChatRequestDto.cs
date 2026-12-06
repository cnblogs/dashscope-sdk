namespace Cnblogs.DashScope.WebSample.Backend.Models;

// { "model": "qwen-doc-turbo", "fileId": "file-fe-...", "question": "..." }
internal sealed record HostedFileChatRequestDto(string Model, string FileId, string Question);
