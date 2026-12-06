using System.Runtime.InteropServices.JavaScript;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.WebSample.Backend.Models;

namespace Cnblogs.DashScope.WebSample.Backend;

// Application calling (Bailian console apps). The answer streams as delta envelopes; the thoughts
// of an agent application and the node messages of a workflow application travel in the same
// envelope so the page can show them in a trace.
internal static partial class Bridge
{
    /// <summary>
    /// Stream a Bailian application call, each chunk arrives through <paramref name="onChunk"/> as
    /// an event envelope
    /// <c>{ type: 'delta', content, thoughts?: [{ thought, actionType, actionName, observation }],
    /// workflowMessage?: { nodeName, nodeType, nodeStatus, content }, usage?: { inputTokens,
    /// outputTokens }, requestId }</c>, followed by <c>{ type: 'done' }</c>.
    /// </summary>
    /// <param name="requestJson">
    /// <c>{ appId, prompt, modelId?, enableThinking?, hasThoughts?, enableWebSearch?,
    /// flowStreamMode? }</c>, the optional members target agent applications except
    /// <c>flowStreamMode</c>, which workflow applications answer with node messages.
    /// </param>
    /// <param name="operationId">Cancellation handle of the stream, see <see cref="Cancel"/>.</param>
    /// <param name="onChunk">Receives one envelope JSON per chunk.</param>
    [JSExport]
    internal static async Task CallApplicationAsync(
        string requestJson,
        string operationId,
        [JSMarshalAs<JSType.Function<JSType.String>>]
        Action<string> onChunk)
    {
        var request = Deserialize<ApplicationCallRequestDto>(requestJson);
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var appRequest = new ApplicationRequest
            {
                Input = new ApplicationInput { Prompt = request.Prompt },
                Parameters = new ApplicationParameters
                {
                    IncrementalOutput = true,
                    ModelId = ApplicationNullOrWhiteSpace(request.ModelId),
                    FlowStreamMode = ApplicationNullOrWhiteSpace(request.FlowStreamMode),
                    EnableThinking = request.EnableThinking,
                    HasThoughts = request.HasThoughts,
                    EnableWebSearch = request.EnableWebSearch
                },
            };
            var stream = Client.GetApplicationResponseStreamAsync(request.AppId, appRequest, cancellationToken);
            await foreach (var chunk in stream)
            {
                onChunk(
                    Serialize(
                        new
                        {
                            type = "delta",
                            content = chunk.Output.Text,
                            thoughts = chunk.Output.Thoughts is null
                                ? null
                                : chunk.Output.Thoughts
                                    .Select(ApplicationThoughtEnvelope)
                                    .ToList(),
                            workflowMessage = chunk.Output.WorkflowMessage is null
                                ? null
                                : new
                                {
                                    nodeName = chunk.Output.WorkflowMessage.NodeName,
                                    nodeType = chunk.Output.WorkflowMessage.NodeType,
                                    nodeStatus = chunk.Output.WorkflowMessage.NodeStatus,
                                    content = chunk.Output.WorkflowMessage.Message.Content,
                                },
                            usage = ApplicationUsageEnvelope(chunk.Usage),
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

    private static string? ApplicationNullOrWhiteSpace(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static object? ApplicationUsageEnvelope(ApplicationUsage? usage)
        => usage?.Models is null or { Count: 0 }
            ? null
            : new
            {
                inputTokens = usage.Models.Sum(m => m.InputTokens),
                outputTokens = usage.Models.Sum(m => m.OutputTokens),
                models = usage.Models.Select(m => new
                {
                    modelId = m.ModelId,
                    inputTokens = m.InputTokens,
                    outputTokens = m.OutputTokens,
                }).ToList(),
            };

    private static object ApplicationThoughtEnvelope(ApplicationOutputThought thought)
        => new
        {
            thought = thought.Thought,
            actionType = thought.ActionType,
            actionName = thought.ActionName,
            observation = thought.Observation
        };
}
