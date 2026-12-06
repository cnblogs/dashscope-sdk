/** The C# equivalent of what this page runs, for SDK users to copy into their own projects. */
export const csharpSnippet = /* language=csharp */ `using Cnblogs.DashScope.Core;

// the speech synthesis api is only served on the workspace domain
var client = new DashScopeClient(apiKey, workspaceId: workspaceId);

var audio = new MemoryStream();
await foreach (var frame in client.GetSpeechSynthesisStreamAsync(new ModelRequest<SpeechSynthesisInput>
{
    Model = "cosyvoice-v3-flash",
    Input = new SpeechSynthesisInput
    {
        Text = "你好，欢迎来到博客园！博客园成立于 2004 年，代码改变世界。",
        Voice = "longanyang",
        Format = "mp3"
    }
}))
{
    // sentence-synthesis frames carry one base64 audio chunk each, append them in order
    if (frame.Output.Audio is { } chunk && string.IsNullOrEmpty(chunk.Data) == false)
    {
        audio.Write(Convert.FromBase64String(chunk.Data));
    }
}

await File.WriteAllBytesAsync("speech.mp3", audio.ToArray());
`;
