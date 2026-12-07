using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Cnblogs.DashScope.AI.Internals;
using Cnblogs.DashScope.Core;
using Microsoft.Extensions.AI;
using ChatMessage = Microsoft.Extensions.AI.ChatMessage;

namespace Cnblogs.DashScope.AI;

/// <summary>
/// <see cref="IChatClient" /> implemented with DashScope.
/// </summary>
/// <remarks>
/// A <see cref="HostedFileContent" /> of a system or user message is sent as a system message
/// (<c>fileid://{id}</c>) right before the message, read by the models qwen-long and qwen-doc-turbo
/// on the text generation endpoint; a request that goes to the multimodal generation endpoint
/// throws a <see cref="NotSupportedException" /> for it. A PDF passed inline (a <see cref="DataContent" />
/// or <see cref="UriContent" /> with the media type <c>application/pdf</c>) goes to the multimodal
/// generation endpoint as a file content, read by the models qwen4-max, qwen3.8-max, qwen3.8-flash,
/// qwen3.8-27b and kimi-k3.1-pro from a user message. Any other document, a PDF on the text
/// generation endpoint and a PDF outside a user message throw a <see cref="NotSupportedException" />:
/// upload the document first (see <see cref="DashScopeHostedFileClient" />) and pass its id as a
/// <see cref="HostedFileContent" />. A message of the developer role (<c>new ChatRole("developer")</c>)
/// is sent as a system message, the DashScope API knows no such role; a message of any other role
/// throws a <see cref="NotSupportedException" />. The <see cref="ChatMessage.AuthorName" /> of a
/// message is not sent: the DashScope API has no name for a message.
/// <para>
/// The tools of the options: a function (<see cref="AIFunctionDeclaration" />, e.g. an
/// <see cref="AIFunction" />) is sent as a function tool, a <see cref="HostedWebSearchTool" /> turns
/// the web search on and a <see cref="HostedCodeInterpreterTool" /> turns the code interpreter on,
/// the code the model had it run coming back as a <see cref="CodeInterpreterToolCallContent" /> whose
/// inputs carry the code as a <see cref="DataContent" /> of the media type text/x-python. Any other
/// hosted tool (<see cref="HostedMcpServerTool" />, <see cref="HostedFileSearchTool" />,
/// <see cref="HostedToolSearchTool" />, <see cref="HostedImageGenerationTool" />) has no counterpart
/// on the endpoints of DashScope and throws a <see cref="NotSupportedException" />.
/// </para>
/// <para>
/// A <see cref="TextReasoningContent" /> of an assistant message is sent back as the reasoning
/// content of the message, its <see cref="TextReasoningContent.ProtectedData" /> as the encrypted
/// content, whatever the model: the models that don't read it ignore it. Whether the model goes on
/// from that thinking is the model's decision, on by default for qwen4-max and the qwen3.8 series
/// and off for the others until the raw parameters set
/// <see cref="IThinkingParameter.PreserveThinking" /> (the GLM series ignores it while
/// <see cref="IThinkingParameter.ClearThinking" /> is on, the default of glm-5.3); where it is read
/// it counts as input tokens. The reasoning of an answer comes back as a
/// <see cref="TextReasoningContent" /> too: its text is the thinking, or the summary of it when the
/// model summarizes its thinking, the ciphertext of the complete thinking is its
/// <see cref="TextReasoningContent.ProtectedData" />, delivered in one update of its own while
/// streaming. <see cref="ChatOptions.Reasoning" />: <see cref="ReasoningOptions.Effort" /> turns the
/// thinking on and off and is sent as the reasoning effort in the vocabulary of the model
/// (<see cref="ModelReasoningEfforts" />), the extra high effort as the top level of the model,
/// <see cref="ReasoningOptions.Output" /> equal to <see cref="ReasoningOutput.Summary" /> asks the
/// models that summarize (<see cref="ThinkingSummaryModelPrefixes" />) for a summary, the other
/// values are not sent: <see cref="ReasoningOutput.Full" /> is what the service answers by default
/// and <see cref="ReasoningOutput.None" /> has no counterpart. The thinking budget goes into the
/// raw parameters.
/// </para>
/// <para>
/// The settings the options don't expose (thinking budget, the search options without a
/// <see cref="HostedWebSearchTool" /> ...) go into a <see cref="TextGenerationParameters" /> (text
/// generation endpoint) or <see cref="MultimodalParameters" /> (multimodal generation endpoint)
/// returned by <see cref="ChatOptions.RawRepresentationFactory" /> or passed as the <c>raw</c>
/// entry of <see cref="ChatOptions.AdditionalProperties" />. The members it leaves unset are
/// filled from the options, and the instance is never edited in place. On the text generation
/// endpoint <c>result_format</c> is always sent as <c>message</c>, the format the response is
/// read in.
/// </para>
/// </remarks>
public sealed partial class DashScopeChatClient : IChatClient
{
    private readonly IDashScopeClient _dashScopeClient;
    private readonly string _modelId;
    private readonly DashScopeChatClientOptions _options;
    private readonly DashScopeModelCache _modelCache;
    private readonly ChatClientMetadata _metadata;

    /// <summary>
    /// Initialize a new instance of the <see cref="DashScopeChatClient"/>.
    /// </summary>
    /// <param name="dashScopeClient">The DashScope client that sends the requests.</param>
    /// <param name="modelId">The model to use, <see cref="ChatOptions.ModelId"/> overrides it when set.</param>
    /// <param name="useVl">Whether to call the multimodal generation endpoint: <c>true</c> to call
    /// it for every request, <c>false</c> to call the text generation endpoint for every request.
    /// Leave the argument out to decide by the model of each request: the multimodal models (e.g.
    /// qwen3.5 / qwen3.6 series, qwen3.7-plus, qwen3.8-max, qwen3-vl-plus, gui-plus) go there, the
    /// other models go to the text generation endpoint.</param>
    public DashScopeChatClient(IDashScopeClient dashScopeClient, string modelId, bool useVl)
        : this(dashScopeClient, modelId, new DashScopeChatClientOptions(useVl), DashScopeModelCache.Instance)
    {
    }

    /// <summary>
    /// Initialize a new instance of the <see cref="DashScopeChatClient"/>.
    /// </summary>
    /// <param name="dashScopeClient">The DashScope client that sends the requests.</param>
    /// <param name="modelId">The model to use, <see cref="ChatOptions.ModelId"/> overrides it when set.</param>
    /// <param name="options">The endpoint to call and whether to look the models up in the model
    /// list of the service, <c>null</c> (or leave it out) to decide the endpoint by the model of
    /// each request without looking models up.</param>
    public DashScopeChatClient(
        IDashScopeClient dashScopeClient,
        string modelId,
        DashScopeChatClientOptions? options = null)
        : this(dashScopeClient, modelId, options, DashScopeModelCache.Instance)
    {
    }

    /// <summary>
    /// Initialize a new instance of the <see cref="DashScopeChatClient"/> with the cache of the
    /// models looked up in the model list.
    /// </summary>
    /// <param name="dashScopeClient">The DashScope client that sends the requests.</param>
    /// <param name="modelId">The model to use.</param>
    /// <param name="options">The endpoint to call and whether to look the models up in the model
    /// list of the service, <c>null</c> for the defaults.</param>
    /// <param name="modelCache">The cache of the looked up models, <see cref="DashScopeModelCache.Instance"/>
    /// in production.</param>
    internal DashScopeChatClient(
        IDashScopeClient dashScopeClient,
        string modelId,
        DashScopeChatClientOptions? options,
        DashScopeModelCache modelCache)
    {
        ArgumentNullException.ThrowIfNull(dashScopeClient);
        ArgumentNullException.ThrowIfNull(modelId);
        ArgumentNullException.ThrowIfNull(modelCache);

        _dashScopeClient = dashScopeClient;
        _modelId = modelId;
        _options = options ?? DashScopeChatClientOptions.Default;
        _modelCache = modelCache;
        _metadata = new ChatClientMetadata("dashscope", dashScopeClient.BaseAddress, modelId);
    }

    /// <inheritdoc />
    public async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> chatMessages,
        ChatOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var modelId = options?.ModelId ?? _modelId;
        if (await UseMultimodalAsync(options, modelId))
        {
            var parameters = ToMultimodalParameters(options);
            var messages = PrepareMessages(chatMessages, options, useVl: true);
            var response = await _dashScopeClient.GetMultimodalGenerationAsync(
                new ModelRequest<MultimodalInput, IMultimodalParameters>
                {
                    Input = new MultimodalInput
                    {
                        Messages = messages.SelectMany(ToMultimodalMessages)
                    },
                    Parameters = parameters,
                    Model = modelId
                },
                cancellationToken);

            var returnMessage = ToChatMessage(response.Output.Choices[0].Message);
            AddCitations(returnMessage, response.Output.SearchInfo, parameters.SearchOptions);
            AddCodeInterpreterCalls(returnMessage.Contents, response.Output.ToolInfo, response.RequestId);
            var completion = new ChatResponse(returnMessage)
            {
                RawRepresentation = response,
                ResponseId = response.RequestId,
                CreatedAt = DateTimeOffset.UtcNow,
                ModelId = modelId,
                FinishReason = ToFinishReason(response.Output.Choices[0].FinishReason),
                Usage = ToUsageDetails(response.Usage),
            };

            return completion;
        }
        else
        {
            var parameters = ToTextGenerationParameters(options);
            var messages = PrepareMessages(chatMessages, options, useVl: false);
            var input = new TextGenerationInput
            {
                Messages = messages.SelectMany(ToTextChatMessages),
            };
            var response = await _dashScopeClient.GetTextCompletionAsync(
                new ModelRequest<TextGenerationInput, ITextGenerationParameters>
                {
                    Input = input,
                    Model = modelId,
                    Parameters = parameters
                },
                cancellationToken);
            var returnMessage = ToChatMessage(response.Output.Choices![0].Message);
            AddCitations(returnMessage, response.Output.SearchInfo, parameters.SearchOptions);
            AddCodeInterpreterCalls(returnMessage.Contents, response.Output.ToolInfo, response.RequestId);
            var completion = new ChatResponse(returnMessage)
            {
                RawRepresentation = response,
                ResponseId = response.RequestId,
                CreatedAt = DateTimeOffset.UtcNow,
                ModelId = modelId,
                FinishReason = ToFinishReason(response.Output.Choices[0].FinishReason),
                Usage = ToUsageDetails(response.Usage),
            };

            return completion;
        }
    }

    /// <inheritdoc />
    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> chatMessages,
        ChatOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var modelId = options?.ModelId ?? _modelId;
        var useVl = await UseMultimodalAsync(options, modelId);
        var messages = PrepareMessages(chatMessages, options, useVl);

        ChatRole? streamedRole = null;
        ChatFinishReason? finishReason = null;
        string? completionId = null;
        DateTimeOffset? createdAt = null;
        List<DashScopeStreamingToolCall>? functionCallInfos = null;
        // DashScope reports the search results on every chunk (on the first one only with
        // search_options.prepend_search_result), each result is cited once
        List<DashScopeWebSearchResult>? searchResults = null;
        // every chunk repeats the tool info reported before it, a code interpreter call is surfaced
        // once, when the code it runs first shows up
        var reportedCodeInterpreterCalls = 0;

        // the answer while it streams when the citation markers are on: a marker may be split across
        // chunks, so the citations wait for the complete answer and point at its markers
        StringBuilder? answer;
        if (useVl)
        {
            var parameter = ToMultimodalParameters(options);
            parameter.IncrementalOutput = true;
            answer = HasCitationMarkers(parameter.SearchOptions) ? new StringBuilder() : null;
            var modelRequest = new ModelRequest<MultimodalInput, IMultimodalParameters>
            {
                Input = new MultimodalInput
                {
                    Messages = messages.SelectMany(ToMultimodalMessages)
                },
                Parameters = parameter,
                Model = modelId
            };
            var stream = _dashScopeClient.GetMultimodalGenerationStreamAsync(modelRequest, cancellationToken);
            await foreach (var response in stream)
            {
                streamedRole ??= ToChatRole(response.Output.Choices.FirstOrDefault()?.Message.Role);
                finishReason ??= ToFinishReason(response.Output.Choices[0].FinishReason);
                // the default frame the gateway opens some streams with carries no request id
                completionId ??= string.IsNullOrEmpty(response.RequestId) ? null : response.RequestId;
                createdAt ??= DateTimeOffset.UtcNow;

                var update = new ChatResponseUpdate
                {
                    ResponseId = completionId,
                    MessageId = response.RequestId,
                    CreatedAt = createdAt,
                    FinishReason = finishReason,
                    ModelId = modelId,
                    RawRepresentation = response,
                    Role = streamedRole
                };

                var firstMessage = response.Output.Choices.FirstOrDefault()?.Message;
                AddReasoning(update.Contents, firstMessage?.ReasoningContent, firstMessage?.EncryptedContent);
                AddTextIfAny(update, firstMessage?.Content.FirstOrDefault()?.Text);
                RecordToolCalls(firstMessage?.ToolCalls);
                RecordSearchResults(update, response.Output.SearchInfo);
                RecordCodeInterpreterCalls(update, response.Output.ToolInfo, response.RequestId);

                // DashScope reports cumulative usage on every chunk, surface it only on the
                // final chunk so downstream aggregators (UsageDetails.Add) don't double count.
                if (IsFinalChunk(response.Output.Choices[0].FinishReason))
                {
                    AddUsageIfAny(update, response.Usage);
                }

                yield return update;
            }
        }
        else
        {
            var parameters = ToTextGenerationParameters(options);
            parameters.IncrementalOutput = true;
            answer = HasCitationMarkers(parameters.SearchOptions) ? new StringBuilder() : null;
            var input = new TextGenerationInput
            {
                Messages = messages.SelectMany(ToTextChatMessages),
            };
            var stream = _dashScopeClient.GetTextCompletionStreamAsync(
                new ModelRequest<TextGenerationInput, ITextGenerationParameters>
                {
                    Input = input,
                    Model = modelId,
                    Parameters = parameters
                },
                cancellationToken);
            await foreach (var response in stream)
            {
                streamedRole ??= ToChatRole(response.Output.Choices?.FirstOrDefault()?.Message.Role);
                finishReason ??= ToFinishReason(response.Output.Choices?.FirstOrDefault()?.FinishReason);
                completionId ??= response.RequestId;
                createdAt ??= DateTimeOffset.UtcNow;

                var update = new ChatResponseUpdate
                {
                    ResponseId = response.RequestId,
                    MessageId = response.RequestId,
                    CreatedAt = createdAt,
                    FinishReason = finishReason,
                    ModelId = modelId,
                    RawRepresentation = response,
                    Role = streamedRole
                };

                var firstMessage = response.Output.Choices?.FirstOrDefault()?.Message;
                AddReasoning(update.Contents, firstMessage?.ReasoningContent, firstMessage?.EncryptedContent);
                AddTextIfAny(update, firstMessage?.Content.ToString());
                RecordToolCalls(firstMessage?.ToolCalls);
                RecordSearchResults(update, response.Output.SearchInfo);
                RecordCodeInterpreterCalls(update, response.Output.ToolInfo, response.RequestId);

                // DashScope reports cumulative usage on every chunk, surface it only on the
                // final chunk so downstream aggregators (UsageDetails.Add) don't double count.
                if (IsFinalChunk(response.Output.Choices?.FirstOrDefault()?.FinishReason))
                {
                    AddUsageIfAny(update, response.Usage);
                }

                yield return update;
            }
        }

        // streaming is over, the answer is complete: the citations that point at the markers of
        // the answer follow the text
        if (answer is { } text && searchResults is { Count: > 0 })
        {
            var citationUpdate = new ChatResponseUpdate
            {
                ResponseId = completionId,
                MessageId = completionId,
                CreatedAt = createdAt,
                FinishReason = finishReason,
                ModelId = modelId,
                Role = streamedRole,
            };
            AddCitations(GetCitationContent(citationUpdate.Contents), searchResults, text.ToString());
            yield return citationUpdate;
        }

        // streaming is over, now call the function if there is any
        if (functionCallInfos is { Count: > 0 })
        {
            var responseUpdate = new ChatResponseUpdate
            {
                ResponseId = completionId,
                MessageId = completionId,
                CreatedAt = createdAt,
                FinishReason = finishReason,
                ModelId = modelId,
                Role = streamedRole,
            };

            foreach (var functionCallInfo in functionCallInfos)
            {
                responseUpdate.Contents.Add(
                    ToFunctionCallContent(
                        functionCallInfo.Id ?? functionCallInfo.Index.ToString(),
                        functionCallInfo.Name,
                        functionCallInfo.Arguments.ToString()));
            }

            yield return responseUpdate;
        }

        yield break;

        void AddTextIfAny(ChatResponseUpdate update, string? t)
        {
            if (t is not null)
            {
                update.Contents.Add(new TextContent(t));
                answer?.Append(t);
            }
        }

        void RecordSearchResults(ChatResponseUpdate update, DashScopeWebSearchInfo? searchInfo)
        {
            if (searchInfo?.SearchResults is not { Count: > 0 } results)
            {
                return;
            }

            var newResults = results.Except(searchResults ?? []).ToList();
            if (newResults.Count == 0)
            {
                return;
            }

            (searchResults ??= []).AddRange(newResults);

            // with the citation markers on the citations wait for the complete answer, see AddCitations
            if (answer is null)
            {
                AddCitations(GetCitationContent(update.Contents), newResults, null);
            }
        }

        // every chunk carries the tool info reported before it again (the calls of a conversation
        // with several of them too), a call counts as new once its code is in
        void RecordCodeInterpreterCalls(ChatResponseUpdate update, List<ToolInfoOutput>? toolInfo, string requestId)
        {
            if (toolInfo is null)
            {
                return;
            }

            for (var i = reportedCodeInterpreterCalls; i < toolInfo.Count; i++)
            {
                // a call the service just started to report carries no code yet, its code follows
                // on a later chunk
                if (toolInfo[i].CodeInterpreter is not { } interpreter
                    || string.IsNullOrEmpty(interpreter.Code))
                {
                    continue;
                }

                update.Contents.Add(ToCodeInterpreterCall($"{requestId}:{i}", toolInfo[i]));
                reportedCodeInterpreterCalls = i + 1;
            }
        }

        void RecordToolCalls(List<ToolCall>? toolCalls)
        {
            if (toolCalls is null || toolCalls.Count == 0)
            {
                return;
            }

            foreach (var toolCall in toolCalls)
            {
                functionCallInfos ??= [];
                var functionCallInfo = functionCallInfos.LastOrDefault(x => x.Index == toolCall.Index);
                if (functionCallInfo is null || IsAnotherCall(functionCallInfo, toolCall))
                {
                    functionCallInfos.Add(
                        new DashScopeStreamingToolCall
                        {
                            Id = toolCall.Id,
                            Index = toolCall.Index,
                            Name = toolCall.Function.Name,
                            Arguments = new StringBuilder(toolCall.Function.Arguments)
                        });
                }
                else
                {
                    functionCallInfo.Arguments.Append(toolCall.Function.Arguments);
                }
            }
        }

        // DashScope streams the chunks of a tool call under the same index and puts the id on the
        // first chunk only (the rest carry an empty one). A chunk that carries another id under a
        // known index is therefore a whole new call the model sent without an index, appending it
        // would glue two arguments together.
        static bool IsAnotherCall(DashScopeStreamingToolCall functionCallInfo, ToolCall toolCall)
            => string.IsNullOrEmpty(toolCall.Id) == false
               && string.IsNullOrEmpty(functionCallInfo.Id) == false
               && functionCallInfo.Id != toolCall.Id;
    }

    /// <inheritdoc />
    public object? GetService(Type serviceType, object? serviceKey = null)
    {
        return
            serviceKey is not null ? null :
            serviceType == typeof(ChatClientMetadata) ? _metadata :
            serviceType == typeof(IDashScopeClient) ? _dashScopeClient :
            serviceType.IsInstanceOfType(this) ? this :
            null;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        // nothing to dispose.
    }

    private static ChatFinishReason? ToFinishReason(string? finishReason)
        => string.IsNullOrEmpty(finishReason)
            ? null
            : finishReason switch
            {
                "stop" => ChatFinishReason.Stop,
                "length" => ChatFinishReason.Length,
                "tool_calls" => ChatFinishReason.ToolCalls,
                "null" => null,
                _ => new ChatFinishReason(finishReason),
            };

    /// <summary>
    /// Whether the chunk is the final one of a streaming response. DashScope sets <c>finish_reason</c>
    /// of intermediate chunks to the literal string "null" and reports cumulative usage on every chunk.
    /// </summary>
    private static bool IsFinalChunk(string? finishReason) => finishReason is not null && finishReason != "null";

    private static void AddUsageIfAny(ChatResponseUpdate update, TextGenerationTokenUsage? usage)
        => AddUsageContent(update, ToUsageDetails(usage), usage);

    private static void AddUsageIfAny(ChatResponseUpdate update, MultimodalTokenUsage? usage)
        => AddUsageContent(update, ToUsageDetails(usage), usage);

    private static void AddUsageContent(ChatResponseUpdate update, UsageDetails? details, object? rawUsage)
    {
        if (details is null)
        {
            return;
        }

        update.Contents.Add(new UsageContent(details) { RawRepresentation = rawUsage });
    }

    private static UsageDetails? ToUsageDetails(MultimodalTokenUsage? usage)
    {
        if (usage is null)
        {
            return null;
        }

        var details = new UsageDetails
        {
            InputTokenCount = usage.InputTokens,
            OutputTokenCount = usage.OutputTokens,
            TotalTokenCount = usage.TotalTokens,
            // some responses (e.g. qwen-doc-turbo with doc urls) still report cached_tokens
            // flat on usage instead of inside prompt_tokens_details
            CachedInputTokenCount = usage.PromptTokensDetails?.CachedTokens ?? usage.CachedTokens,
            ReasoningTokenCount = usage.OutputTokensDetails?.ReasoningTokens,
            AdditionalCounts = []
        };

        var counts = details.AdditionalCounts;
        if (usage.InputTokensDetails is { } inputDetails)
        {
            const string inputTokensDetails = nameof(MultimodalTokenUsage.InputTokensDetails);
            AddCount(
                counts,
                $"{inputTokensDetails}.{nameof(MultimodalInputTokenDetails.ImageTokens)}",
                inputDetails.ImageTokens);
            AddCount(
                counts,
                $"{inputTokensDetails}.{nameof(MultimodalInputTokenDetails.VideoTokens)}",
                inputDetails.VideoTokens);
            AddCount(
                counts,
                $"{inputTokensDetails}.{nameof(MultimodalInputTokenDetails.TextTokens)}",
                inputDetails.TextTokens);
            AddCount(
                counts,
                $"{inputTokensDetails}.{nameof(MultimodalInputTokenDetails.AudioTokens)}",
                inputDetails.AudioTokens);
        }

        if (usage.OutputTokensDetails is { } outputDetails)
        {
            const string outputTokensDetails = nameof(MultimodalTokenUsage.OutputTokensDetails);
            AddCount(
                counts,
                $"{outputTokensDetails}.{nameof(MultimodalOutputTokenDetails.TextTokens)}",
                outputDetails.TextTokens);
        }

        AddCount(counts, nameof(MultimodalTokenUsage.ImageTokens), usage.ImageTokens);
        AddCount(counts, nameof(MultimodalTokenUsage.AudioTokens), usage.AudioTokens);
        AddCount(counts, nameof(MultimodalTokenUsage.VideoTokens), usage.VideoTokens);
        AddPluginUsages(counts, usage.Plugins);

        return details;
    }

    private static UsageDetails? ToUsageDetails(TextGenerationTokenUsage? usage)
    {
        if (usage is null)
        {
            return null;
        }

        var details = new UsageDetails
        {
            InputTokenCount = usage.InputTokens,
            OutputTokenCount = usage.OutputTokens,
            TotalTokenCount = usage.TotalTokens,
            // some responses (e.g. qwen-doc-turbo with doc urls) still report cached_tokens
            // flat on usage instead of inside prompt_tokens_details
            CachedInputTokenCount = usage.PromptTokensDetails?.CachedTokens ?? usage.CachedTokens,
            ReasoningTokenCount = usage.OutputTokensDetails?.ReasoningTokens,
            AdditionalCounts = []
        };

        var counts = details.AdditionalCounts;
        if (usage.OutputTokensDetails is { } outputDetails)
        {
            const string outputTokensDetails = nameof(TextGenerationTokenUsage.OutputTokensDetails);
            AddCount(
                counts,
                $"{outputTokensDetails}.{nameof(TextGenerationOutputTokenDetails.TextTokens)}",
                outputDetails.TextTokens);
        }

        AddPluginUsages(counts, usage.Plugins);
        return details;
    }

    /// <summary>
    /// Plugin usages are provider specific, the numeric counts go into <see cref="UsageDetails.AdditionalCounts"/>
    /// with "Plugins." prefixed keys; non-numeric fields stay in <c>RawRepresentation</c> only.
    /// </summary>
    private static void AddPluginUsages(AdditionalPropertiesDictionary<long> counts, DashScopePluginUsages? plugins)
    {
        if (plugins?.Search is { } search)
        {
            counts.Add("Plugins.Search.Count", search.Count);
        }

        if (plugins?.ImageSearch is { } imageSearch)
        {
            counts.Add("Plugins.ImageSearch.Count", imageSearch.Count);
        }

        if (plugins?.CodeInterpreter is { } codeInterpreter)
        {
            counts.Add("Plugins.CodeInterpreter.Count", codeInterpreter.Count);
        }

        if (plugins?.PdfPageParser is { } pdfPageParser)
        {
            counts.Add("Plugins.PdfPageParser.Count", pdfPageParser.Count);
        }
    }

    private static void AddCount(AdditionalPropertiesDictionary<long> counts, string key, int? value)
    {
        if (value is { } count)
        {
            counts.Add(key, count);
        }
    }

    /// <summary>
    /// Parses the arguments of a tool call. Blank arguments belong to a function without parameters.
    /// Unparsable ones (cut off by the token limit, chunks mixed up ...) do not fail the response,
    /// they come back as a <see cref="FunctionCallContent.Exception"/> for the caller to deal with,
    /// the way other M.E.AI providers (e.g. OpenAI) do.
    /// </summary>
    private static FunctionCallContent ToFunctionCallContent(string callId, string name, string? arguments)
        => string.IsNullOrEmpty(arguments)
            ? new FunctionCallContent(callId, name)
            : FunctionCallContent.CreateFromParsedArguments(
                arguments,
                callId,
                name,
                static json => JsonSerializer.Deserialize<IDictionary<string, object?>>(
                    json,
                    AIJsonUtilities.DefaultOptions));

    /// <summary>
    /// The code the model had the code interpreter run, a <see cref="CodeInterpreterToolCallContent" />
    /// whose inputs carry the code as a <see cref="DataContent" /> of the media type
    /// <c>text/x-python</c>. The service reports the code only, its execution result is part of the
    /// answer, so there is no <see cref="CodeInterpreterToolResultContent" /> to pair with; it names
    /// no call id either, one is made of the request id and the position of the call.
    /// </summary>
    private static CodeInterpreterToolCallContent ToCodeInterpreterCall(string callId, ToolInfoOutput toolInfo)
        => new(callId)
        {
            Inputs = [new DataContent(Encoding.UTF8.GetBytes(toolInfo.CodeInterpreter?.Code ?? string.Empty), "text/x-python")],
            RawRepresentation = toolInfo
        };

    /// <summary>
    /// Adds the code the model had the code interpreter run (see <see cref="ToCodeInterpreterCall" />):
    /// one content per entry of the tool info that carries code, the call named after the request id
    /// and the position of the entry.
    /// </summary>
    private static void AddCodeInterpreterCalls(
        IList<AIContent> contents,
        List<ToolInfoOutput>? toolInfo,
        string requestId)
    {
        if (toolInfo is null)
        {
            return;
        }

        for (var i = 0; i < toolInfo.Count; i++)
        {
            if (string.IsNullOrEmpty(toolInfo[i].CodeInterpreter?.Code) == false)
            {
                contents.Add(ToCodeInterpreterCall($"{requestId}:{i}", toolInfo[i]));
            }
        }
    }

    /// <summary>
    /// Adds the reasoning of an answer as a <see cref="TextReasoningContent" />: the reasoning content
    /// as its text (a summary when the model summarizes its thinking, see
    /// <see cref="IThinkingParameter.ThinkingDisplay" />), the ciphertext of the complete thinking as
    /// its <see cref="TextReasoningContent.ProtectedData" />, to send back with the message. An empty
    /// reasoning content is left out: it carries nothing, and leaving it out lets
    /// Microsoft.Extensions.AI coalesce a stream into the message the non-streaming answer gives.
    /// </summary>
    /// <param name="contents">The contents of the message or the update of the answer.</param>
    /// <param name="reasoning">The reasoning content of the answer, <c>null</c> or empty when it carries none.</param>
    /// <param name="encryptedContent">The encrypted complete thinking, <c>null</c> when the answer carries none.</param>
    private static void AddReasoning(IList<AIContent> contents, string? reasoning, string? encryptedContent)
    {
        if (string.IsNullOrEmpty(reasoning) && encryptedContent is null)
        {
            return;
        }

        contents.Add(new TextReasoningContent(reasoning ?? string.Empty) { ProtectedData = encryptedContent });
    }

    private static ChatMessage ToChatMessage(TextChatMessage message)
    {
        var returnMessage = new ChatMessage
        {
            RawRepresentation = message, Role = ToChatRole(message.Role).Value,
        };

        AddReasoning(returnMessage.Contents, message.ReasoningContent, message.EncryptedContent);

        if (string.IsNullOrEmpty(message.Content) == false)
        {
            returnMessage.Contents.Add(new TextContent(message.Content));
        }

        if (message.ToolCalls is { Count: > 0 })
        {
            message.ToolCalls.ForEach(call =>
            {
                var functionCallContent = ToFunctionCallContent(
                    call.Id ?? string.Empty,
                    call.Function.Name,
                    call.Function.Arguments);
                functionCallContent.RawRepresentation = call;
                returnMessage.Contents.Add(functionCallContent);
            });
        }

        return returnMessage;
    }

    private static ChatMessage ToChatMessage(MultimodalMessage message)
    {
        var returnMessage = new ChatMessage
        {
            RawRepresentation = message, Role = ToChatRole(message.Role).Value,
        };

        AddReasoning(returnMessage.Contents, message.ReasoningContent, message.EncryptedContent);

        foreach (var multimodalMessageContent in message.Content)
        {
            returnMessage.Contents.Add(new TextContent(multimodalMessageContent.Text));
        }

        if (message.ToolCalls != null)
        {
            foreach (var messageToolCall in message.ToolCalls)
            {
                returnMessage.Contents.Add(
                    ToFunctionCallContent(
                        messageToolCall.Id ?? messageToolCall.Index.ToString(),
                        messageToolCall.Function.Name,
                        messageToolCall.Function.Arguments));
            }
        }

        return returnMessage;
    }

    /// <summary>
    /// Adds the web search results the service reported as citations to the message: onto its first
    /// text content, or a dedicated one when there is none, the way other M.E.AI providers (e.g. OpenAI)
    /// surface the annotations of a message.
    /// </summary>
    private static void AddCitations(
        ChatMessage message,
        DashScopeWebSearchInfo? searchInfo,
        SearchOptions? searchOptions)
    {
        if (searchInfo?.SearchResults is not { Count: > 0 } results)
        {
            return;
        }

        var textContent = GetCitationContent(message.Contents);
        AddCitations(textContent, results, HasCitationMarkers(searchOptions) ? textContent.Text : null);
    }

    /// <summary>
    /// Whether the model puts the citation markers (see <see cref="CitationMarker"/>) into the answer.
    /// </summary>
    private static bool HasCitationMarkers(SearchOptions? searchOptions) => searchOptions?.EnableCitation == true;

    /// <summary>
    /// The text content the citations go onto: the first one of <paramref name="contents"/>, or a
    /// dedicated one when there is none.
    /// </summary>
    private static TextContent GetCitationContent(IList<AIContent> contents)
    {
        var textContent = contents.OfType<TextContent>().FirstOrDefault();
        if (textContent is null)
        {
            textContent = new TextContent(null);
            contents.Add(textContent);
        }

        return textContent;
    }

    /// <summary>
    /// Adds a <see cref="CitationAnnotation"/> for each search result onto <paramref name="textContent"/>.
    /// </summary>
    /// <param name="textContent">The text content the citations go onto.</param>
    /// <param name="results">The search results to cite.</param>
    /// <param name="textWithMarkers">The text carrying the citation markers (see <see cref="CitationMarker"/>):
    /// the markers of a search result become the annotated regions of its citation. Null for no regions.</param>
    private static void AddCitations(
        TextContent textContent,
        IReadOnlyList<DashScopeWebSearchResult> results,
        string? textWithMarkers)
    {
        // the position and the cited index of each marker
        List<(int Start, int Length, int Index)>? markers = null;
        if (textWithMarkers is not null)
        {
            markers = CitationMarker().Matches(textWithMarkers)
                .Select(m => (m.Index, m.Length, int.Parse(m.Groups[1].Value)))
                .ToList();
        }

        foreach (var result in results)
        {
            var citation = new CitationAnnotation
            {
                Title = result.Title,
                Url = Uri.TryCreate(result.Url, UriKind.Absolute, out var url) ? url : null,
                RawRepresentation = result
            };

            List<AnnotatedRegion>? regions = null;
            foreach (var (start, length, index) in markers ?? [])
            {
                if (index == result.Index)
                {
                    (regions ??= []).Add(new TextSpanAnnotatedRegion { StartIndex = start, EndIndex = start + length });
                }
            }

            citation.AnnotatedRegions = regions;
            (textContent.Annotations ??= []).Add(citation);
        }
    }

    [return: NotNullIfNotNull(nameof(role))]
    private static ChatRole? ToChatRole(string? role)
        => role switch
        {
            DashScopeRoleNames.System => ChatRole.System,
            DashScopeRoleNames.User => ChatRole.User,
            DashScopeRoleNames.Assistant => ChatRole.Assistant,
            DashScopeRoleNames.Tool => ChatRole.Tool,
            null => null,
            _ => new ChatRole(role),
        };

    /// <summary>
    /// Maps the options onto the parameters of the multimodal generation endpoint, see
    /// <see cref="ToParameters{TParameters}" />.
    /// </summary>
    /// <param name="options">The options of the request.</param>
    /// <returns>The parameters the request is sent with.</returns>
    private MultimodalParameters ToMultimodalParameters(ChatOptions? options)
        => ToParameters<MultimodalParameters>(options);

    /// <summary>
    /// Prepends <see cref="ChatOptions.Instructions"/> as a system message, matching how other
    /// M.E.AI providers (e.g. OpenAI) turn instructions into a leading system chat message.
    /// Blank instructions are skipped.
    /// </summary>
    private static IEnumerable<ChatMessage> WithInstructions(
        IEnumerable<ChatMessage> chatMessages,
        ChatOptions? options)
    {
        if (options?.Instructions is { } instructions && string.IsNullOrWhiteSpace(instructions) == false)
        {
            yield return new ChatMessage(ChatRole.System, instructions);
        }

        foreach (var chatMessage in chatMessages)
        {
            yield return chatMessage;
        }
    }

    /// <summary>
    /// The messages of the request with the instructions of <paramref name="options" /> in front,
    /// a developer message turned into a system message, after the contents the endpoint of the
    /// request cannot carry were rejected.
    /// </summary>
    /// <exception cref="NotSupportedException">Throws when a message carries a document inline, a
    /// hosted file on the multimodal generation endpoint (see <see cref="EnsureSupportedContents" />),
    /// or a role the DashScope API does not know (see <see cref="EnsureSupportedRole" />).</exception>
    private static List<ChatMessage> PrepareMessages(IEnumerable<ChatMessage> chatMessages, ChatOptions? options, bool useVl)
    {
        var messages = WithInstructions(chatMessages, options).Select(EnsureSupportedRole).ToList();
        EnsureSupportedContents(messages, useVl);
        return messages;
    }

    /// <summary>
    /// Rejects the roles the DashScope API does not know instead of dropping the messages silently:
    /// both endpoints answer them with <c>Role must be in ["user", "assistant", "system", "function",
    /// "plugin", "tool"]</c>. A developer message is not among them. The role is the one OpenAI's
    /// reasoning models read in place of a system message, Microsoft.Extensions.AI passes it on as a
    /// custom role. It carries instructions like a system message, so it is sent as one.
    /// </summary>
    /// <exception cref="NotSupportedException">Throws when the role is neither system, user,
    /// assistant, tool nor developer.</exception>
    private static ChatMessage EnsureSupportedRole(ChatMessage message)
    {
        if (message.Role == ChatRole.System || message.Role == ChatRole.User
            || message.Role == ChatRole.Assistant || message.Role == ChatRole.Tool)
        {
            return message;
        }

        if (message.Role == DeveloperRole)
        {
            return new ChatMessage(ChatRole.System, message.Contents)
            {
                AuthorName = message.AuthorName,
                RawRepresentation = message.RawRepresentation,
                AdditionalProperties = message.AdditionalProperties
            };
        }

        throw new NotSupportedException(
            $"The role '{message.Role.Value}' is not supported: the chat client sends system, user, assistant"
            + " and tool messages, and a developer message as a system message.");
    }

    /// <summary>
    /// Rejects the contents an endpoint cannot carry instead of dropping them silently: a hosted
    /// file on the multimodal generation endpoint, a PDF on the text generation endpoint or outside
    /// a user message, and any other document on both endpoints. The multimodal generation endpoint
    /// reads a PDF inline (<see cref="MultimodalMessageContent.FileUrl" /> and
    /// <see cref="MultimodalMessageContent.FileData" />) with the models qwen4-max, qwen3.8-max,
    /// qwen3.8-flash, qwen3.8-27b and kimi-k3.1-pro, from a user message only: it answers a PDF in
    /// a system message with <c>An incorrect modal `file` was entered ... in the wrong position</c>
    /// and any other document with <c>Input file must be a valid PDF</c>. Only the text generation
    /// endpoint reads a hosted file (see <see cref="ToTextChatMessages" />), the multimodal one
    /// accepts the message and ignores the file.
    /// </summary>
    /// <exception cref="NotSupportedException">Throws when a system or user message carries such a content.</exception>
    private static void EnsureSupportedContents(List<ChatMessage> messages, bool useVl)
    {
        foreach (var message in messages)
        {
            // a message with a raw representation is sent as it is, its contents are not read
            if (message.RawRepresentation is TextChatMessage or MultimodalMessage
                || (message.Role == ChatRole.System || message.Role == ChatRole.User) == false)
            {
                continue;
            }

            foreach (var content in message.Contents)
            {
                if (GetInlineDocumentMediaType(content) is { } mediaType)
                {
                    var pdf = IsPdf(mediaType);
                    if (useVl && pdf && message.Role == ChatRole.User)
                    {
                        // the multimodal generation endpoint reads it
                        continue;
                    }

                    if (useVl)
                    {
                        // a PDF of a user message is read, one of a system message is refused by the service
                        throw new NotSupportedException(
                            pdf
                                ? "A PDF is read from a user message only, the multimodal generation endpoint refuses it in a"
                                + " system message (An incorrect modal `file` was entered ... in the wrong position)."
                                : $"The multimodal generation endpoint reads images, videos, audio and PDF inline, but not a"
                                + $" document of media type {mediaType} (Input file must be a valid PDF). Upload it with the"
                                + " hosted file client (AsHostedFileClient) and pass its id as a HostedFileContent to a chat"
                                + " client of the text generation endpoint: the models qwen-long and qwen-doc-turbo read the file.");
                    }

                    throw new NotSupportedException(
                        pdf
                            ? $"The text generation endpoint reads no PDF inline (media type: {mediaType}). Call the chat"
                            + " client with a model of the multimodal API to read it (qwen4-max, qwen3.8-max, qwen3.8-flash,"
                            + " qwen3.8-27b, kimi-k3.1-pro), or upload it with the hosted file client (AsHostedFileClient)"
                            + " and pass its id as a HostedFileContent, which the models qwen-long and qwen-doc-turbo read."
                            : $"The text generation endpoint reads no document inline (media type: {mediaType}). Upload it"
                            + " with the hosted file client (AsHostedFileClient) and pass its id as a HostedFileContent:"
                            + " the models qwen-long and qwen-doc-turbo read the file.");
                }

                if (useVl && content is HostedFileContent)
                {
                    throw new NotSupportedException(
                        "A HostedFileContent is read by the text generation endpoint only (the models qwen-long and"
                        + " qwen-doc-turbo), the multimodal generation endpoint ignores the file. Call the chat client"
                        + " with one of these models.");
                }
            }
        }
    }

    /// <summary>
    /// The media type of a document, i.e. of anything but an image, a video or an audio
    /// (<see cref="InlineTopLevelTypes" />); <see langword="null" /> for any other content.
    /// </summary>
    private static string? GetInlineDocumentMediaType(AIContent content)
    {
        var mediaType = content switch
        {
            DataContent data => data.MediaType,
            UriContent uri => uri.MediaType,
            _ => null
        };
        if (mediaType is null)
        {
            return null;
        }

        var separator = mediaType.IndexOf('/');
        var topLevelType = separator < 0 ? mediaType : mediaType[..separator];
        return InlineTopLevelTypes.Any(type => string.Equals(type, topLevelType, StringComparison.OrdinalIgnoreCase))
            ? null
            : mediaType;
    }

    private static bool IsPdf(string? mediaType)
        => mediaType != null && mediaType.StartsWith(PdfMediaType, StringComparison.OrdinalIgnoreCase);

    private IEnumerable<MultimodalMessage> ToMultimodalMessages(ChatMessage from)
    {
        if (from.Role == ChatRole.System || from.Role == ChatRole.User)
        {
            if (from.RawRepresentation is MultimodalMessage raw)
            {
                yield return raw;
            }
            else
            {
                // the roles go out in lower case: the service matches them case sensitively (System is
                // answered with the role error), Microsoft.Extensions.AI compares them without regard to case
                var contents = ToMultimodalMessageContents(from.Contents);
                yield return from.Role == ChatRole.System
                    ? MultimodalMessage.System(contents)
                    : MultimodalMessage.User(contents);
            }
        }
        else if (from.Role == ChatRole.Tool)
        {
            foreach (var content in from.Contents)
            {
                if (content is not FunctionResultContent resultContent)
                {
                    continue;
                }

                var result = resultContent.Result as string;
                if (result is null && resultContent.Result is not null)
                {
                    try
                    {
                        result = JsonSerializer.Serialize(resultContent.Result, AIJsonUtilities.DefaultOptions);
                    }
                    catch (NotSupportedException)
                    {
                        // If the type can't be serialized, skip it.
                    }
                }

                var contents = result is null
                    ? []
                    : new List<MultimodalMessageContent>() { MultimodalMessageContent.TextContent(result) };
                yield return MultimodalMessage.Tool(contents, resultContent.CallId);
            }
        }
        else if (from.Role == ChatRole.Assistant)
        {
            // the service reads a document from a user message only
            var contents = ToMultimodalMessageContents(from.Contents, mapDocuments: false);
            var functionCall = from.Contents
                .OfType<FunctionCallContent>()
                .Select((c, i) => new ToolCall(
                    c.CallId,
                    "function",
                    i,
                    new FunctionCall(c.Name, JsonSerializer.Serialize(c.Arguments, AIJsonUtilities.DefaultOptions))))
                .ToList();
            var reasoning = ToReasoning(from.Contents);
            yield return MultimodalMessage.Assistant(
                contents,
                reasoningContent: reasoning.ReasoningContent,
                toolCalls: functionCall.Count > 0 ? functionCall : null,
                encryptedContent: reasoning.EncryptedContent);
        }
    }

    /// <summary>
    /// Maps the contents onto the multimodal generation endpoint. A PDF (<see cref="IsPdf" />) is
    /// sent as a file content: the bytes as <c>file_data</c> with the name of the content (the
    /// documentation of the service requires one), a url as <c>file_url</c>.
    /// </summary>
    private List<MultimodalMessageContent> ToMultimodalMessageContents(IList<AIContent> contents, bool mapDocuments = true)
    {
        var mapped = new List<MultimodalMessageContent>();
        foreach (var aiContent in contents)
        {
            var content = aiContent switch
            {
                { RawRepresentation: MultimodalMessageContent raw } => raw,
                TextContent text => MultimodalMessageContent.TextContent(text.Text),
                DataContent { Data.Length: > 0 } data when mapDocuments && IsPdf(data.MediaType) =>
                    MultimodalMessageContent.FileContent(data.Data.Span, data.Name ?? DefaultPdfFileName),
                UriContent uri when mapDocuments && IsPdf(uri.MediaType) => MultimodalMessageContent.FileContent(
                    uri.Uri.AbsoluteUri),
                DataContent { Data.Length: > 0 } data when data.HasTopLevelMediaType("image") =>
                    MultimodalMessageContent.ImageContent(
                        data.Data.Span,
                        data.MediaType ?? throw new InvalidOperationException("image media type should not be null")),
                DataContent { Uri: { } uri } data when data.HasTopLevelMediaType("image") =>
                    MultimodalMessageContent.ImageContent(uri),
                DataContent { Uri: { } uri } data when data.HasTopLevelMediaType("video") => MultimodalMessageContent
                    .VideoContent(uri),
                UriContent uri when uri.HasTopLevelMediaType("image") => MultimodalMessageContent.ImageContent(
                    uri.Uri.AbsoluteUri),
                DataContent { Data.Length: > 0 } data when data.HasTopLevelMediaType("audio") =>
                    MultimodalMessageContent.AudioContent(
                        data.Data.Span,
                        data.MediaType ?? throw new InvalidOperationException("audio media type should not be null")),
                DataContent { Uri: { } uri } data when data.HasTopLevelMediaType("audio") =>
                    MultimodalMessageContent.AudioContent(uri),
                UriContent uri when uri.HasTopLevelMediaType("audio") => MultimodalMessageContent.AudioContent(
                    uri.Uri.AbsoluteUri),
                _ => null
            };
            if (content is not null)
            {
                mapped.Add(content);
            }
        }

        if (mapped.Count == 0)
        {
            mapped.Add(MultimodalMessageContent.TextContent(string.Empty));
        }

        return mapped;
    }

    /// <summary>
    /// Maps the messages onto the text generation endpoint. A <see cref="HostedFileContent" /> of a
    /// system or user message becomes a system message of its own right before the message, as
    /// <c>fileid://{id}</c>: the service only injects the file into the context from a system message,
    /// in a user message the model sees the id as text and answers that it cannot access the file.
    /// Only the models qwen-long and qwen-doc-turbo read a hosted file, the others ignore it.
    /// The roles go out in lower case: the service matches them case sensitively (<c>System</c> is
    /// answered with the role error), Microsoft.Extensions.AI compares them without regard to case.
    /// </summary>
    private IEnumerable<TextChatMessage> ToTextChatMessages(ChatMessage from)
    {
        if (from.Role == ChatRole.System || from.Role == ChatRole.User)
        {
            if (from.RawRepresentation is TextChatMessage text)
            {
                yield return text;
            }
            else
            {
                var fileIds = from.Contents
                    .OfType<HostedFileContent>()
                    .Select(content => new DashScopeFileId(content.FileId))
                    .ToList();
                if (fileIds.Count > 0)
                {
                    yield return TextChatMessage.File(fileIds);
                }

                var role = from.Role == ChatRole.System ? DashScopeRoleNames.System : DashScopeRoleNames.User;
                yield return new TextChatMessage(role, from.Text);
            }
        }
        else if (from.Role == ChatRole.Tool)
        {
            foreach (var content in from.Contents)
            {
                if (content is FunctionResultContent resultContent)
                {
                    var result = resultContent.Result as string;
                    if (result is null && resultContent.Result is not null)
                    {
                        try
                        {
                            result = JsonSerializer.Serialize(resultContent.Result, AIJsonUtilities.DefaultOptions);
                        }
                        catch (NotSupportedException)
                        {
                            // If the type can't be serialized, skip it.
                        }
                    }

                    yield return TextChatMessage.Tool(result ?? string.Empty, resultContent.CallId);
                }
            }
        }
        else if (from.Role == ChatRole.Assistant)
        {
            var functionCall = from.Contents
                .OfType<FunctionCallContent>()
                .Select((c, i) => new ToolCall(
                    c.CallId,
                    "function",
                    i,
                    new FunctionCall(c.Name, JsonSerializer.Serialize(c.Arguments, AIJsonUtilities.DefaultOptions))))
                .ToList();

            // function all array must be null when empty
            // <400> InternalError.Algo.InvalidParameter: Empty tool_calls is not supported in message
            var reasoning = ToReasoning(from.Contents);
            yield return TextChatMessage.Assistant(
                from.Text,
                reasoningContent: reasoning.ReasoningContent,
                toolCalls: functionCall.Count > 0 ? functionCall : null,
                encryptedContent: reasoning.EncryptedContent);
        }
    }

    /// <summary>
    /// The reasoning of an assistant message of the history, sent back with it: the texts of its
    /// <see cref="TextReasoningContent" /> joined (the reasoning streams as several updates) and
    /// the ciphertext of the first one carrying <see cref="TextReasoningContent.ProtectedData" />.
    /// </summary>
    /// <param name="contents">The contents of the assistant message.</param>
    /// <returns>The reasoning content and the encrypted complete thinking, each <c>null</c> when there is none.</returns>
    private static (string? ReasoningContent, string? EncryptedContent) ToReasoning(IEnumerable<AIContent> contents)
    {
        var reasoning = new StringBuilder();
        string? encryptedContent = null;
        foreach (var content in contents.OfType<TextReasoningContent>())
        {
            if (string.IsNullOrEmpty(content.Text) == false)
            {
                reasoning.Append(content.Text);
            }

            encryptedContent ??= content.ProtectedData;
        }

        return (reasoning.Length > 0 ? reasoning.ToString() : null, encryptedContent);
    }

    /// <summary>
    /// Maps the options onto the parameters of the text generation endpoint, the way
    /// <see cref="ToMultimodalParameters" /> does for the multimodal generation endpoint. The
    /// response is read in the message format, so <see cref="TextGenerationParameters.ResultFormat" />
    /// is always <c>message</c>, whatever the raw parameters name.
    /// </summary>
    /// <param name="options">The options of the request.</param>
    /// <returns>The parameters the request is sent with.</returns>
    private TextGenerationParameters ToTextGenerationParameters(ChatOptions? options)
    {
        var parameters = ToParameters<TextGenerationParameters>(options);
        parameters.ResultFormat = "message";
        return parameters;
    }

    /// <summary>
    /// The parameters of a request. The raw parameters of the options (see <see cref="GetRaw{T}" />)
    /// are copied first, then the options fill the members the copy leaves unset, the way other
    /// M.E.AI providers (e.g. OpenAI) do. The copy keeps the settings of the request out of the raw
    /// instance, so one handed to several requests is never edited in place, not even in the
    /// objects it references.
    /// </summary>
    /// <param name="options">The options of the request.</param>
    /// <returns>The parameters the request is sent with.</returns>
    private TParameters ToParameters<TParameters>(ChatOptions? options)
        where TParameters : class,
            IProbabilityParameter,
            IPenaltyParameter,
            IMaxTokenParameter,
            IStopTokenParameter,
            ISeedParameter,
            IStructuredOutputParameter,
            IThinkingParameter,
            IFunctionCallParameter,
            IWebSearchParameter,
            ICodeInterpreterParameter,
            new()
    {
        var raw = GetRaw<TParameters>(options);
        var parameters = Copy(raw) ?? new TParameters();
        if (options is null)
        {
            return parameters;
        }

        MapFromChatOptions((IProbabilityParameter)parameters, options);
        MapFromChatOptions((IPenaltyParameter)parameters, options);
        MapFromChatOptions((IMaxTokenParameter)parameters, options);
        MapFromChatOptions((IStopTokenParameter)parameters, options);
        MapFromChatOptions((ISeedParameter)parameters, options);
        MapFromChatOptions((IStructuredOutputParameter)parameters, options);
        MapFromChatOptions((IThinkingParameter)parameters, options);
        MapFromChatOptions((IFunctionCallParameter)parameters, options);
        MapFromChatOptions((IWebSearchParameter)parameters, options);
        MapFromChatOptions((ICodeInterpreterParameter)parameters, options);
        return parameters;
    }

    /// <summary>
    /// The raw parameters of the options: the ones of <see cref="ChatOptions.RawRepresentationFactory" />,
    /// or the <c>raw</c> entry of <see cref="ChatOptions.AdditionalProperties" />. The parameters
    /// are typed by the endpoint of the request, so an object of the other type is left out.
    /// </summary>
    /// <param name="options">The options of the request.</param>
    /// <returns>The raw parameters of the endpoint of the request, <c>null</c> when it names none.</returns>
    private T? GetRaw<T>(ChatOptions? options)
        where T : class
        => options?.RawRepresentationFactory?.Invoke(this) as T
           ?? options?.AdditionalProperties?.GetValueOrDefault("raw") as T;

    /// <summary>
    /// Copies an object of the SDK through its json form.
    /// </summary>
    /// <param name="value">The object to copy.</param>
    /// <returns>A copy of the object carrying the same json form, <c>null</c> for <c>null</c>.</returns>
    private static T? Copy<T>(T? value)
        where T : class
        => value is null
            ? null
            : JsonSerializer.Deserialize<T>(
                JsonSerializer.Serialize(value, DashScopeDefaults.SerializationOptions),
                DashScopeDefaults.SerializationOptions);

    /// <summary>
    /// Resolves whether <see cref="ChatOptions.MaxOutputTokens"/> is sent as <c>max_completion_tokens</c>.
    /// Defaults to models on the whitelist and can be overridden via the "useMaxCompletionTokens"
    /// additional property.
    /// </summary>
    private static bool UseMaxCompletionTokens(ChatOptions? options, string modelId)
    {
        var raw = options?.AdditionalProperties?.GetValueOrDefault("useMaxCompletionTokens")?.ToString();
        if (string.IsNullOrEmpty(raw) == false)
        {
            return string.Equals(raw, "true", StringComparison.OrdinalIgnoreCase);
        }

        return MaxCompletionTokenModelPrefixes.Any(prefix => modelId.StartsWith(
            prefix,
            StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Resolves whether the request goes to the multimodal generation endpoint. The "useVl"
    /// additional property and <see cref="DashScopeChatClientOptions.UseVl"/> win over everything
    /// else, and no model is looked up then. Without them the model looked up in the model list of
    /// the service decides when <see cref="DashScopeChatClientOptions.AutoSyncModelList"/> is on,
    /// and the model prefixes known to this SDK decide for the rest: the option is off, the model
    /// was not looked up, or the service does not list it.
    /// </summary>
    private async Task<bool> UseMultimodalAsync(ChatOptions? options, string modelId)
    {
        var raw = options?.AdditionalProperties?.GetValueOrDefault("useVl")?.ToString();
        if (string.IsNullOrEmpty(raw) == false)
        {
            return string.Equals(raw, "true", StringComparison.OrdinalIgnoreCase);
        }

        if (_options.UseVl.HasValue)
        {
            return _options.UseVl.Value;
        }

        if (_options.AutoSyncModelList)
        {
            var model = await _modelCache.GetModelAsync(_dashScopeClient, modelId);
            if (model != null)
            {
                return IsMultimodal(model);
            }
        }

        return MultimodalModelPrefixes.Any(prefix => modelId.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Whether a model of the model list is served by the multimodal generation endpoint: the
    /// models hosted by Bailian that understand images (the "VU" and "Multimodal-Omni"
    /// capabilities). The models supplied directly by third parties are served by the text
    /// generation endpoint even when they understand images.
    /// </summary>
    private static bool IsMultimodal(DashScopeModel model)
        => model.InferenceProvider == "aliyun-bailian"
           && (model.Capabilities.Contains("VU") || model.Capabilities.Contains("Multimodal-Omni"));

    /// <summary>
    /// Resolves whether <see cref="ChatResponseFormatJson.Schema"/> should be sent as <c>json_schema</c>.
    /// Defaults to models on the whitelist and can be overridden via the "useJsonSchema" additional property.
    /// </summary>
    private static bool UseJsonSchema(ChatOptions? options, string modelId)
    {
        var raw = options?.AdditionalProperties?.GetValueOrDefault("useJsonSchema")?.ToString();
        if (string.IsNullOrEmpty(raw) == false)
        {
            return string.Equals(raw, "true", StringComparison.OrdinalIgnoreCase);
        }

        return JsonSchemaModelPrefixes.Any(prefix => modelId.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Resolves whether <see cref="ReasoningOutput.Summary" /> asks the model for a summary of its
    /// thinking (<c>thinking_display: summarized</c>): for the models of the whitelist only, the
    /// others don't summarize and one of them even refuses the parameter. The raw parameters naming
    /// a <see cref="IThinkingParameter.ThinkingDisplay" /> are sent as they are.
    /// </summary>
    private static bool UseThinkingSummary(string modelId)
        => ThinkingSummaryModelPrefixes.Any(prefix => modelId.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));

    // the options fill the members the parameters leave unset, a member the raw parameters set is
    // sent as it is
    private static void MapFromChatOptions(IProbabilityParameter parameters, ChatOptions options)
    {
        parameters.Temperature ??= options.Temperature;
        parameters.TopP ??= options.TopP;
        parameters.TopK ??= options.TopK;
    }

    private static void MapFromChatOptions(IPenaltyParameter parameters, ChatOptions options)
    {
        parameters.RepetitionPenalty ??= options.FrequencyPenalty;
        parameters.PresencePenalty ??= options.PresencePenalty;
    }

    private void MapFromChatOptions(IMaxTokenParameter parameters, ChatOptions options)
    {
        // the limit the raw parameters name, in either form, is the one that counts
        if (parameters.MaxTokens is not null || parameters.MaxCompletionTokens is not null)
        {
            return;
        }

        // max_completion_tokens limits the reasoning output and the answer together, but only the
        // models of the whitelist read it, the others silently ignore it and read max_tokens only
        if (UseMaxCompletionTokens(options, options.ModelId ?? _modelId))
        {
            parameters.MaxCompletionTokens = options.MaxOutputTokens;
        }
        else
        {
            parameters.MaxTokens = options.MaxOutputTokens;
        }
    }

    private static void MapFromChatOptions(IStopTokenParameter parameters, ChatOptions options)
    {
        parameters.Stop ??= options.StopSequences == null ? null : new TextGenerationStop(options.StopSequences);
    }

    private static void MapFromChatOptions(ISeedParameter parameters, ChatOptions options)
    {
        parameters.Seed ??= (ulong?)options.Seed;
    }

    private void MapFromChatOptions(IStructuredOutputParameter parameters, ChatOptions options)
    {
        var useJsonSchema = UseJsonSchema(options, options.ModelId ?? _modelId);
        parameters.ResponseFormat ??= ToDashScopeResponseFormat(options.ResponseFormat, useJsonSchema);
    }

    private void MapFromChatOptions(IThinkingParameter parameters, ChatOptions options)
    {
        parameters.EnableThinking ??= options.Reasoning?.Effort switch
        {
            null => null,
            ReasoningEffort.None => false,
            _ => true
        };
        parameters.ReasoningEffort ??= ToReasoningEffort(options.Reasoning?.Effort, options.ModelId ?? _modelId);

        // Full is what the service answers by default and None has no counterpart, neither is sent
        parameters.ThinkingDisplay ??= options.Reasoning?.Output switch
        {
            ReasoningOutput.Summary when UseThinkingSummary(options.ModelId ?? _modelId) => "summarized",
            _ => null
        };
    }

    /// <summary>
    /// Maps the effort to a reasoning effort of the model (<see cref="ModelReasoningEfforts" />):
    /// the effort takes the level of its name or, when the model doesn't have it, the next one up;
    /// the extra high effort takes the top level of the model, <c>max</c> for the models that have
    /// it and <c>xhigh</c> for the others. The models outside the table are sent the names of the
    /// efforts.
    /// </summary>
    /// <param name="effort">The effort of the options; <c>null</c> and <see cref="ReasoningEffort.None" />
    /// name no reasoning effort.</param>
    /// <param name="modelId">The model of the request.</param>
    /// <returns>The value of <c>reasoning_effort</c>, <c>null</c> when the effort names none.</returns>
    private static string? ToReasoningEffort(ReasoningEffort? effort, string modelId)
    {
        if (effort is null or ReasoningEffort.None)
        {
            return null;
        }

        var modelEfforts = ModelReasoningEfforts
            .FirstOrDefault(entry => modelId.StartsWith(entry.Prefix, StringComparison.OrdinalIgnoreCase))
            .Efforts ?? ["low", "medium", "high", "xhigh"];

        // the level the effort names; nothing is above the extra high effort, which is why it is max
        var name = effort switch
        {
            ReasoningEffort.Low => "low",
            ReasoningEffort.Medium => "medium",
            ReasoningEffort.High => "high",
            _ => "max"
        };

        // the level of that name, or the next one up the model has; the top level when there is none
        var wanted = Array.IndexOf(ReasoningEffortNames, name);
        return modelEfforts.SkipWhile(level => Array.IndexOf(ReasoningEffortNames, level) < wanted).FirstOrDefault()
            ?? modelEfforts[^1];
    }

    private static void MapFromChatOptions(IFunctionCallParameter parameters, ChatOptions options)
    {
        parameters.Tools ??= options.Tools == null ? null : ToToolDefinitions(options.Tools);
        parameters.ToolChoice ??= options.ToolMode switch
        {
            AutoChatToolMode => ToolChoice.AutoChoice,
            RequiredChatToolMode required when string.IsNullOrEmpty(required.RequiredFunctionName) == false =>
                ToolChoice.FunctionChoice(required.RequiredFunctionName),
            NoneChatToolMode => ToolChoice.NoneChoice,
            null => null,
            _ => ToolChoice.AutoChoice
        };
        parameters.ParallelToolCalls ??= options.AllowMultipleToolCalls;
    }

    /// <summary>
    /// A <see cref="HostedWebSearchTool"/> turns the web search of DashScope on. The search results
    /// are what the citations of the response are made of, so the service is asked for them
    /// (<c>enable_source</c>) unless the search options turn it off. The "SearchOptions" additional
    /// property of the tool takes a <see cref="SearchOptions"/> to refine the search (strategy,
    /// forced search, citation markers ...), the way other M.E.AI providers (e.g. OpenAI) read the
    /// settings they add to a hosted tool from its additional properties. The search options the
    /// raw parameters name are sent as they are, the sources are asked for in the ones of the
    /// tool only.
    /// </summary>
    private static void MapFromChatOptions(IWebSearchParameter parameters, ChatOptions options)
    {
        var webSearch = options.Tools?.OfType<HostedWebSearchTool>().FirstOrDefault();
        if (webSearch is null)
        {
            return;
        }

        parameters.EnableSearch ??= true;
        if (parameters.SearchOptions is not null)
        {
            return;
        }

        var searchOptions =
            webSearch.AdditionalProperties.GetValueOrDefault(nameof(IWebSearchParameter.SearchOptions)) as SearchOptions
            ?? new SearchOptions();
        searchOptions.EnableSource ??= true;
        parameters.SearchOptions = searchOptions;
    }

    /// <summary>
    /// A <see cref="HostedCodeInterpreterTool" /> turns the code interpreter of DashScope on: the
    /// model writes and runs Python code on the service (see <see cref="ICodeInterpreterParameter.EnableCodeInterpreter" />).
    /// The tool is a marker only, its name and inputs are not sent: the DashScope API takes no
    /// input for the code interpreter, the code to run is the model's alone. The service refuses a
    /// request that turns the code interpreter on along with function tools (see
    /// <see cref="IFunctionCallParameter.Tools" />), this client sends it either way.
    /// </summary>
    private static void MapFromChatOptions(ICodeInterpreterParameter parameters, ChatOptions options)
    {
        var codeInterpreter = options.Tools?.OfType<HostedCodeInterpreterTool>().FirstOrDefault();
        if (codeInterpreter is null)
        {
            return;
        }

        parameters.EnableCodeInterpreter ??= true;
    }

    private static DashScopeResponseFormat? ToDashScopeResponseFormat(ChatResponseFormat? format, bool useJsonSchema)
    {
        // SchemaName defaults to "response" since DashScope requires a name while MSEAI allows null;
        // SchemaDescription is dropped because the DashScope json_schema object has no such field.
        return format switch
        {
            null => null,
            ChatResponseFormatJson { Schema: not null } json when useJsonSchema => DashScopeResponseFormat.JsonSchema(
                new DashScopeJsonSchema(json.SchemaName ?? "response", json.Schema.Value)),
            ChatResponseFormatJson => DashScopeResponseFormat.JsonObject,
            ChatResponseFormatText => DashScopeResponseFormat.Text,
            _ => throw new ArgumentOutOfRangeException("Unknown response format: " + format)
        };
    }

    private static IEnumerable<ToolDefinition>? ToToolDefinitions(IList<AITool>? tools)
    {
        EnsureSupportedTools(tools);
        // the hosted tools (e.g. HostedWebSearchTool, HostedCodeInterpreterTool) are mapped to
        // parameters instead, an empty list is not sent
        var functions = tools?.OfType<AIFunctionDeclaration>().Select(f => new ToolDefinition(
            "function",
            new FunctionDefinition(
                f.Name,
                f.Description,
                f.JsonSchema))).ToList();
        return functions is { Count: > 0 } ? functions : null;
    }

    /// <summary>
    /// Rejects the hosted tools the chat client has no counterpart for instead of dropping them
    /// silently, the way <see cref="EnsureSupportedRole" /> rejects unknown roles. A function the
    /// client itself runs (an <see cref="AIFunctionDeclaration" />) and the hosted tools mapped to
    /// parameters (<see cref="HostedWebSearchTool" />, <see cref="HostedCodeInterpreterTool" />) are
    /// the supported ones.
    /// </summary>
    /// <exception cref="NotSupportedException">Throws when a tool is neither a function declaration
    /// nor one of the hosted tools the DashScope API serves.</exception>
    private static void EnsureSupportedTools(IList<AITool>? tools)
    {
        var unsupported = tools?.Where(t => t is not AIFunctionDeclaration
            and not HostedWebSearchTool
            and not HostedCodeInterpreterTool).ToList();
        if (unsupported is { Count: > 0 })
        {
            throw new NotSupportedException(
                $"The tool '{unsupported[0].GetType().Name}' is not supported: the chat client sends function tools"
                + $" (AIFunctionDeclaration) and takes {nameof(HostedWebSearchTool)} and {nameof(HostedCodeInterpreterTool)}"
                + " as signals to turn the hosted tools of DashScope on.");
        }
    }
}
