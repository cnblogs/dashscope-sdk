using System.Runtime.InteropServices.JavaScript;
using System.Text;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.WebSample.Backend.Models;

namespace Cnblogs.DashScope.WebSample.Backend;

// Machine translation: Qwen-MT (plain text, streamed), Qwen-MT-Uni (texts / files, sync call or
// async task) and the OpenAI compatible audio / video file translation (qwen3-livetranslate-flash).
internal static partial class Bridge
{
    /// <summary>
    /// Stream a Qwen-MT translation, each incremental chunk arrives through
    /// <paramref name="onChunk"/> as an event envelope.
    /// </summary>
    /// <param name="requestJson">
    /// <c>{ model, text, sourceLang, targetLang, domains?, terms?: [{ source, target }] }</c>.
    /// </param>
    /// <param name="operationId">The id used to cancel the stream.</param>
    /// <param name="onChunk">Receives <c>{ type: "delta", content, usage?, requestId? }</c>,
    /// then <c>{ type: "done" }</c>, <c>{ type: "cancelled" }</c> or <c>{ type: "error", message }</c>.</param>
    [JSExport]
    internal static async Task TranslateTextAsync(
        string requestJson,
        string operationId,
        [JSMarshalAs<JSType.Function<JSType.String>>] Action<string> onChunk)
    {
        var request = Deserialize<QwenMtRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        try
        {
            // qwen-mt-plus streams cumulative snapshots even on a stream call, only the other
            // models accept incremental output: normalize both into suffix deltas below.
            var incremental = IsQwenMtPlusModel(request.Model) == false;
            var parameters = new TextGenerationParameters
            {
                ResultFormat = "message",
                TranslationOptions = new TextGenerationTranslationOptions
                {
                    SourceLang = string.IsNullOrWhiteSpace(request.SourceLang) ? "auto" : request.SourceLang,
                    TargetLang = request.TargetLang,
                    Domains = request.Domains,
                    Terms = TranslationReferences(request.Terms)
                }
            };
            if (incremental)
            {
                parameters.IncrementalOutput = true;
            }

            var emitted = new StringBuilder();
            var stream = Client.GetTextCompletionStreamAsync(
                new ModelRequest<TextGenerationInput, ITextGenerationParameters>
                {
                    Model = request.Model,
                    Input = new TextGenerationInput
                    {
                        Messages = [TextChatMessage.User(request.Text)]
                    },
                    Parameters = parameters
                },
                cancellationToken);
            await foreach (var chunk in stream.WithCancellation(cancellationToken))
            {
                var choice = chunk.Output.Choices is { Count: > 0 } choices ? choices[0] : null;
                var content = choice?.Message?.Content?.Text;
                string? delta = null;
                if (string.IsNullOrEmpty(content) == false)
                {
                    if (incremental)
                    {
                        delta = content;
                    }
                    else if (content.StartsWith(emitted.ToString(), StringComparison.Ordinal))
                    {
                        delta = content.Length == emitted.Length ? null : content[emitted.Length..];
                        emitted.Append(delta);
                    }
                    else
                    {
                        // The snapshot replaced its prefix instead of growing (should not happen).
                        delta = content;
                        emitted.Clear().Append(content);
                    }
                }

                var usage = chunk.Usage;
                if (delta is null && usage is null)
                {
                    continue;
                }

                onChunk(Serialize(new
                {
                    type = "delta",
                    content = delta,
                    usage = usage is null
                        ? null
                        : new
                        {
                            inputTokens = usage.InputTokens,
                            outputTokens = usage.OutputTokens,
                            totalTokens = usage.TotalTokens
                        },
                    requestId = chunk.RequestId
                }));
            }

            onChunk(Serialize(new { type = "done" }));
        }
        catch (OperationCanceledException)
        {
            onChunk(Serialize(new { type = "cancelled" }));
        }
        catch (Exception exception)
        {
            onChunk(Serialize(new { type = "error", message = Describe(exception) }));
        }
        finally
        {
            EndOperation(operationId);
        }
    }

    /// <summary>
    /// Translate texts or a file with the omni-modal model qwen-mt-uni synchronously, the call
    /// blocks until the translation is ready, returns
    /// <c>{ fileType, translatedTexts?, translatedFileUrl?, usage?, requestId }</c>, throws on
    /// failure.
    /// </summary>
    /// <param name="requestJson">
    /// <c>{ sourceTexts? | fileUrl?, sourceLang?, targetLang, domainHint?, formatHint?,
    /// glossary?: [{ source, target }], imageSegment? }</c>.
    /// </param>
    /// <param name="operationId">The id used to cancel the call.</param>
    [JSExport]
    internal static async Task<string> TranslateUniAsync(string requestJson, string operationId)
    {
        var request = Deserialize<UniTranslationRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var response = await Client.GetUniTranslationAsync(
                new ModelRequest<UniTranslationInput>
                {
                    Model = "qwen-mt-uni",
                    Input = TranslationUniInput(request)
                },
                cancellationToken);
            return Serialize(new
            {
                fileType = response.Output.Data?.FileType,
                translatedTexts = response.Output.Data?.TranslatedTexts,
                translatedFileUrl = response.Output.Data?.TranslatedFileUrl,
                usage = TranslationUniUsage(response.Usage),
                requestId = response.RequestId
            });
        }
        finally
        {
            EndOperation(operationId);
        }
    }

    /// <summary>
    /// Create an asynchronous qwen-mt-uni translation task for a file, returns
    /// <c>{ taskId }</c>, throws on failure.
    /// </summary>
    /// <param name="requestJson">Same payload as <see cref="TranslateUniAsync"/>, the file url
    /// is required.</param>
    /// <param name="operationId">The id used to cancel the call.</param>
    [JSExport]
    internal static async Task<string> CreateUniTranslationTaskAsync(string requestJson, string operationId)
    {
        var request = Deserialize<UniTranslationRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var response = await Client.CreateUniTranslationTaskAsync(
                new ModelRequest<UniTranslationInput>
                {
                    Model = "qwen-mt-uni",
                    Input = TranslationUniInput(request)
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
    /// Query a qwen-mt-uni translation task, returns
    /// <c>{ status, success?, fileUrl?, fileType?, message?, usage?, requestId }</c>, throws on
    /// failure. A failed translation still ends with the status Succeeded, read <c>success</c>
    /// and <c>message</c> to tell it apart.
    /// </summary>
    /// <param name="taskId">The id of the task.</param>
    /// <param name="operationId">The id used to cancel the call.</param>
    [JSExport]
    internal static async Task<string> GetUniTranslationTaskAsync(string taskId, string operationId)
    {
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var task = await Client.GetUniTranslationTaskAsync(taskId, cancellationToken);
            return Serialize(new
            {
                status = task.Output.TaskStatus?.ToString().ToUpperInvariant() ?? "UNKNOWN",
                success = task.Output.Success,
                fileUrl = task.Output.Data?.TranslatedFileUrl,
                fileType = task.Output.Data?.FileType,
                message = task.Output.Message,
                usage = TranslationUniUsage(task.Usage),
                requestId = task.RequestId
            });
        }
        finally
        {
            EndOperation(operationId);
        }
    }

    /// <summary>
    /// Translate an audio or a video file with qwen3-livetranslate-flash through the OpenAI
    /// compatible endpoint, the translated text arrives through <paramref name="onChunk"/> part
    /// by part, the translated audio (when requested) as base64 wav chunks.
    /// </summary>
    /// <param name="requestJson">
    /// <c>{ mediaUrl, mediaType: "audio" | "video", audioFormat?, sourceLang?, targetLang,
    /// audioOutput?, outputVoice? }</c>.
    /// </param>
    /// <param name="operationId">The id used to cancel the stream.</param>
    /// <param name="onChunk">Receives <c>{ type: "delta", content, usage? }</c>,
    /// <c>{ type: "audio", audioBase64 }</c>, then <c>{ type: "done" }</c>,
    /// <c>{ type: "cancelled" }</c> or <c>{ type: "error", message }</c>.</param>
    [JSExport]
    internal static async Task TranslateMediaAsync(
        string requestJson,
        string operationId,
        [JSMarshalAs<JSType.Function<JSType.String>>] Action<string> onChunk)
    {
        var request = Deserialize<MediaTranslationRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var part = IsTranslationVideo(request.MediaType)
                ? new OpenAiCompatibleChatContentPart(
                    Type: "video_url",
                    VideoUrl: new OpenAiCompatibleChatVideoUrl(Url: request.MediaUrl))
                : new OpenAiCompatibleChatContentPart(
                    Type: "input_audio",
                    InputAudio: new OpenAiCompatibleChatInputAudio(Data: request.MediaUrl, Format: request.AudioFormat));
            var chunks = Client.OpenAiCompatibleGetChatCompletionStreamAsync(
                new OpenAiCompatibleChatRequest
                {
                    Model = "qwen3-livetranslate-flash",
                    Messages =
                    [
                        new OpenAiCompatibleChatMessage { Role = "user", Content = [part] }
                    ],
                    Modalities = request.AudioOutput ? ["text", "audio"] : ["text"],
                    Audio = request.AudioOutput
                        ? new OpenAiCompatibleChatAudioOptions(
                            Voice: string.IsNullOrWhiteSpace(request.OutputVoice) ? "Cherry" : request.OutputVoice,
                            Format: "wav")
                        : null,
                    StreamOptions = new OpenAiCompatibleChatStreamOptions(IncludeUsage: true),
                    TranslationOptions = new OpenAiCompatibleTranslationOptions(
                        TargetLang: request.TargetLang,
                        SourceLang: string.IsNullOrWhiteSpace(request.SourceLang) ? null : request.SourceLang)
                },
                cancellationToken);
            await foreach (var chunk in chunks.WithCancellation(cancellationToken))
            {
                var delta = chunk.Choices is { Count: > 0 } choices ? choices[0].Delta : null;
                string? content = delta?.Content;
                var audio = delta?.Audio?.Data;
                var usage = chunk.Usage;
                if (string.IsNullOrEmpty(content) == false || usage is not null)
                {
                    onChunk(Serialize(new
                    {
                        type = "delta",
                        content,
                        usage = usage is null
                            ? null
                            : new
                            {
                                inputTokens = usage.PromptTokens,
                                outputTokens = usage.CompletionTokens,
                                totalTokens = usage.TotalTokens
                            }
                    }));
                }

                if (string.IsNullOrEmpty(audio) == false)
                {
                    onChunk(Serialize(new { type = "audio", audioBase64 = audio }));
                }
            }

            onChunk(Serialize(new { type = "done" }));
        }
        catch (OperationCanceledException)
        {
            onChunk(Serialize(new { type = "cancelled" }));
        }
        catch (Exception exception)
        {
            onChunk(Serialize(new { type = "error", message = Describe(exception) }));
        }
        finally
        {
            EndOperation(operationId);
        }
    }

    private static bool IsQwenMtPlusModel(string model)
        => model.StartsWith("qwen-mt-plus", StringComparison.Ordinal);

    private static bool IsTranslationVideo(string mediaType)
        => string.Equals(mediaType, "video", StringComparison.OrdinalIgnoreCase);

    private static IEnumerable<TranslationReference>? TranslationReferences(
        IReadOnlyList<Dictionary<string, string>>? pairs)
        => pairs is null || pairs.Count == 0
            ? null
            : pairs.Select(p => new TranslationReference(
                TranslationPairText(p, "source"),
                TranslationPairText(p, "target")));

    private static string TranslationPairText(Dictionary<string, string> pair, string key)
        => pair.TryGetValue(key, out var value) ? value : string.Empty;

    private static UniTranslationInput TranslationUniInput(UniTranslationRequestDto request)
        => new()
        {
            SourceTexts = request.SourceTexts is { Count: > 0 } ? [.. request.SourceTexts] : null,
            FileUrl = request.FileUrl,
            SourceLang = string.IsNullOrWhiteSpace(request.SourceLang) ? null : request.SourceLang,
            TargetLang = request.TargetLang,
            Ext = new UniTranslationInputExt
            {
                DomainHint = request.DomainHint,
                FormatHint = request.FormatHint,
                Glossary = TranslationGlossary(request.Glossary),
                Config = request.ImageSegment is null
                    ? null
                    : new UniTranslationConfig { ImageSegment = request.ImageSegment }
            }
        };

    private static List<UniTranslationGlossaryTerm>? TranslationGlossary(
        IReadOnlyList<Dictionary<string, string>>? pairs)
        => pairs is null || pairs.Count == 0
            ? null
            : pairs.Select(p => new UniTranslationGlossaryTerm(
                TranslationPairText(p, "source"),
                TranslationPairText(p, "target"))).ToList();

    private static object? TranslationUniUsage(UniTranslationUsage? usage)
        => usage is null
            ? null
            : new
            {
                inputTokens = usage.InputTokens,
                outputTokens = usage.OutputTokens,
                totalTokens = usage.TotalTokens
            };
}
