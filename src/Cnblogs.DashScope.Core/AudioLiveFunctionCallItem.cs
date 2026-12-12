namespace Cnblogs.DashScope.Core;

/// <summary>
/// A function call item the frontend model of a Qwen-Audio-Live session asks for, the
/// <see cref="AudioLiveEventPayload.Item"/> of a session.event event. Execute the call and write
/// the result back with <see cref="AudioLiveSocketSession.CreateItemAsync"/>, keyed by
/// <see cref="CallId"/> - execute a call only once.
/// </summary>
public class AudioLiveFunctionCallItem
{
    /// <summary>
    /// The type of the item, function_call for a function call.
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
    /// The arguments of the call as a JSON string.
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
