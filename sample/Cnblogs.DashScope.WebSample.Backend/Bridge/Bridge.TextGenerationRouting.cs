using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.WebSample.Backend;

// The text pages build one text generation request and stream it through here, whichever endpoint
// serves its model: the newer qwen models (qwen3.7-plus, qwen3.7-flash, the qwen3.8 and qwen4
// series) are served by the multimodal generation endpoint only, the text generation endpoint
// answers them with 400 "url error". The messages and the parameters are moved into the
// multimodal request, the chunks of both endpoints come back in one shape.
internal static partial class Bridge
{
    private static readonly string[] MultimodalModelPrefixes = ["qwen3.7-plus", "qwen3.7-flash", "qwen3.8", "qwen4"];

    private static bool IsMultimodalModel(string model)
        => MultimodalModelPrefixes.Any(prefix => model.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));

    private sealed record TextStreamUsage(
        int InputTokens,
        int OutputTokens,
        int? TotalTokens,
        int? ReasoningTokens,
        int? SearchCalls,
        int? CodeInterpreterCalls);

    /// <summary>One chunk of a streamed text answer, whichever endpoint produced it.</summary>
    private sealed record TextStreamChunk(
        string? Content,
        string? ReasoningContent,
        List<ToolCall>? ToolCalls,
        TextStreamUsage? Usage,
        DashScopeWebSearchInfo? SearchInfo,
        List<ToolInfoOutput>? ToolInfo,
        string RequestId);

    private static async Task StreamTextAsync(
        ModelRequest<TextGenerationInput, ITextGenerationParameters> request,
        Func<TextStreamChunk, Task> onChunk,
        CancellationToken cancellationToken)
    {
        if (IsMultimodalModel(request.Model))
        {
            var multimodalRequest = ToMultimodalRequest(request);
            await foreach (var chunk in Client.GetMultimodalGenerationStreamAsync(multimodalRequest, cancellationToken)
                               .WithCancellation(cancellationToken))
            {
                await onChunk(ToTextStreamChunk(chunk));
            }

            return;
        }

        await foreach (var chunk in Client.GetTextCompletionStreamAsync(request, cancellationToken)
                           .WithCancellation(cancellationToken))
        {
            await onChunk(ToTextStreamChunk(chunk));
        }
    }

    // The text moves into a text content, the role, the reasoning and the tool calls are the same
    // on both endpoints. The parameters the text pages set exist on both parameter classes.
    private static ModelRequest<MultimodalInput, IMultimodalParameters> ToMultimodalRequest(
        ModelRequest<TextGenerationInput, ITextGenerationParameters> request)
    {
        var parameters = request.Parameters;
        return new ModelRequest<MultimodalInput, IMultimodalParameters>
        {
            Model = request.Model,
            Input = new MultimodalInput
            {
                Messages = request.Input.Messages?
                    .Select(m => new MultimodalMessage(
                        m.Role,
                        MultimodalTextContents(m.Content.Text),
                        ReasoningContent: m.ReasoningContent,
                        ToolCalls: m.ToolCalls,
                        ToolCallId: m.ToolCallId))
                    .ToList()
            },
            Parameters = new MultimodalParameters
            {
                IncrementalOutput = true,
                Temperature = parameters?.Temperature,
                MaxTokens = parameters?.MaxTokens,
                EnableThinking = parameters?.EnableThinking,
                ResponseFormat = parameters?.ResponseFormat,
                EnableSearch = parameters?.EnableSearch,
                SearchOptions = parameters?.SearchOptions,
                Tools = parameters?.Tools,
                ToolChoice = parameters?.ToolChoice,
                ParallelToolCalls = parameters?.ParallelToolCalls,
                EnableCodeInterpreter = parameters?.EnableCodeInterpreter
            }
        };
    }

    private static IReadOnlyList<MultimodalMessageContent> MultimodalTextContents(string? text)
        => string.IsNullOrEmpty(text) ? [] : [MultimodalMessageContent.TextContent(text)];

    private static TextStreamChunk ToTextStreamChunk(ModelResponse<TextGenerationOutput, TextGenerationTokenUsage> chunk)
    {
        var choice = chunk.Output.Choices is { Count: > 0 } choices ? choices[0] : null;
        return new TextStreamChunk(
            choice?.Message?.Content.Text,
            choice?.Message?.ReasoningContent,
            choice?.Message?.ToolCalls,
            chunk.Usage is { } usage ? ToTextStreamUsage(usage) : null,
            chunk.Output.SearchInfo,
            chunk.Output.ToolInfo,
            chunk.RequestId);
    }

    private static TextStreamUsage ToTextStreamUsage(TextGenerationTokenUsage usage)
        => new(
            usage.InputTokens,
            usage.OutputTokens,
            usage.TotalTokens,
            usage.OutputTokensDetails?.ReasoningTokens,
            usage.Plugins?.Search?.Count,
            usage.Plugins?.CodeInterpreter?.Count);

    private static TextStreamChunk ToTextStreamChunk(ModelResponse<MultimodalOutput, MultimodalTokenUsage> chunk)
    {
        var choice = chunk.Output.Choices is { Count: > 0 } choices ? choices[0] : null;
        var text = choice?.Message is null ? null : string.Concat(choice.Message.Content.Select(c => c.Text));
        return new TextStreamChunk(
            string.IsNullOrEmpty(text) ? null : text,
            choice?.Message?.ReasoningContent,
            choice?.Message?.ToolCalls,
            chunk.Usage is { } usage ? ToTextStreamUsage(usage) : null,
            chunk.Output.SearchInfo,
            chunk.Output.ToolInfo,
            chunk.RequestId);
    }

    private static TextStreamUsage ToTextStreamUsage(MultimodalTokenUsage usage)
        => new(
            usage.InputTokens,
            usage.OutputTokens,
            usage.TotalTokens,
            usage.OutputTokensDetails?.ReasoningTokens,
            usage.Plugins?.Search?.Count,
            usage.Plugins?.CodeInterpreter?.Count);

    private static object? TextStreamUsageJson(TextStreamUsage? usage)
        => usage is null
            ? null
            : new
            {
                inputTokens = usage.InputTokens,
                outputTokens = usage.OutputTokens,
                totalTokens = usage.TotalTokens,
                reasoningTokens = usage.ReasoningTokens
            };
}
