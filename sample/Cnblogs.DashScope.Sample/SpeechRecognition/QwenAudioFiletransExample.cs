using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.Sample.SpeechRecognition;

public class QwenAudioFiletransExample : SpeechRecognitionSample
{
    /// <inheritdoc />
    public override string Description
        => "Asynchronous transcription of a long audio file with qwen-audio-3.1-asr-flash-filetrans (submit and poll)";

    /// <inheritdoc />
    public override async Task RunAsync(IDashScopeClient client)
    {
        Console.WriteLine("Submitting transcription task...");
        var task = await client.CreateSpeechTranscriptionTaskAsync(
            new ModelRequest<SpeechTranscriptionInput, SpeechTranscriptionParameters>()
            {
                Model = "qwen-audio-3.1-asr-flash-filetrans",
                Input = new SpeechTranscriptionInput()
                {
                    // the qwen-audio file transcription models take a list of file urls
                    // (qwen3-asr-flash-filetrans took the single FileUrl member)
                    FileUrls =
                    [
                        "https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/audios/6a4b3c2d1e0f9093.wav"
                    ]
                },
                Parameters = new SpeechTranscriptionParameters()
                {
                    LanguageHints = ["zh", "en"],
                    // who spoke when, single channel audio only; SpeakerCount is an optional reference count
                    DiarizationEnabled = true,
                    SpeakerCount = 2
                }
            });

        var taskId = task.Output.TaskId;
        Console.WriteLine($"Task submitted: {taskId}");

        // poll until the task leaves the queue / finishes
        DashScopeTask<SpeechTranscriptionOutput, SpeechTranscriptionUsage>? result;
        while (true)
        {
            await Task.Delay(TimeSpan.FromSeconds(2));
            result = await client.GetSpeechTranscriptionTaskAsync(taskId);
            Console.WriteLine($"Task status: {result.Output.TaskStatus}");
            if (result.Output.TaskStatus is not (DashScopeTaskStatus.Pending or DashScopeTaskStatus.Running))
            {
                break;
            }
        }

        Console.WriteLine($"Task ended: {result.Output.TaskStatus}, code {result.Output.Code}, message {result.Output.Message}");
        Console.WriteLine($"Duration: {result.Usage?.Seconds}s");
        // the transcript is a json document on a signed url, valid for 24 hours; the qwen-audio
        // models report one entry per file of the request
        foreach (var file in result.Output.Results ?? [])
        {
            Console.WriteLine($"{file.FileUrl}: {file.TranscriptionUrl} ({file.SubTaskStatus})");
        }
    }
}
