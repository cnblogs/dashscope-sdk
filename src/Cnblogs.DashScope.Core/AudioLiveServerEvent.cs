using Cnblogs.DashScope.Core.Internals;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// A server event of the Qwen-Audio-Live API (qwen-audio-3.1-live). Which members are present
/// depends on <see cref="Type"/>. Consume the events via
/// <see cref="AudioLiveSocketSession.GetEventsAsync"/>. The acknowledgements of the client events
/// echo the event_id of the request in <see cref="ClientEventId"/>.
/// </summary>
/// <param name="EventId">The server side id of the event.</param>
/// <param name="Type">The event type: session.created, session.updated,
/// session.input_audio.muted, session.input_audio.unmuted, session.input_transcript.delta,
/// session.output_transcript.delta, session.output_audio.delta, session.delegation.created,
/// session.event, response.event, session.thinking.appended, session.instructions.appended,
/// session.commentary.appended, session.usage.updated, session.closed or error. The answer of
/// the gateway to the event of a model it does not serve carries no type: the session delivers
/// it as an error event, see <see cref="Code"/>.</param>
/// <param name="Session">The session configuration. session.created / session.updated events,
/// the snapshot of it in session.closed events.</param>
/// <param name="ClientEventId">The event_id of the client event this one acknowledges.
/// session.input_audio.muted / session.input_audio.unmuted / session.event / response.event /
/// session.thinking.appended / session.instructions.appended / session.commentary.appended
/// events.</param>
/// <param name="Delta">The incremental content: the transcript (session.input_transcript.delta /
/// session.output_transcript.delta) or the base64 encoded audio (session.output_audio.delta,
/// 24 kHz mono PCM16LE).</param>
/// <param name="StartMs">Where the content starts on the session timeline, in milliseconds.
/// The transcript / audio delta events and the appended acknowledgements.</param>
/// <param name="EndMs">Where the content ends on the session timeline, in milliseconds. The
/// transcript / audio delta events and the appended acknowledgements.</param>
/// <param name="OffsetMs">Where the delegation happened on the session timeline, in
/// milliseconds. session.delegation.created events.</param>
/// <param name="DelegationId">The id of the delegated task: it keys the progress, the
/// instruction and the commentary updates (session.delegation.created events) and links the
/// backend events of the task (response.event events).</param>
/// <param name="TaskId">The id of the task. session.delegation.created events, report back with
/// <see cref="DelegationId"/> instead.</param>
/// <param name="Summary">The summary of the delegated task. session.delegation.created
/// events.</param>
/// <param name="Context">The context snapshot of the delegated task. session.delegation.created
/// events.</param>
/// <param name="Supplements">The supplements the task accepted, e.g. the answers to the
/// questions asked through <see cref="AudioLiveSocketSession.AppendInstructionAsync"/>.
/// session.delegation.created events.</param>
/// <param name="Arguments">A compatibility field, a JSON string that may carry the summary.
/// session.delegation.created events.</param>
/// <param name="Event">The inner event: the frontend function call of a session.event event,
/// or one streaming event of the backend Responses model of a response.event event - a type of
/// response.completed means the backend generation has finished.</param>
/// <param name="Usage">The accumulated billed seconds of the session. session.usage.updated and
/// session.closed events.</param>
/// <param name="ContextWindow">The context window usage. session.usage.updated events.</param>
/// <param name="Reason">Why the session ended: close_requested, expired, content,
/// remote_hangup or connection_lost. session.closed events.</param>
/// <param name="Error">The error detail. error events.</param>
/// <param name="Code">The error code of the answer the gateway gives to the event of a model it
/// does not serve, e.g. InvalidParameter. The session delivers that answer as an error event;
/// see <see cref="OmniRealtimeServerEvent.Code"/> for the details.</param>
/// <param name="Message">The error message of that answer, e.g. Model not exist. See
/// <paramref name="Code"/>.</param>
/// <param name="RequestId">The request id of that answer. See <paramref name="Code"/>.</param>
public record AudioLiveServerEvent(
    string? EventId = null,
    string? Type = null,
    AudioLiveSession? Session = null,
    string? ClientEventId = null,
    string? Delta = null,
    double? StartMs = null,
    double? EndMs = null,
    double? OffsetMs = null,
    string? DelegationId = null,
    string? TaskId = null,
    string? Summary = null,
    AudioLiveDelegationContext? Context = null,
    List<AudioLiveSupplement>? Supplements = null,
    string? Arguments = null,
    AudioLiveEventPayload? Event = null,
    AudioLiveUsage? Usage = null,
    AudioLiveContextWindow? ContextWindow = null,
    string? Reason = null,
    AudioLiveError? Error = null,
    string? Code = null,
    string? Message = null,
    string? RequestId = null)
    : IDashScopeWebSocketEvent;
