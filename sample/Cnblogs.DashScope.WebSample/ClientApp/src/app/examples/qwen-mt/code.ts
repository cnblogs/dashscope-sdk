/** The C# equivalent of what this page runs, for SDK users to copy into their own projects. */
export const csharpSnippet = /* language=csharp */ `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

var request = new ModelRequest<TextGenerationInput, ITextGenerationParameters>
{
    Model = "qwen-mt-flash",
    Input = new TextGenerationInput
    {
        Messages = new List<TextChatMessage> { TextChatMessage.User("机器学习正在改变世界。") }
    },
    Parameters = new TextGenerationParameters
    {
        ResultFormat = "message",
        IncrementalOutput = true, // qwen-mt-plus always returns the full text so far instead
        TranslationOptions = new TextGenerationTranslationOptions
        {
            SourceLang = "auto", // "auto" lets the model detect the source language
            TargetLang = "en",
            Domains = "This is a tech blog for developers, use formal and professional tones",
            Terms = [new TranslationReference("机器学习", "machine learning")]
        }
    }
};

await foreach (var chunk in client.GetTextCompletionStreamAsync(request))
{
    Console.Write(chunk.Output.Choices![0].Message.Content);
}
`;
