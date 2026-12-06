namespace Cnblogs.DashScope.WebSample.Models;

// { "model": "text-embedding-v4", "texts": ["...", "..."] }
internal sealed record EmbeddingRequestDto(string Model, IReadOnlyList<string> Texts);
