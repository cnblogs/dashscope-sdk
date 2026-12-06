namespace Cnblogs.DashScope.Core.Internals;

internal static class WebsocketGatewayError
{
    /// <summary>
    /// The gateway in front of the realtime api accepts the handshake for a model it does not serve:
    /// an unknown name gets its answer right away, a retired one after the session. created event, and
    /// every event of such a session gets it as well. The answer is the error body of the HTTP api
    /// (<c>code</c>, <c>message</c>, <c>request_id</c>) without an event type, the connection closes
    /// right behind it.
    /// </summary>
    public static bool IsGatewayError(this IDashScopeWebSocketEvent e)
    {
        return e.Type is null && (e.Code is not null || e.Message is not null);
    }
}
