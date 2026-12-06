/** The C# equivalent of what this page runs, for SDK users to copy into their own projects. */
export const csharpSnippet = /* language=csharp */ `using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Sdk.TextEmbedding; // GetTextEmbeddingsAsync is an extension method

var client = new DashScopeClient(apiKey);

var response = await client.GetTextEmbeddingsAsync(
    "text-embedding-v4",
    ["第一段文本", "第二段文本"],
    null); // or new TextEmbeddingParameters { Dimension = 512 }
var embeddings = response.Output.Embeddings; // one vector per text, in the input order
Console.WriteLine($"Vector dimensions: {embeddings[0].Embedding.Length}");

// cosine similarity of the two vectors, the closer to 1 the more alike the texts are
var first = embeddings[0].Embedding;
var second = embeddings[1].Embedding;
var dot = first.Zip(second, (a, b) => a * b).Sum();
var similarity = dot / (Math.Sqrt(first.Sum(a => a * a)) * Math.Sqrt(second.Sum(b => b * b)));
Console.WriteLine($"Cosine similarity: {similarity:F4}");
`;
