/** The C# equivalent of what this page runs, for SDK users to copy into their own projects. */
export const csharpSnippet = /* language=csharp */ `using System.Text;
using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

var request = new OpenAiCompatibleChatRequest
{
    Model = "qwen3.7-plus",
    Messages =
    [
        new OpenAiCompatibleChatMessage
        {
            Role = "user",
            Content = [new OpenAiCompatibleChatContentPart(Type: "text", Text: "用一句话介绍博客园。")]
        }
    ],
    // omni models answer with voice through this endpoint (qwen3.5-omni-flash, voice Tina):
    // Modalities = ["text", "audio"],
    // Audio = new OpenAiCompatibleChatAudioOptions(Voice: "Tina", Format: "wav"),
    StreamOptions = new OpenAiCompatibleChatStreamOptions(IncludeUsage: true)
};

var text = new StringBuilder();
var audio = new MemoryStream();
OpenAiCompatibleChatUsage? usage = null;
await foreach (var chunk in client.OpenAiCompatibleGetChatCompletionStreamAsync(request))
{
    foreach (var choice in chunk.Choices)
    {
        text.Append(choice.Delta?.Content);
        if (choice.Delta?.Audio?.Data is { } data)
        {
            // bare pcm: 24 kHz, 16 bit, mono
            audio.Write(Convert.FromBase64String(data));
        }
    }

    usage = chunk.Usage ?? usage; // the last chunk carries it
}

Console.WriteLine(text);
Console.WriteLine($"{usage?.PromptTokens} in / {usage?.CompletionTokens} out tokens");

// a wav file is the pcm plus a 44 byte header
using (var wav = new BinaryWriter(File.Create("answer.wav")))
{
    var pcm = audio.ToArray();
    wav.Write("RIFF"u8);
    wav.Write(36 + pcm.Length);
    wav.Write("WAVEfmt "u8);
    wav.Write(16);
    wav.Write((short)1); // pcm
    wav.Write((short)1); // mono
    wav.Write(24000);
    wav.Write(48000); // bytes per second
    wav.Write((short)2);
    wav.Write((short)16);
    wav.Write("data"u8);
    wav.Write(pcm.Length);
    wav.Write(pcm);
}
`;
