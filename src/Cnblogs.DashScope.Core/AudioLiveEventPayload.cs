using System.Text.Json.Nodes;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// The inner event of a Qwen-Audio-Live server event, the Event of a session.event or a
/// response.event event. Which members are present depends on <see cref="Type"/>: a
/// session.event carries the frontend function call in <see cref="Item"/> (with
/// <see cref="OutputIndex"/> and <see cref="ResponseId"/>), announced twice, in a
/// response.output_item.added and in a response.output_item.done event - the arguments of the
/// call stream in response.function_call_arguments.delta events in between with the
/// qwen-audio-3.1-realtime-flash frontend model, see <see cref="AudioLiveFunctionCallItem"/>. A
/// response.event forwards the streaming events of the backend Responses model (the members
/// follow the Responses API: the deltas in <see cref="Delta"/>, the item of an output item
/// event in <see cref="Item"/>, the response object of a response.created /
/// response.in_progress / response.completed / response.failed event in
/// <see cref="Response"/> - the token usage of the generation travels in the response of the
/// response.completed) and the lifecycle of the task: task.updated
/// (<see cref="TaskStatus"/>, <see cref="WaitingForInput"/>, <see cref="Progress"/> and, once
/// finished, <see cref="Result"/>), execution.updated (<see cref="Stage"/> with the
/// <see cref="Kind"/> of the feedback written or the <see cref="CallId"/> and
/// <see cref="Name"/> of the tool started) and delegation.completed (<see cref="Status"/> and
/// <see cref="Result"/> - a failed task carries its code and message in the result).
/// </summary>
public class AudioLiveEventPayload
{
    /// <summary>
    /// The type of the inner event, e.g. response.output_item.added (session.event),
    /// response.created, response.output_text.delta, response.reasoning_text.delta,
    /// response.function_call_arguments.delta, response.completed (response.event), or the
    /// task lifecycle: task.updated, execution.updated, delegation.completed.
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// The position of the event within its backend generation. The streaming events of the
    /// backend model.
    /// </summary>
    public double? SequenceNumber { get; set; }

    /// <summary>
    /// The id of the output item the event belongs to: a message, a reasoning or a function
    /// call item. The content part, text and function call argument events of the backend model.
    /// </summary>
    public string? ItemId { get; set; }

    /// <summary>
    /// The index of the item within the output.
    /// </summary>
    public double? OutputIndex { get; set; }

    /// <summary>
    /// The index of the content part within the item. The content part, text and function call
    /// argument events of the backend model.
    /// </summary>
    public double? ContentIndex { get; set; }

    /// <summary>
    /// The incremental text: the output text, the reasoning text or the function call arguments
    /// of the backend model.
    /// </summary>
    public string? Delta { get; set; }

    /// <summary>
    /// The complete text: the output text or the reasoning text of a backend model item
    /// (response.output_text.done / response.reasoning_text.done).
    /// </summary>
    public string? Text { get; set; }

    /// <summary>
    /// The content part added or finished, an object with its type (output_text or
    /// reasoning_text) and, once finished, its text. The content part events of the backend
    /// model.
    /// </summary>
    public JsonNode? Part { get; set; }

    /// <summary>
    /// The log probabilities of the text, an empty array. The text events of the backend model.
    /// </summary>
    public JsonNode? Logprobs { get; set; }

    /// <summary>
    /// The function call item the frontend model or the backend model asks for, read with its
    /// <see cref="AudioLiveFunctionCallItem.CallId"/>, Name and Arguments. A reasoning or a
    /// message item of the backend model is read with its Id, Type and Status only, its text
    /// arrives in the delta and done events.
    /// </summary>
    public AudioLiveFunctionCallItem? Item { get; set; }

    /// <summary>
    /// The id of the response. session.event events, and the function call item finished by the
    /// backend model.
    /// </summary>
    public string? ResponseId { get; set; }

    /// <summary>
    /// The response object of the backend model, e.g. the id, the status and the token usage of
    /// a response.completed. response.event events, the fields follow the Responses API.
    /// </summary>
    public JsonNode? Response { get; set; }

    /// <summary>
    /// The status of the task: running or completed. task.updated events.
    /// </summary>
    public string? TaskStatus { get; set; }

    /// <summary>
    /// The summary of the task. task.updated events.
    /// </summary>
    public string? Summary { get; set; }

    /// <summary>
    /// Whether the task waits for the input of the app, e.g. the result of a function call the
    /// backend model asked for. task.updated events.
    /// </summary>
    public bool? WaitingForInput { get; set; }

    /// <summary>
    /// The progress of the task as the service reports it, e.g. that it is executing a declared
    /// tool. task.updated events of a running task.
    /// </summary>
    public string? Progress { get; set; }

    /// <summary>
    /// The result of the task: the text of the finished one (task.updated), or an object with
    /// the status, the delegation_id and the content of an accepted delegation
    /// (delegation.completed).
    /// </summary>
    public JsonNode? Result { get; set; }

    /// <summary>
    /// The status of the delegation, completed. delegation.completed events.
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// Where the task is: tool.started, or feedback.written once a thinking, an instruction or
    /// a commentary of the app was written. execution.updated events.
    /// </summary>
    public string? Stage { get; set; }

    /// <summary>
    /// The kind of the feedback written: thinking, instruction, commentary or control_receipt.
    /// execution.updated events of a written feedback.
    /// </summary>
    public string? Kind { get; set; }

    /// <summary>
    /// The id of the function call: the one the service started to execute (execution.updated
    /// events of a started tool), or the frontend call whose arguments stream (the
    /// response.function_call_arguments events of a session.event).
    /// </summary>
    public string? CallId { get; set; }

    /// <summary>
    /// The name of the function, or of the function call the service started to execute
    /// (response.function_call_arguments.done, execution.updated).
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The arguments of the function call as a JSON string.
    /// response.function_call_arguments.done.
    /// </summary>
    public string? Arguments { get; set; }
}
