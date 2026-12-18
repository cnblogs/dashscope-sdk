namespace Cnblogs.DashScope.Core;

/// <summary>
/// An item the frontend model or the backend model of a Qwen-Audio-Live session produces, the
/// <see cref="AudioLiveEventPayload.Item"/> of a session.event or a response.event event. A
/// function call item asks the application to execute the function: run it once its
/// <see cref="Arguments"/> are complete, and write the result of a frontend call back with
/// <see cref="AudioLiveSocketSession.CreateItemAsync"/>, keyed by <see cref="CallId"/>. The
/// frontend model announces its call twice, in a response.output_item.added and in a
/// response.output_item.done inner event: qwen-audio-4.0-realtime-preview sends the complete
/// arguments with both, qwen-audio-3.1-realtime-flash sends them empty with the added one and
/// streams them in response.function_call_arguments.delta events, complete in the done event
/// and its item. The reasoning and the message items of the backend model are read with their
/// <see cref="Id"/>, <see cref="Type"/> and <see cref="Status"/> only, their text arrives in
/// the delta and done events.
/// </summary>
public class AudioLiveFunctionCallItem
{
    /// <summary>
    /// The type of the item: function_call, message or reasoning.
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// The name of the function.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The id of the call, the CallId of the function_call_output item written back.
    /// </summary>
    public string? CallId { get; set; }

    /// <summary>
    /// The arguments of the call as a JSON string. Empty in the response.output_item.added event
    /// of qwen-audio-3.1-realtime-flash, complete in its response.output_item.done event.
    /// </summary>
    public string? Arguments { get; set; }

    /// <summary>
    /// The id of the item.
    /// </summary>
    public string? Id { get; set; }

    /// <summary>
    /// The status of the item, e.g. completed.
    /// </summary>
    public string? Status { get; set; }
}
