using System.Text.Json.Nodes;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// The session configuration of the Qwen-Audio-Live API (qwen-audio-3.1-live). Sent in a
/// session.update event and returned in the session.created / session.updated events (the
/// session of a session.closed event is a snapshot of it as well). Which members are present
/// depends on the direction: <see cref="Id"/>, <see cref="Object"/>, <see cref="Status"/> and
/// the members marked server side only come from the server, the other ones configure the
/// session. A session received from the server can be handed back to
/// <see cref="AudioLiveSocketSession.UpdateSessionAsync"/>: the server rejects its own members
/// in a session.update, so the session leaves them out of the event.
/// </summary>
public class AudioLiveSession
{
    /// <summary>
    /// The id of the session, e.g. sess_xxx. Server side only.
    /// </summary>
    public string? Id { get; set; }

    /// <summary>
    /// The object type, always realtime.session. Server side only.
    /// </summary>
    public string? Object { get; set; }

    /// <summary>
    /// The status in the session snapshot of a session.closed event, e.g. active - the snapshot
    /// may still say active, the session.closed event itself is what tells the session ended.
    /// Server side only.
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// The frontend speech model, e.g. qwen-audio-4.0-realtime-preview or
    /// qwen-audio-3.1-realtime-flash. Required in a session.update, the duplex conversation
    /// needs qwen-audio-4.0-realtime-preview with a <see cref="AudioLiveTurnDetection.Type"/> of
    /// duplex. The sessions of the server events carry the applied one.
    /// </summary>
    public string? Model { get; set; }

    /// <summary>
    /// The output modalities, audio and text by default.
    /// </summary>
    public List<string>? Modalities { get; set; }

    /// <summary>
    /// The instructions of the session. When unset the frontend model uses its built in prompt,
    /// a value overrides it.
    /// </summary>
    public string? Instructions { get; set; }

    /// <summary>
    /// The voice of the frontend model: zhixia (the recommended one), yunshu (the default),
    /// xiaoman, wanfeng, qingyou, poxiao, maiya, wulong or xuesong. The sessions of the server
    /// events carry the applied one.
    /// </summary>
    public string? Voice { get; set; }

    /// <summary>
    /// The turn detection configuration: the duplex type for a duplex conversation with
    /// qwen-audio-4.0-realtime-preview. Left out the server applies its own turn detection (a
    /// server_vad on qwen-audio-3.1-realtime-flash), which the type accepts as well.
    /// </summary>
    public AudioLiveTurnDetection? TurnDetection { get; set; }

    /// <summary>
    /// The format of the input audio: pcm for plain websocket access (16 kHz mono PCM16LE by
    /// default).
    /// </summary>
    public string? InputAudioFormat { get; set; }

    /// <summary>
    /// The format of the output audio: pcm for plain websocket access (24 kHz mono PCM16LE by
    /// default).
    /// </summary>
    public string? OutputAudioFormat { get; set; }

    /// <summary>
    /// The functions the application may execute for the frontend model, empty by default. The
    /// model asks for one with a session.event event, the result goes back through
    /// <see cref="AudioLiveSocketSession.CreateItemAsync"/>.
    /// </summary>
    public List<AudioLiveTool>? Tools { get; set; }

    /// <summary>
    /// How delegated tasks are executed. Required: client lets the application execute them,
    /// responses has the backend Responses model configured in
    /// <see cref="AudioLiveDelegation.Responses"/> run them.
    /// </summary>
    public AudioLiveDelegation? Delegation { get; set; }

    /// <summary>
    /// The transport of the audio. Left out (or an empty object) the audio travels through the
    /// control websocket itself, rtc negotiates a WebRTC media connection and aoq an AOQ one -
    /// see <see cref="AudioLiveTransport"/>.
    /// </summary>
    public AudioLiveTransport? Transport { get; set; }

    /// <summary>
    /// The configuration of the text to speech of the frontend model. Undocumented, the server
    /// echoes an empty object. Server side only.
    /// </summary>
    public JsonNode? Tts { get; set; }

    /// <summary>
    /// The revision of the configuration, 1 after the first session.update. Undocumented.
    /// Server side only.
    /// </summary>
    public int? Revision { get; set; }

    /// <summary>
    /// The input audio transcription capability of the session. Server side only.
    /// </summary>
    public AudioLiveInputAudioTranscription? InputAudioTranscription { get; set; }

    /// <summary>
    /// Whether the service runs the model inference itself, the interaction starts once the
    /// session configuration took effect. Server side only.
    /// </summary>
    public bool? ModelInference { get; set; }

    /// <summary>
    /// The statistics switch of the session in the snapshot of a session.closed event,
    /// undocumented. Server side only.
    /// </summary>
    public JsonNode? DebugStats { get; set; }

    /// <summary>
    /// The audio processing configuration of the service in the snapshot of a session.closed
    /// event, undocumented. Server side only.
    /// </summary>
    public JsonNode? AudioProcessing { get; set; }
}
