namespace Cnblogs.DashScope.WebSample.Backend.Models;

// {
//   "model": "tongyi-embedding-vision-plus",
//   "texts": ["...", "..."],          // public or empty strings are skipped
//   "images": ["https://.../a.jpg", "data:image/jpeg;base64,..."] // url or data uri, empty entries are skipped
// }
internal sealed record MultimodalEmbeddingRequestDto(string Model, IReadOnlyList<string> Texts, IReadOnlyList<string> Images);
