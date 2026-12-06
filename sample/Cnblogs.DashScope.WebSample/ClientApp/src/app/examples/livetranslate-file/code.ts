/** The C# equivalent of what this page runs, for SDK users to copy into their own projects. */
export const csharpSnippet = /* language=csharp */ `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

// qwen3-livetranslate-flash is only served by the OpenAI compatible endpoint and streams only.
var request = new OpenAiCompatibleChatRequest
{
    Model = "qwen3-livetranslate-flash",
    Messages =
    [
        new OpenAiCompatibleChatMessage
        {
            Role = "user",
            Content =
            [
                // A video file goes into a video_url part instead.
                new OpenAiCompatibleChatContentPart(
                    Type: "input_audio",
                    InputAudio: new OpenAiCompatibleChatInputAudio(
                        Data: "https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20250211/tixcef/cherry.wav",
                        Format: "wav"))
            ]
        }
    ],
    Modalities = ["text"], // ["text", "audio"] + Audio also speaks the translation (wav)
    StreamOptions = new OpenAiCompatibleChatStreamOptions(IncludeUsage: true),
    // Language codes, not full English names; leave SourceLang unset to detect it.
    TranslationOptions = new OpenAiCompatibleTranslationOptions(SourceLang: "zh", TargetLang: "en")
};

await foreach (var chunk in client.OpenAiCompatibleGetChatCompletionStreamAsync(request))
{
    Console.Write(chunk.Choices[0].Delta?.Content);       // translation, section by section
    var audio = chunk.Choices[0].Delta?.Audio?.Data;      // base64 wav when audio output is on
    var usage = chunk.Usage;                              // in the last chunk (IncludeUsage)
}
`;
