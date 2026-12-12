namespace Cnblogs.DashScope.Core;

/// <summary>
/// The error detail of a Qwen-Audio-Live error event, e.g. an
/// invalid_session_configuration or an invalid_event_state code.
/// </summary>
public class AudioLiveError
{
    /// <summary>
    /// The type of the error: invalid_request_error or server_error.
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// The error code, e.g. invalid_session_configuration, invalid_event_state or
    /// audio_requires_aoq_media.
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// What went wrong.
    /// </summary>
    public string? Message { get; set; }

    /// <summary>
    /// The event_id of the client event the error answers, when there is one.
    /// </summary>
    public string? EventId { get; set; }
}
