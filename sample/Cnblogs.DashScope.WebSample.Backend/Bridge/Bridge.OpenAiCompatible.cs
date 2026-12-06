using System.Runtime.InteropServices.JavaScript;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.WebSample.Backend.Models;

namespace Cnblogs.DashScope.WebSample.Backend;

internal static partial class Bridge
{
    private const int OpenAiCompatibleDescribedChunks = 4;

    /// <summary>
    /// Stream a chat completion through the OpenAI compatible endpoint
    /// (<c>/compatible-mode/v1/chat/completions</c>) and push event envelopes through
    /// <paramref name="onChunk"/>: <c>{ type: 'delta', content, reasoning, usage }</c> for the
    /// incremental text, <c>{ type: 'audio', audioBase64 }</c> for every incremental audio piece
    /// (base64 of raw pcm, 24 kHz, 16 bit, mono - decode and join the bytes, then add the 44 byte
    /// wav header), <c>{ type: 'event', eventType: 'chunk', data }</c> describing the shape of
    /// the first few chunks (audio payloads replaced by a placeholder), and a final
    /// <c>{ type: 'done' }</c> / <c>{ type: 'cancelled' }</c> / <c>{ type: 'error', message }</c>.
    /// </summary>
    /// <param name="requestJson">An <see cref="OpenAiChatRequestDto"/> as JSON.</param>
    /// <param name="operationId">The id that cancels the stream through <see cref="Cancel"/>.</param>
    /// <param name="onChunk">The callback that receives the event envelopes.</param>
    [JSExport]
    internal static async Task OpenAiChatAsync(
        string requestJson,
        string operationId,
        [JSMarshalAs<JSType.Function<JSType.String>>] Action<string> onChunk)
    {
        var request = Deserialize<OpenAiChatRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var wantsVoice = string.IsNullOrWhiteSpace(request.Voice) == false;
            var chatRequest = new OpenAiCompatibleChatRequest
            {
                Model = request.Model,
                Messages =
                [
                    new OpenAiCompatibleChatMessage
                    {
                        Role = "user",
                        Content = [new OpenAiCompatibleChatContentPart(Type: "text", Text: request.Prompt)]
                    }
                ],
                StreamOptions = new OpenAiCompatibleChatStreamOptions(IncludeUsage: true)
            };
            if (wantsVoice)
            {
                chatRequest.Modalities = new List<string> { "text", "audio" };
                chatRequest.Audio = new OpenAiCompatibleChatAudioOptions(Voice: request.Voice, Format: "wav");
            }

            var describedChunks = 0;
            await foreach (var chunk in Client.OpenAiCompatibleGetChatCompletionStreamAsync(chatRequest, cancellationToken))
            {
                var choice = chunk.Choices is { Count: > 0 } choices ? choices[0] : null;
                var delta = choice?.Delta;
                onChunk(Serialize(new
                {
                    type = "delta",
                    content = delta?.Content,
                    reasoning = delta?.ReasoningContent,
                    usage = chunk.Usage is null
                        ? null
                        : new
                        {
                            inputTokens = chunk.Usage.PromptTokens,
                            outputTokens = chunk.Usage.CompletionTokens,
                            totalTokens = chunk.Usage.TotalTokens
                        }
                }));
                if (delta?.Audio?.Data is { Length: > 0 } audioData)
                {
                    onChunk(Serialize(new { type = "audio", audioBase64 = audioData }));
                }

                if (describedChunks < OpenAiCompatibleDescribedChunks)
                {
                    describedChunks++;
                    onChunk(Serialize(new
                    {
                        type = "event",
                        eventType = "chunk",
                        data = OpenAiCompatibleChunkShape(chunk, delta)
                    }));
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

    // The shape of one stream chunk as the OpenAI compatible endpoint sends it, with the base64
    // audio payload replaced by a placeholder: for visitors learning the wire format.
    private static object OpenAiCompatibleChunkShape(OpenAiCompatibleChatChunk chunk, OpenAiCompatibleChatDelta? delta)
        => new
        {
            id = chunk.Id,
            @object = chunk.Object,
            created = chunk.Created,
            model = chunk.Model,
            choices = chunk.Choices.Select(c => new
            {
                index = c.Index,
                delta = new
                {
                    role = delta?.Role,
                    content = delta?.Content,
                    reasoningContent = delta?.ReasoningContent,
                    audio = delta?.Audio is null
                        ? null
                        : new
                        {
                            data = delta.Audio.Data is { Length: > 0 } data
                                ? $"<base64 audio, {data.Length} chars>"
                                : delta.Audio.Data,
                            id = delta.Audio.Id,
                            transcript = delta.Audio.Transcript
                        },
                    toolCalls = delta?.ToolCalls
                },
                finishReason = c.FinishReason
            }),
            usage = chunk.Usage is null
                ? null
                : new
                {
                    promptTokens = chunk.Usage.PromptTokens,
                    completionTokens = chunk.Usage.CompletionTokens,
                    totalTokens = chunk.Usage.TotalTokens
                }
        };
}
