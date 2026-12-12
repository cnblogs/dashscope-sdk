namespace Cnblogs.DashScope.Core;

/// <summary>
/// A conversation item of a Qwen-Audio-Live session, the item of a session.item.create event
/// (a user message to talk in text, or a function_call_output to write the result of a frontend
/// function call back) or of a response.item.create event (the backend input of the responses
/// delegation mode, sent before <see cref="AudioLiveSocketSession.CreateResponseAsync"/>).
/// </summary>
public class AudioLiveItem
{
    /// <summary>
    /// The type of the item: message or function_call_output.
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// The role of a message item, user for a user text.
    /// </summary>
    public string? Role { get; set; }

    /// <summary>
    /// The content of a message item, input_text parts.
    /// </summary>
    public List<AudioLiveItemContent>? Content { get; set; }

    /// <summary>
    /// The id of the function call the output belongs to, the CallId of the session.event event
    /// that asked for it (a function_call_output item).
    /// </summary>
    public string? CallId { get; set; }

    /// <summary>
    /// The result of the function call as a string (a function_call_output item).
    /// </summary>
    public string? Output { get; set; }
}
