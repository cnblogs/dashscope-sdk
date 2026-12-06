using System.Runtime.InteropServices.JavaScript;
using System.Text.Json;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.WebSample.Backend.Models;

namespace Cnblogs.DashScope.WebSample.Backend;

// Async transcription of recorded audio files (qwen-audio-3.x-asr-flash-filetrans, fun-asr,
// paraformer-v2): create the task, then let the frontend poll the task status until it leaves the
// pending/running states. Status strings are the raw DashScope task statuses
// (PENDING/RUNNING/SUCCEEDED/FAILED/UNKNOWN/...).
internal static partial class Bridge
{
    // The task answer only names the result file (a JSON document on an OSS bucket, valid for
    // 24 hours); that bucket answers cross origin requests, so the browser backend downloads it
    // itself and the page gets the transcript text instead of just an url.
    private static readonly HttpClient FileTranscriptionHttp = new();

    /// <summary>
    /// Create an async file transcription task, returns <c>{ taskId }</c>, throws on failure.
    /// The audio comes either from a public url (fileUrl) or from an upload (audioBase64 +
    /// audioFormat), the latter travels as a base64 data uri, which the endpoint accepts.
    /// </summary>
    /// <param name="requestJson"><c>{ model, fileUrl?, audioBase64?, audioFormat? }</c>.</param>
    /// <param name="operationId">The id of the cancellable operation.</param>
    /// <returns><c>{ taskId }</c>.</returns>
    [JSExport]
    internal static async Task<string> CreateFileTranscriptionTaskAsync(string requestJson, string operationId)
    {
        var request = Deserialize<FileTranscriptionRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var fileUrl = FileTranscriptionFileUrl(request);
            var response = await Client.CreateSpeechTranscriptionTaskAsync(
                new ModelRequest<SpeechTranscriptionInput, SpeechTranscriptionParameters>
                {
                    Model = request.Model,
                    Input = new SpeechTranscriptionInput { FileUrls = [fileUrl] },
                    // the documentation requires the parameters member of the qwen-audio models,
                    // an empty object when nothing is set (Paraformer accepts several urls, the page sends one)
                    Parameters = new SpeechTranscriptionParameters(),
                },
                cancellationToken);
            return Serialize(new { taskId = response.Output.TaskId });
        }
        finally
        {
            EndOperation(operationId);
        }
    }

    /// <summary>
    /// Query a file transcription task, returns
    /// <c>{ status, text?, languages?, channels?, durationSeconds?, requestId, message? }</c>,
    /// throws on failure. Once the task succeeded, the result files are downloaded and the
    /// transcript text is extracted, together with the languages and channel ids it reports
    /// (what is present depends on the model).
    /// </summary>
    /// <param name="taskId">The task id returned by CreateFileTranscriptionTaskAsync.</param>
    /// <param name="operationId">The id of the cancellable operation.</param>
    /// <returns>The task snapshot with the transcript once it succeeded.</returns>
    [JSExport]
    internal static async Task<string> GetFileTranscriptionTaskAsync(string taskId, string operationId)
    {
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var task = await Client.GetSpeechTranscriptionTaskAsync(taskId, cancellationToken);
            var status = task.Output.TaskStatus.ToString().ToUpperInvariant();
            var usage = task.Usage;
            string? text = null;
            List<string> languages = [];
            List<int> channels = [];
            if (task.Output.TaskStatus == DashScopeTaskStatus.Succeeded)
            {
                var urls = FileTranscriptionResultUrls(task.Output);
                var parts = new List<string>();
                foreach (var url in urls)
                {
                    var file = await FileTranscriptionHttp.GetStringAsync(url, cancellationToken);
                    var parsed = FileTranscriptionParseResultFile(file);
                    if (parsed.Text.Length > 0)
                    {
                        parts.Add(parsed.Text);
                    }

                    languages.AddRange(parsed.Languages);
                    channels.AddRange(parsed.Channels);
                }

                if (parts.Count > 0)
                {
                    text = string.Join("\n", parts);
                    languages = [.. languages.Distinct().Order()];
                    channels = [.. channels.Distinct().Order()];
                }
                else
                {
                    // the task succeeded but no file produced a transcript: surface the
                    // subtask failure instead of an empty result
                    status = "FAILED";
                }
            }

            return Serialize(new
            {
                status,
                text,
                languages = languages.Count > 0 ? languages : null,
                channels = channels.Count > 0 ? channels : null,
                durationSeconds = usage?.Seconds ?? usage?.Duration,
                requestId = task.RequestId,
                message = task.Output.Message,
            });
        }
        finally
        {
            EndOperation(operationId);
        }
    }

    private static string FileTranscriptionFileUrl(FileTranscriptionRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.FileUrl) == false)
        {
            return request.FileUrl;
        }

        if (string.IsNullOrEmpty(request.AudioBase64) == false)
        {
            var format = string.IsNullOrWhiteSpace(request.AudioFormat) ? "mpeg" : request.AudioFormat;
            return $"data:audio/{format};base64,{request.AudioBase64}";
        }

        throw new ArgumentException("An audio url or an audio upload is required.", nameof(request));
    }

    private static List<string> FileTranscriptionResultUrls(SpeechTranscriptionOutput output)
    {
        // a failed subtask of a multi file task is reported through its own code/message
        var failed = output.Results?.Where(r => r.TranscriptionUrl is null)
            .Select(r => $"{r.Code}: {r.Message}").ToList() ?? [];
        var urls = output.Result?.TranscriptionUrl is { Length: > 0 } single
            ? [single]
            : output.Results?.Where(r => r.TranscriptionUrl is { Length: > 0 })
                .Select(r => r.TranscriptionUrl!).ToList() ?? [];
        if (urls.Count == 0 && failed.Count > 0)
        {
            throw new InvalidOperationException(string.Join("; ", failed));
        }

        return urls;
    }

    // The result file is plain JSON on the result bucket, parsed without reflection here: the
    // shape is { transcripts: [{ text, channel_id?, sentences?: [{ language? }] }] }.
    private static (string Text, List<string> Languages, List<int> Channels) FileTranscriptionParseResultFile(
        string json)
    {
        using var document = JsonDocument.Parse(json);
        var text = new List<string>();
        var languages = new List<string>();
        var channels = new List<int>();
        if (document.RootElement.TryGetProperty("transcripts", out var transcripts)
            && transcripts.ValueKind == JsonValueKind.Array)
        {
            foreach (var transcript in transcripts.EnumerateArray())
            {
                if (transcript.TryGetProperty("text", out var content)
                    && content.ValueKind == JsonValueKind.String
                    && content.GetString() is { Length: > 0 } transcriptText)
                {
                    text.Add(transcriptText);
                }

                if (transcript.TryGetProperty("channel_id", out var channelId)
                    && channelId.ValueKind == JsonValueKind.Number)
                {
                    channels.Add(channelId.GetInt32());
                }

                if (transcript.TryGetProperty("sentences", out var sentences)
                    && sentences.ValueKind == JsonValueKind.Array)
                {
                    languages.AddRange(
                        sentences.EnumerateArray()
                            .Select(sentence => sentence.TryGetProperty("language", out var language)
                                ? language.GetString()
                                : null)
                            .OfType<string>());
                }
            }
        }

        return (string.Join("\n", text), languages, channels);
    }
}
