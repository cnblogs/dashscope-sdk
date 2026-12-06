/** The C# equivalent of what this page runs, for SDK users to copy into their own project. */
export const csharpSnippet = `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

// Tokenization returns the tokens and their ids, Usage.InputTokens is the number of input tokens.
var response = await client.TokenizeAsync(
    new ModelRequest<TextGenerationInput, ITextGenerationParameters>
    {
        Model = "qwen-plus",
        Input = new TextGenerationInput
        {
            Messages = [new TextChatMessage("user", "代码改变世界")]
        }
    });

Console.WriteLine($"{response.Usage?.InputTokens} tokens");
for (var i = 0; i < response.Output.Tokens.Count; i++)
{
    Console.WriteLine($"{i}: {response.Output.Tokens[i]} -> {response.Output.TokenIds[i]}");
}
`;
