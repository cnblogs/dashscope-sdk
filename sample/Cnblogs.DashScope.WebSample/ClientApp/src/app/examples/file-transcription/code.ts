/** The C# equivalent of what this page runs, for SDK users to copy into their own projects. */
export const csharpSnippet = /* language=csharp */ `using Cnblogs.DashScope.Core;

var client = new DashScopeClient(apiKey);

// Submit the transcription task for a publicly reachable audio file (an upload would
// travel as a base64 data uri in the same member).
var task = await client.CreateSpeechTranscriptionTaskAsync(
    new ModelRequest<SpeechTranscriptionInput, SpeechTranscriptionParameters>
    {
        Model = "qwen-audio-3.1-asr-flash-filetrans",
        Input = new SpeechTranscriptionInput { FileUrl = audioUrl }
    });

DashScopeTask<SpeechTranscriptionOutput, SpeechTranscriptionUsage>? result;
do
{
    await Task.Delay(TimeSpan.FromSeconds(2));
    result = await client.GetSpeechTranscriptionTaskAsync(task.Output.TaskId);
}
while (result.Output.TaskStatus is DashScopeTaskStatus.Pending or DashScopeTaskStatus.Running);

// The result carries the url of a JSON file with the transcript, valid for 24 hours.
var transcriptionUrl = result.Output.Result?.TranscriptionUrl
    ?? result.Output.Results?.FirstOrDefault()?.TranscriptionUrl;
Console.WriteLine($"transcription file (24h): {transcriptionUrl}");
Console.WriteLine($"audio duration: {result.Usage?.Seconds ?? result.Usage?.Duration}s");
`;
