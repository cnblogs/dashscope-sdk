namespace Cnblogs.DashScope.Core;

/// <summary>
/// The session configuration of the Qwen-Audio-Live API (qwen-audio-3.1-live). Sent in a
/// session.update event and returned in the session.created / session.updated events (the
/// session of a session.closed event is a snapshot of it as well). Which members are present
/// depends on the direction: <see cref="Id"/>, <see cref="Object"/>, <see cref="Status"/>, the
/// applied configuration and the members marked server side only come from the server, the
/// other ones configure the session.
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
    /// The frontend speech model in use, e.g. qwen-audio-4.0-realtime-preview,
    /// qwen-audio-3.1-realtime-flash. Set it for a duplex conversation
    /// (qwen-audio-4.0-realtime-preview with a <see cref="AudioLiveTurnDetection.Type"/> of
    /// duplex). Server side only in the sessions of the server events.
    /// </summary>
    public string? Model { get; set; }

    /// <summary>
    /// The output modalities, audio and text by default.
    /// </summary>
    public List<string>? Modalities { get; set; }

    /// <summary>
    /// The instructions of the session. When unset the frontend model uses its built in prompt,
    /// a value overrides it. Only read on the initial session.update of a session.
    /// </summary>
    public string? Instructions { get; set; }

    /// <summary>
    /// The system voice of the frontend model, e.g. yunshu (the default), xiaoman, wanfeng,
    /// qingyou, poxiao, maiya, wulong or xuesong. Server side only in the sessions of the server
    /// events.
    /// </summary>
    public string? Voice { get; set; }

    /// <summary>
    /// The turn detection configuration, e.g. the duplex type of qwen-audio-4.0-realtime-preview.
    /// Left out the server uses its default one (a server_vad).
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
    /// The input audio transcription capability of the session. Server side only.
    /// </summary>
    public AudioLiveInputAudioTranscription? InputAudioTranscription { get; set; }

    /// <summary>
    /// Whether the service runs the model inference itself, the interaction starts once the
    /// session configuration took effect. Server side only.
    /// </summary>
    public bool? ModelInference { get; set; }
}
