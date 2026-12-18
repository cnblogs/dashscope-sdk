namespace Cnblogs.DashScope.Core;

/// <summary>
/// A relay endpoint of an AOQ transport, an entry of
/// <see cref="AudioLiveTransportAoq.ClientRelayEndpoints"/>.
/// </summary>
public class AudioLiveAoqRelayEndpoint
{
    /// <summary>
    /// The address of the relay.
    /// </summary>
    public string? Endpoint { get; set; }

    /// <summary>
    /// The port of the relay.
    /// </summary>
    public int? Port { get; set; }

    /// <summary>
    /// The route index of the relay.
    /// </summary>
    public int? RouteIndex { get; set; }
}
