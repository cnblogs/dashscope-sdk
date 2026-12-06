/** The C# equivalent of what this page runs, for SDK users to copy into their own project. */
export const csharpSnippet = `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

// Multimodal embeddings put texts and images (public urls or base64 data uris) into one space;
// every content becomes one vector, Index is its position in Contents.
List<MultimodalEmbeddingContent> contents =
[
    "一只在草地上的猫",
    "两块路牌",
    new(Image: "https://example.com/scene.jpg"),
    new(Image: "https://example.com/sign.jpg"),
];
var response = await client.GetMultimodalEmbeddingsAsync(
    new ModelRequest<MultimodalEmbeddingInput, MultimodalEmbeddingParameters>
    {
        Model = "tongyi-embedding-vision-plus",
        Input = new MultimodalEmbeddingInput { Contents = contents }
    });

foreach (var embedding in response.Output.Embeddings)
{
    Console.WriteLine($"{embedding.Index}: {embedding.Type}, {embedding.Embedding.Length} dims");
}

// Compare a query with the candidates one by one, e.g. the cosine similarity finds the image
// that fits a text best.
`;
