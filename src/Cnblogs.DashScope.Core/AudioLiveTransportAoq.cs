using System.Text.Json.Serialization;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// The AOQ configuration of a Qwen-Audio-Live session (client side, an entry of
/// <see cref="AudioLiveTransport"/>) and the temporary connection credentials the session.updated
/// event returns for it (server side): connect the AOQ Client SDK to a relay of
/// <see cref="ClientRelayEndpoints"/> with <see cref="Sid"/> and
/// <see cref="AoqTokenForClient"/> within five minutes after the session.updated event.
/// </summary>
public class AudioLiveTransportAoq
{
    /// <summary>
    /// Whether the control websocket also receives a copy of the downstream audio. Client side
    /// only, false by default.
    /// </summary>
    public bool? WsAudio { get; set; }

    /// <summary>
    /// The id of the AOQ session. Server side only.
    /// </summary>
    public string? Sid { get; set; }

    /// <summary>
    /// The temporary token the AOQ Client SDK connects the relay with. Server side only.
    /// </summary>
    [JsonPropertyName("aoqTokenForClient")]
    public string? AoqTokenForClient { get; set; }

    /// <summary>
    /// The TLS certificate fingerprint of the relay. Server side only.
    /// </summary>
    [JsonPropertyName("clientRelayCertFingerprint")]
    public string? ClientRelayCertFingerprint { get; set; }

    /// <summary>
    /// The relay endpoints the client may connect to. Server side only.
    /// </summary>
    [JsonPropertyName("clientRelayEndpoints")]
    public List<AudioLiveAoqRelayEndpoint>? ClientRelayEndpoints { get; set; }

    /// <summary>
    /// Additional connection information. Server side only.
    /// </summary>
    [JsonPropertyName("extraInfo")]
    public AudioLiveAoqExtraInfo? ExtraInfo { get; set; }
}
