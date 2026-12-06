/** The C# equivalent of what this page runs, for SDK users to copy into their own projects. */
export const csharpSnippet = /* language=csharp */ `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

// Texts translate synchronously, the results come back in the order of the source texts.
var response = await client.GetUniTranslationAsync(
    new ModelRequest<UniTranslationInput>
    {
        Model = "qwen-mt-uni",
        Input = new UniTranslationInput
        {
            SourceTexts = ["机器学习正在改变世界。", "全场9折", "这款商品支持七天无理由退换。"],
            SourceLang = "zh", // unset to detect the source language automatically
            TargetLang = "en",
            Ext = new UniTranslationInputExt
            {
                DomainHint = "These sentences are from seller-buyer conversations on a B2C ecommerce platform.",
                Glossary = [new UniTranslationGlossaryTerm("机器学习", "ML")]
            }
        }
    });

foreach (var text in response.Output.Data!.TranslatedTexts!)
{
    Console.WriteLine(text);
}

// Files (documents, images, audio) return a translated file and can take minutes: submit an
// asynchronous task instead, the download url of the result is valid for 24 hours.
var task = await client.CreateUniTranslationTaskAsync(
    new ModelRequest<UniTranslationInput>
    {
        Model = "qwen-mt-uni",
        Input = new UniTranslationInput
        {
            FileUrl = "https://example.com/image-with-text.jpg",
            TargetLang = "zh",
            Ext = new UniTranslationInputExt { FormatHint = "image" }
        }
    });

DashScopeTask<UniTranslationOutput, UniTranslationUsage>? result;
do
{
    await Task.Delay(TimeSpan.FromSeconds(2));
    result = await client.GetUniTranslationTaskAsync(task.Output.TaskId!);
}
while (result.Output.TaskStatus is DashScopeTaskStatus.Pending or DashScopeTaskStatus.Running);

// A failed translation (e.g. the file cannot be downloaded) still ends with Succeeded.
if (result.Output.Success == false)
{
    Console.WriteLine($"Translation failed: {result.Output.Message}");
}
else
{
    Console.WriteLine($"Translated file: {result.Output.Data?.TranslatedFileUrl}");
}
`;
