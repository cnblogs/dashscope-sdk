using System.Runtime.InteropServices.JavaScript;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.WebSample.Backend.Models;

namespace Cnblogs.DashScope.WebSample.Backend;

internal static partial class Bridge
{
    /// <summary>
    /// Stream a chat completion, each incremental chunk arrives through
    /// <paramref name="onChunk"/> as an event envelope.
    /// </summary>
    [JSExport]
    internal static async Task ChatCompletionAsync(
        string requestJson,
        string operationId,
        [JSMarshalAs<JSType.Function<JSType.String>>] Action<string> onChunk)
    {
        var request = Deserialize<ChatCompletionRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        try
        {
            // the endpoint follows the model, see StreamTextAsync
            await StreamTextAsync(
                ToModelRequest(request),
                chunk =>
                {
                    onChunk(Serialize(new
                    {
                        type = "delta",
                        content = chunk.Content,
                        reasoning = chunk.ReasoningContent,
                        usage = TextStreamUsageJson(chunk.Usage),
                        requestId = chunk.RequestId
                    }));
                    return Task.CompletedTask;
                },
                cancellationToken);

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

    private static ModelRequest<TextGenerationInput, ITextGenerationParameters> ToModelRequest(
        ChatCompletionRequestDto request)
        => new()
        {
            Model = request.Model,
            Input = new TextGenerationInput
            {
                Messages = request.Messages
                    .Select(m => new TextChatMessage(m.Role, m.Content))
                    .ToList()
            },
            Parameters = new TextGenerationParameters
            {
                ResultFormat = "message",
                IncrementalOutput = true,
                Temperature = request.Temperature,
                MaxTokens = request.MaxTokens,
                EnableThinking = request.EnableThinking
            }
        };
}
