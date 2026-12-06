using System.Runtime.InteropServices.JavaScript;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.WebSample.Backend.Models;

namespace Cnblogs.DashScope.WebSample.Backend;

// Hosted files: upload through the OpenAI compatible file api, then ask a chat model about the
// file by referencing its id as a system message (fileid://{id}) before the user message. Only
// qwen-doc-turbo reads hosted files this way (qwen-long did too until it retires on 2027-03-01).
internal static partial class Bridge
{
    /// <summary>
    /// Upload a file to DashScope with purpose <c>file-extract</c>, returns
    /// <c>{ fileId, filename, bytes, status }</c>, throws on failure.
    /// </summary>
    /// <param name="requestJson"><c>{ fileBase64, filename }</c>, the file content as base64.</param>
    /// <param name="operationId">Cancellation handle of the upload.</param>
    [JSExport]
    internal static async Task<string> UploadHostedFileAsync(string requestJson, string operationId)
    {
        var request = Deserialize<HostedFileUploadRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var bytes = Convert.FromBase64String(request.FileBase64);
            using var stream = new MemoryStream(bytes);
            var file = await Client.OpenAiCompatibleUploadFileAsync(
                stream,
                request.Filename,
                "file-extract",
                cancellationToken);
            return Serialize(new
            {
                fileId = file.Id.Value,
                filename = file.Filename,
                bytes = file.Bytes,
                status = file.Status
            });
        }
        finally
        {
            EndOperation(operationId);
        }
    }

    /// <summary>
    /// Ask a question about an uploaded hosted file, the answer streams through
    /// <paramref name="onChunk"/> as <c>{ type: 'delta', content, usage?, requestId }</c>
    /// envelopes, followed by <c>{ type: 'done' }</c>.
    /// </summary>
    /// <param name="requestJson"><c>{ model, fileId, question }</c>, the model must be
    /// <c>qwen-doc-turbo</c> to read the file.</param>
    /// <param name="operationId">Cancellation handle of the stream.</param>
    /// <param name="onChunk">Receives one envelope JSON per chunk.</param>
    [JSExport]
    internal static async Task HostedFileChatAsync(
        string requestJson,
        string operationId,
        [JSMarshalAs<JSType.Function<JSType.String>>] Action<string> onChunk)
    {
        var request = Deserialize<HostedFileChatRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var stream = Client.GetTextCompletionStreamAsync(
                new ModelRequest<TextGenerationInput, ITextGenerationParameters>
                {
                    Model = request.Model,
                    Input = new TextGenerationInput
                    {
                        // the file id is a system message in front of the message that uses it; a
                        // plain system message before keeps the model from taking the file as instructions
                        Messages =
                        [
                            new TextChatMessage(
                                "system",
                                "You are a helpful assistant, answer with the content of the attached file."),
                            new TextChatMessage("system", $"fileid://{request.FileId}"),
                            new TextChatMessage("user", request.Question),
                        ]
                    },
                    Parameters = new TextGenerationParameters
                    {
                        ResultFormat = "message",
                        IncrementalOutput = true
                    }
                },
                cancellationToken);
            await foreach (var chunk in stream.WithCancellation(cancellationToken))
            {
                var choice = chunk.Output.Choices is { Count: > 0 } choices ? choices[0] : null;
                onChunk(Serialize(new
                {
                    type = "delta",
                    content = choice?.Message?.Content,
                    usage = chunk.Usage is null
                        ? null
                        : new
                        {
                            inputTokens = chunk.Usage.InputTokens,
                            outputTokens = chunk.Usage.OutputTokens,
                            totalTokens = chunk.Usage.TotalTokens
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
}
