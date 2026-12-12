namespace Cnblogs.DashScope.Core;

/// <summary>
/// The transport of the audio of a Qwen-Audio-Live session. Left out (or an empty object) the
/// audio travels through the control websocket itself as the base64 payloads of the
/// session.input_audio.append / session.output_audio.delta events. The rtc type negotiates a
/// WebRTC media connection (the offer SDP goes into <see cref="Sdp"/>, the answer comes back in
/// the transport of the session.updated event), the aoq type an AOQ one - the session.updated
/// event then carries the temporary connection credentials in its
/// <see cref="AudioLiveTransportAoq"/>.
/// </summary>
public class AudioLiveTransport
{
    /// <summary>
    /// The transport type: websocket, rtc or aoq.
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// The offer SDP of the client, required when <see cref="Type"/> is rtc. The session.updated
    /// event answers with the answer SDP in its own transport.
    /// </summary>
    public string? Sdp { get; set; }

    /// <summary>
    /// The AOQ configuration, e.g. whether the control websocket also receives a copy of the
    /// downstream audio.
    /// </summary>
    public AudioLiveTransportAoq? Aoq { get; set; }
}
