using System.Net.Http.Headers;
using Cnblogs.DashScope.Core;
using NSubstitute;
using NSubstitute.Extensions;

namespace Cnblogs.DashScope.Tests.Shared.Utils;

public static class Sut
{
    public static Task<(IDashScopeClient Client, MockHttpMessageHandler Handler)> GetTestClientAsync(
        HttpResponseMessage response)
    {
        var pair = GetTestClient();
        pair.Handler.Configure().MockSend(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>())
            .Returns(response);
        return Task.FromResult<(IDashScopeClient Client, MockHttpMessageHandler Handler)>(pair);
    }

    public static async Task<(IDashScopeClient Client, MockHttpMessageHandler Handler)> GetTestClientAsync<TResponse>(
        bool sse,
        RequestSnapshot<TResponse> testCase)
    {
        var expected = await testCase.ToResponseMessageAsync(sse);
        return await GetTestClientAsync(expected);
    }

    public static (DashScopeClientCore Client, MockHttpMessageHandler Handler) GetTestClient()
    {
        var handler = Substitute.ForPartsOf<MockHttpMessageHandler>();
        var client = new DashScopeClientCore(
            new HttpClient(handler) { BaseAddress = new Uri("https://example.com") },
            new DashScopeClientWebSocketPool(new DashScopeOptions()),
            new HttpClient(handler));
        return (client, handler);
    }

    public static (DashScopeClientCore Client, MockHttpMessageHandler Handler) GetAuthenticatedTestClient(
        string apiKey = "api-key",
        string workspaceId = "llm-test")
    {
        var handler = Substitute.ForPartsOf<MockHttpMessageHandler>();
        var dashScopeClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.com/api/v1/") };
        dashScopeClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        dashScopeClient.DefaultRequestHeaders.Add("X-DashScope-WorkSpace", workspaceId);
        var client = new DashScopeClientCore(
            dashScopeClient,
            new DashScopeClientWebSocketPool(new DashScopeOptions()),
            new HttpClient(handler));
        return (client, handler);
    }

    // IClientWebSocket is internal, use InternalVisibleToAttribute make it visible to Cnblogs.DashScope.Sdk.UnitTests
    internal static async
        Task<(DashScopeClientCore Client, DashScopeClientWebSocket ClientWebSocket, FakeClientWebSocket Server)>
        GetSocketTestClientAsync()
    {
        var socket = new FakeClientWebSocket();
        var dsWebSocket = new DashScopeClientWebSocket(socket);
        await dsWebSocket.ConnectAsync(
            new Uri(DashScopeDefaults.WebsocketBaseAddress()),
            CancellationToken.None);
        dsWebSocket.ResetOutput();
        var pool = new DashScopeClientWebSocketPool(new List<DashScopeClientWebSocket> { dsWebSocket });
        var client = new DashScopeClientCore(new HttpClient(), pool, new HttpClient());
        return (client, dsWebSocket, socket);
    }

    // The clients of the Microsoft.Extensions.AI layer get their sessions from IDashScopeClient,
    // and the session types are sealed: hand them sessions over a fake socket.
    internal static Task<(SpeechSynthesizerSocketSession Session, FakeClientWebSocket Server)>
        GetSpeechSynthesizerSessionAsync(string modelId)
        => GetSessionAsync(socket => new SpeechSynthesizerSocketSession(socket, modelId));

    internal static Task<(SpeechRecognitionSocketSession Session, FakeClientWebSocket Server)>
        GetSpeechRecognitionSessionAsync(string modelId)
        => GetSessionAsync(socket => new SpeechRecognitionSocketSession(socket, modelId));

    // A realtime session runs over a connection of its own that is never pooled: hand it the
    // fake socket directly, with the session.created event the client waits for already in.
    internal static async Task<(OmniRealtimeSocketSession Session, FakeClientWebSocket Server)>
        GetOmniRealtimeSessionAsync(SocketMessageSnapshot<OmniRealtimeServerEvent> sessionCreated)
    {
        var server = new FakeClientWebSocket();
        var session = new OmniRealtimeSocketSession(server);

        // the event arrives once the receive loop waits for it: the client does not give it up
        // after a while then, the way it does with an event nobody is reading
        var starting = session.StartAsync();
        await server.WriteServerMessageAsync(sessionCreated.GetMessageJson());
        await starting;
        return (session, server);
    }

    private static async Task<(TSession Session, FakeClientWebSocket Server)> GetSessionAsync<TSession>(
        Func<DashScopeClientWebSocketWrapper, TSession> factory)
        where TSession : IDisposable
    {
        var server = new FakeClientWebSocket();
        var socket = new DashScopeClientWebSocket(server);
        await socket.ConnectAsync(
            new Uri(DashScopeDefaults.WebsocketBaseAddress()),
            CancellationToken.None);
        var pool = new DashScopeClientWebSocketPool(new List<DashScopeClientWebSocket> { socket });
        return (factory(new DashScopeClientWebSocketWrapper(socket, pool)), server);
    }
}
