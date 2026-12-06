namespace Cnblogs.DashScope.WebSample.Models;

// { "model": "qwen3-rerank", "query": "...", "documents": ["...", "..."] }
internal sealed record RerankRequestDto(string Model, string Query, IReadOnlyList<string> Documents);
