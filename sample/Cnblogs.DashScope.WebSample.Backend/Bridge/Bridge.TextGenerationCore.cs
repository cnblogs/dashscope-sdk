using System.Runtime.InteropServices.JavaScript;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.WebSample.Backend.Models;

namespace Cnblogs.DashScope.WebSample.Backend;

internal static partial class Bridge
{
    /// <summary>
    /// Stream a structured (JSON) completion, each incremental chunk arrives through
    /// <paramref name="onChunk"/> as an event envelope. The request forces
    /// <c>response_format: json_object</c>; the optional schema travels inside the system
    /// prompt.
    /// Envelopes: <c>{ "type": "delta", "content", "usage", "requestId" }</c>,
    /// <c>{ "type": "done" }</c>, <c>{ "type": "cancelled" }</c>,
    /// <c>{ "type": "error", "message" }</c>.
    /// </summary>
    /// <param name="requestJson">
    /// <c>{ "model", "instruction", "input", "schema"?? }</c> — instruction is the system
    /// prompt, input the user text, schema an optional JSON schema string appended to the
    /// system prompt.
    /// </param>
    /// <param name="operationId">Cancellation handle, see <see cref="Cancel"/>.</param>
    /// <param name="onChunk">Called once per stream chunk with a JSON envelope.</param>
    [JSExport]
    internal static async Task GenerateStructuredOutputAsync(
        string requestJson,
        string operationId,
        [JSMarshalAs<JSType.Function<JSType.String>>] Action<string> onChunk)
    {
        var request = Deserialize<StructuredOutputRequestDto>(requestJson);
        var instruction = request.Schema is { Length: > 0 } schema
            ? $"{request.Instruction}\n输出必须严格符合以下 JSON Schema：\n{schema}"
            : request.Instruction;
        var modelRequest = TextCoreModelRequest(
            request.Model,
            [TextChatMessage.System(instruction), TextChatMessage.User(request.Input)],
            parameters => parameters.ResponseFormat = DashScopeResponseFormat.JsonObject);
        await TextCoreStreamAsync(modelRequest, operationId, onChunk);
    }

    /// <summary>
    /// Stream the continuation of an assistant prefix. The prefix is sent as the last message
    /// with <c>partial: true</c>, the model completes it (no thinking in this mode).
    /// Envelopes are the same as <see cref="GenerateStructuredOutputAsync"/>.
    /// </summary>
    /// <param name="requestJson">
    /// <c>{ "model", "prompt", "prefix", "temperature"?? }</c> — prompt is the user message,
    /// prefix the assistant text to continue.
    /// </param>
    /// <param name="operationId">Cancellation handle, see <see cref="Cancel"/>.</param>
    /// <param name="onChunk">Called once per stream chunk with a JSON envelope.</param>
    [JSExport]
    internal static async Task ContinuePrefixAsync(
        string requestJson,
        string operationId,
        [JSMarshalAs<JSType.Function<JSType.String>>] Action<string> onChunk)
    {
        var request = Deserialize<PrefixCompletionRequestDto>(requestJson);
        var modelRequest = TextCoreModelRequest(
            request.Model,
            [TextChatMessage.User(request.Prompt), TextChatMessage.Assistant(request.Prefix, partial: true)],
            parameters => parameters.Temperature = request.Temperature);
        await TextCoreStreamAsync(modelRequest, operationId, onChunk);
    }

    /// <summary>
    /// Stream an answer to a question with web search enabled. The search sources arrive as an
    /// extra event envelope before or while the answer streams.
    /// Envelopes: the delta/done/cancelled/error envelopes of the other streaming methods plus
    /// <c>{ "type": "event", "eventType": "search", "data": { "results": [{ "index",
    /// "title", "siteName", "icon", "url" }], "extra"?: [{ "tool", "result" }] }</c> and
    /// <c>{ "type": "event", "eventType": "searchUsage", "data": { "count" } }</c>.
    /// </summary>
    /// <param name="requestJson">
    /// <c>{ "model", "question", "strategy"? }</c> — strategy is the search strategy
    /// ("turbo", "standard" or "max", standard when omitted).
    /// </param>
    /// <param name="operationId">Cancellation handle, see <see cref="Cancel"/>.</param>
    /// <param name="onChunk">Called once per stream chunk with a JSON envelope.</param>
    [JSExport]
    internal static async Task SearchWebAsync(
        string requestJson,
        string operationId,
        [JSMarshalAs<JSType.Function<JSType.String>>] Action<string> onChunk)
    {
        var request = Deserialize<WebSearchRequestDto>(requestJson);
        var modelRequest = TextCoreModelRequest(
            request.Model,
            [TextChatMessage.User(request.Question)],
            parameters =>
            {
                parameters.EnableSearch = true;
                parameters.SearchOptions = new SearchOptions
                {
                    SearchStrategy = request.Strategy ?? "standard",
                    EnableSource = true,
                    EnableCitation = true
                };
            });
        await TextCoreStreamAsync(modelRequest, operationId, onChunk, withSearchInfo: true);
    }

    private static ModelRequest<TextGenerationInput, ITextGenerationParameters> TextCoreModelRequest(
        string model,
        List<TextChatMessage> messages,
        Action<TextGenerationParameters>? configure = null)
    {
        var parameters = new TextGenerationParameters
        {
            ResultFormat = "message",
            IncrementalOutput = true
        };
        configure?.Invoke(parameters);
        return new ModelRequest<TextGenerationInput, ITextGenerationParameters>
        {
            Model = model,
            Input = new TextGenerationInput { Messages = messages },
            Parameters = parameters
        };
    }

    private static async Task TextCoreStreamAsync(
        ModelRequest<TextGenerationInput, ITextGenerationParameters> request,
        string operationId,
        Action<string> onChunk,
        bool withSearchInfo = false)
    {
        var cancellationToken = BeginOperation(operationId);
        try
        {
            // the endpoint follows the model, see StreamTextAsync
            await StreamTextAsync(
                request,
                chunk =>
                {
                    if (withSearchInfo && chunk.SearchInfo is { } search)
                    {
                        onChunk(Serialize(new
                        {
                            type = "event",
                            eventType = "search",
                            data = TextCoreSearchData(search)
                        }));
                    }

                    onChunk(Serialize(new
                    {
                        type = "delta",
                        content = chunk.Content,
                        reasoning = chunk.ReasoningContent,
                        usage = TextStreamUsageJson(chunk.Usage),
                        requestId = chunk.RequestId
                    }));
                    if (chunk.Usage?.SearchCalls is { } searchCalls)
                    {
                        onChunk(Serialize(new
                        {
                            type = "event",
                            eventType = "searchUsage",
                            data = new { count = searchCalls }
                        }));
                    }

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

    private static object TextCoreSearchData(DashScopeWebSearchInfo search) => new
    {
        results = search.SearchResults
            .Select(r => new
            {
                index = r.Index,
                title = r.Title,
                siteName = r.SiteName,
                icon = r.Icon,
                url = r.Url
            })
            .ToList(),
        extra = search.ExtraToolInfo
            ?.Select(e => new { tool = e.Tool, result = e.Result })
            .ToList()
    };
}
