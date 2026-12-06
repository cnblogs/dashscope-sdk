using System.Net.WebSockets;

namespace Cnblogs.DashScope.Core.Internals;

/// <summary>
/// The handshake of a DashScope websocket connection. Its credentials go into the request headers
/// of the handshake, except in a browser (WebAssembly): the websocket api of a browser sends no
/// custom header with the handshake, so there the api key travels in the query string of the uri
/// instead (accepted by the DashScope websocket endpoints), and data compliance inspection is
/// not available.
/// </summary>
internal static class WebSocketHandshake
{
    /// <summary>
    /// Creates a socket with the credentials of its handshake configured. In a browser nothing can
    /// be configured on the socket, the api key follows with the uri, see <see cref="WithBrowserAuth"/>.
    /// </summary>
    /// <param name="apiKey">The api key of the account.</param>
    /// <param name="workspaceId">The optional workspace id.</param>
    /// <param name="enableDataInspection">Whether data compliance inspection is enabled for the handshake.</param>
    /// <exception cref="PlatformNotSupportedException">
    /// Data compliance inspection was enabled in a browser, whose websocket handshake carries no header for it.
    /// </exception>
    internal static IClientWebSocket CreateSocket(string apiKey, string? workspaceId, bool enableDataInspection)
    {
        var socket = new ClientWebSocketWrapper(new ClientWebSocket());
        if (OperatingSystem.IsBrowser())
        {
            if (enableDataInspection)
            {
                throw new PlatformNotSupportedException(
                    "Data compliance inspection can not be enabled for a websocket connection in a browser: the websocket api of a browser sends no custom header with its handshake.");
            }

            return socket;
        }

        if (enableDataInspection)
        {
            socket.Options.SetRequestHeader("X-DashScope-DataInspection", "enable");
        }

        socket.Options.SetRequestHeader("Authorization", $"bearer {apiKey}");
        if (string.IsNullOrEmpty(workspaceId) == false)
        {
            // the header the websocket endpoints validate, spelled like the one of the HTTP api
            socket.Options.SetRequestHeader("X-DashScope-WorkSpace", workspaceId);
        }

        return socket;
    }

    /// <summary>
    /// The uri to connect a socket of <see cref="CreateSocket"/> to: unchanged outside a browser,
    /// which authenticates with the api key as its <c>api_key</c> query parameter.
    /// </summary>
    /// <param name="uri">The uri of the websocket api.</param>
    /// <param name="apiKey">The api key the socket was created with, null for a socket configured elsewhere.</param>
    internal static Uri WithBrowserAuth(Uri uri, string? apiKey)
        => apiKey is not null && OperatingSystem.IsBrowser() ? AppendApiKey(uri, apiKey) : uri;

    internal static Uri AppendApiKey(Uri uri, string apiKey)
        => new($"{uri}{(uri.Query.Length == 0 ? "?" : "&")}api_key={Uri.EscapeDataString(apiKey)}");
}
