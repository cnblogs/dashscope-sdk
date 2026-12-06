using System.Data;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Text.Json;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Sdk;
using Cnblogs.DashScope.WebSample.Backend.Models;

namespace Cnblogs.DashScope.WebSample.Backend;

// Tool calling (function calling) and code interpreter demos. Both stream over the same text
// generation endpoint; the tool trace travels in event envelopes:
//   { "type": "event", "eventType": "tool_call",   "data": { "id", "name", "arguments" } }
//   { "type": "event", "eventType": "tool_result", "data": { "name", "result" } }
//   { "type": "event", "eventType": "code",        "data": { "code" } }
//   { "type": "event", "eventType": "usage",       "data": { "inputTokens", "outputTokens", "reasoningTokens", "totalTokens", "codeInterpreterCalls"? } }
internal static partial class Bridge
{
    /// <summary>
    /// Run the function calling demo: offer mock tools to the model, execute the requested calls
    /// with local sample data and let the model summarize the results. Streams event envelopes
    /// through <paramref name="onChunk"/>: { type: 'event', eventType: 'tool_call', data: { id,
    /// name, arguments } } for every call the model requested, { type: 'event', eventType:
    /// 'tool_result', data: { name, result } } for every executed tool, { type: 'delta', content,
    /// reasoning?, usage?, requestId? } for the streamed answer, finally { type: 'done' }. At most
    /// two round trips are made.
    /// </summary>
    /// <param name="requestJson">{ model, question, tools: ["weather"|"calculate"|"time", ...] }.</param>
    /// <param name="operationId">Cancels the run through <see cref="Cancel"/> when passed back.</param>
    /// <param name="onChunk">Called with one event envelope JSON per stream event.</param>
    [JSExport]
    internal static async Task RunToolCallingAsync(
        string requestJson,
        string operationId,
        [JSMarshalAs<JSType.Function<JSType.String>>] Action<string> onChunk)
    {
        var request = Deserialize<ToolCallingRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var tools = TextToolsBuildDefinitions(request.Tools);
            var messages = new List<TextChatMessage> { TextChatMessage.User(request.Question) };
            var (answer, toolCalls, _, _) = await TextToolsStreamRoundAsync(
                request.Model,
                tools,
                messages,
                onChunk,
                cancellationToken);
            if (toolCalls.Count > 0)
            {
                messages.Add(TextChatMessage.Assistant(answer, toolCalls: toolCalls));
                foreach (var call in toolCalls)
                {
                    var result = TextToolsExecute(call.Function.Name, call.Function.Arguments);
                    onChunk(Serialize(new
                    {
                        type = "event",
                        eventType = "tool_result",
                        data = new { name = call.Function.Name, result }
                    }));
                    messages.Add(TextChatMessage.Tool(result, call.Id));
                }

                // Second (final) round: the model summarizes the tool results.
                await TextToolsStreamRoundAsync(request.Model, tools, messages, onChunk, cancellationToken);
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
    /// Run the code interpreter demo: the model writes Python to answer a question that needs
    /// exact computation and DashScope executes it. Streams through <paramref name="onChunk"/>:
    /// { type: 'event', eventType: 'code', data: { code } } whenever the executed code was
    /// reported, { type: 'delta', content, reasoning?, usage?, requestId? } for the streamed
    /// answer, then { type: 'event', eventType: 'usage', data: { inputTokens, outputTokens,
    /// reasoningTokens, totalTokens, codeInterpreterCalls } } and finally { type: 'done' }.
    /// </summary>
    /// <param name="requestJson">{ model, question, enableThinking? }.</param>
    /// <param name="operationId">Cancels the run through <see cref="Cancel"/> when passed back.</param>
    /// <param name="onChunk">Called with one event envelope JSON per stream event.</param>
    [JSExport]
    internal static async Task RunCodeInterpreterAsync(
        string requestJson,
        string operationId,
        [JSMarshalAs<JSType.Function<JSType.String>>] Action<string> onChunk)
    {
        var request = Deserialize<CodeInterpreterRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var messages = new List<TextChatMessage> { TextChatMessage.User(request.Question) };
            var modelRequest = new ModelRequest<TextGenerationInput, ITextGenerationParameters>
            {
                Model = request.Model,
                Input = new TextGenerationInput { Messages = messages },
                Parameters = new TextGenerationParameters
                {
                    ResultFormat = "message",
                    EnableThinking = request.EnableThinking,
                    EnableCodeInterpreter = true,
                    IncrementalOutput = true
                }
            };
            // The code interpreter report is repeated on every chunk, only forward new code.
            var code = string.Empty;
            TextStreamUsage? usage = null;
            // the endpoint follows the model, see StreamTextAsync
            await StreamTextAsync(
                modelRequest,
                chunk =>
                {
                    usage = chunk.Usage;
                    var reported = chunk.ToolInfo?.FirstOrDefault()?.CodeInterpreter?.Code;
                    if (string.IsNullOrEmpty(reported) == false && reported != code)
                    {
                        code = reported;
                        onChunk(Serialize(new { type = "event", eventType = "code", data = new { code } }));
                    }

                    onChunk(Serialize(new
                    {
                        type = "delta",
                        content = chunk.Content,
                        reasoning = chunk.ReasoningContent,
                        requestId = chunk.RequestId
                    }));
                    return Task.CompletedTask;
                },
                cancellationToken);

            onChunk(Serialize(new
            {
                type = "event",
                eventType = "usage",
                data = new
                {
                    inputTokens = usage?.InputTokens,
                    outputTokens = usage?.OutputTokens,
                    reasoningTokens = usage?.ReasoningTokens,
                    totalTokens = usage?.TotalTokens,
                    codeInterpreterCalls = usage?.CodeInterpreterCalls
                }
            }));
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

    private static List<ToolDefinition> TextToolsBuildDefinitions(IReadOnlyList<string> ids)
    {
        var tools = new List<ToolDefinition>();
        foreach (var id in ids)
        {
            ToolDefinition? tool = id switch
            {
                "weather" => new(
                    ToolTypes.Function,
                    new FunctionDefinition(
                        "get_current_weather",
                        "获得指定城市当前的天气",
                        new
                        {
                            type = "object",
                            properties = new
                            {
                                city = new { type = "string", description = "城市名称，例如杭州" }
                            },
                            required = new List<string> { "city" }
                        })),
                "calculate" => new(
                    ToolTypes.Function,
                    new FunctionDefinition(
                        "calculate",
                        "计算一个只含数字和四则运算符的算术表达式，返回结果",
                        new
                        {
                            type = "object",
                            properties = new
                            {
                                expression = new
                                {
                                    type = "string",
                                    description = "算术表达式，只含数字、空格和 + - * / % ( )，例如 (1+2)*3"
                                }
                            },
                            required = new List<string> { "expression" }
                        })),
                "time" => new(
                    ToolTypes.Function,
                    new FunctionDefinition(
                        "get_current_time",
                        "获得指定时区当前的时间",
                        new
                        {
                            type = "object",
                            properties = new
                            {
                                timezone = new
                                {
                                    type = "string",
                                    description = "IANA 时区名，例如 Asia/Shanghai、Asia/Tokyo、Europe/London、America/New_York 或 UTC"
                                }
                            },
                            required = new List<string> { "timezone" }
                        })),
                _ => null
            };
            if (tool is not null)
            {
                tools.Add(tool);
            }
        }

        return tools;
    }

    private static async Task<(string Answer, List<ToolCall> ToolCalls, TextStreamUsage? Usage, string RequestId)>
        TextToolsStreamRoundAsync(
            string model,
            List<ToolDefinition> tools,
            List<TextChatMessage> messages,
            Action<string> onChunk,
            CancellationToken cancellationToken)
    {
        var arguments = new Dictionary<int, StringBuilder>();
        var toolCalls = new List<ToolCall>();
        var answer = new StringBuilder();
        TextStreamUsage? usage = null;
        var requestId = string.Empty;
        // the endpoint follows the model, see StreamTextAsync
        await StreamTextAsync(
            new ModelRequest<TextGenerationInput, ITextGenerationParameters>
            {
                Model = model,
                Input = new TextGenerationInput { Messages = messages },
                Parameters = new TextGenerationParameters
                {
                    ResultFormat = "message",
                    IncrementalOutput = true,
                    Tools = tools,
                    ToolChoice = ToolChoice.AutoChoice,
                    ParallelToolCalls = true
                }
            },
            chunk =>
            {
                usage = chunk.Usage;
                if (string.IsNullOrEmpty(chunk.RequestId) == false)
                {
                    requestId = chunk.RequestId;
                }

                if (chunk.ToolCalls is { Count: > 0 })
                {
                    foreach (var call in chunk.ToolCalls)
                    {
                        if (arguments.TryGetValue(call.Index, out var partial) == false)
                        {
                            partial = new StringBuilder();
                            arguments[call.Index] = partial;
                            toolCalls.Add(call);
                        }

                        partial.Append(call.Function.Arguments);
                    }

                    return Task.CompletedTask;
                }

                onChunk(Serialize(new
                {
                    type = "delta",
                    content = chunk.Content,
                    reasoning = chunk.ReasoningContent,
                    usage = TextStreamUsageJson(usage),
                    requestId = chunk.RequestId
                }));
                if (string.IsNullOrEmpty(chunk.Content) == false)
                {
                    answer.Append(chunk.Content);
                }

                return Task.CompletedTask;
            },
            cancellationToken);

        foreach (var call in toolCalls)
        {
            call.Function.Arguments = arguments[call.Index].ToString();
            onChunk(Serialize(new
            {
                type = "event",
                eventType = "tool_call",
                data = new { id = call.Id, name = call.Function.Name, arguments = call.Function.Arguments }
            }));
        }

        return (answer.ToString(), toolCalls, usage, requestId);
    }

    private static string TextToolsExecute(string name, string? arguments)
    {
        return name switch
        {
            "get_current_weather" => TextToolsWeather(arguments),
            "calculate" => TextToolsCalculate(arguments),
            "get_current_time" => TextToolsTime(arguments),
            _ => $"no sample implementation for '{name}'"
        };
    }

    private static string? TextToolsStringArgument(string? arguments, string property)
    {
        if (string.IsNullOrEmpty(arguments))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(arguments);
            if (document.RootElement.ValueKind == JsonValueKind.Object
                && document.RootElement.TryGetProperty(property, out var value)
                && value.ValueKind == JsonValueKind.String)
            {
                return value.GetString();
            }
        }
        catch (JsonException)
        {
            // The model wrote malformed json, treat it as missing.
        }

        return null;
    }

    private static string TextToolsWeather(string? arguments)
    {
        var city = TextToolsStringArgument(arguments, "city") ?? string.Empty;
        return TextToolsMatchCity(city) switch
        {
            "hangzhou" => "晴，22 摄氏度，微风",
            "shanghai" => "多云，19 摄氏度",
            "beijing" => "阴，11 摄氏度",
            "shenzhen" or "guangzhou" => "阵雨，27 摄氏度",
            "chengdu" => "小雨，16 摄氏度",
            _ => $"模拟数据：{city} 晴，20 摄氏度"
        };
    }

    private static string TextToolsMatchCity(string city)
    {
        if (city.Contains("杭州") || city.Contains("hángzhōu", StringComparison.OrdinalIgnoreCase) || city.Contains("Hangzhou", StringComparison.OrdinalIgnoreCase))
        {
            return "hangzhou";
        }

        if (city.Contains("上海") || city.Contains("Shanghai", StringComparison.OrdinalIgnoreCase))
        {
            return "shanghai";
        }

        if (city.Contains("北京") || city.Contains("Beijing", StringComparison.OrdinalIgnoreCase))
        {
            return "beijing";
        }

        if (city.Contains("深圳") || city.Contains("Shenzhen", StringComparison.OrdinalIgnoreCase))
        {
            return "shenzhen";
        }

        if (city.Contains("广州") || city.Contains("Guangzhou", StringComparison.OrdinalIgnoreCase))
        {
            return "guangzhou";
        }

        if (city.Contains("成都") || city.Contains("Chengdu", StringComparison.OrdinalIgnoreCase))
        {
            return "chengdu";
        }

        return city;
    }

    private static string TextToolsCalculate(string? arguments)
    {
        var expression = TextToolsStringArgument(arguments, "expression") ?? string.Empty;
        // Numbers and arithmetic operators only, never hand model text to an evaluator beyond that.
        foreach (var character in expression)
        {
            if (char.IsDigit(character) == false
                && char.IsWhiteSpace(character) == false
                && "+-*/%().,".Contains(character) == false)
            {
                return $"invalid expression: {expression}";
            }
        }

        try
        {
            var value = new DataTable().Compute(expression, null);
            return value is null ? "no result" : value.ToString() ?? "no result";
        }
        catch (Exception exception)
        {
            return $"invalid expression: {expression} ({exception.Message})";
        }
    }

    private static string TextToolsTime(string? arguments)
    {
        var timezone = TextToolsStringArgument(arguments, "timezone") ?? "Asia/Shanghai";
        var offsetHours = timezone switch
        {
            "Asia/Shanghai" or "shanghai" or "beijing" => 8,
            "Asia/Tokyo" or "tokyo" => 9,
            "Europe/London" or "london" or "UTC" or "utc" => 0,
            "America/New_York" or "new york" or "new-york" => -5,
            _ => null as int?
        };
        if (offsetHours is null)
        {
            return $"unsupported timezone: {timezone}, try Asia/Shanghai, Asia/Tokyo, Europe/London, America/New_York or UTC";
        }

        var now = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(offsetHours.Value));
        var sign = offsetHours >= 0 ? "+" : "-";
        return $"{now:yyyy-MM-dd HH:mm:ss}（UTC{sign}{Math.Abs(offsetHours.Value)}，{timezone}）";
    }
}
