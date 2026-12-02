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

    // The text to speech client of the Microsoft.Extensions.AI layer gets its sessions from
    // IDashScopeClient, and the session type is sealed: hand it a session over a fake socket.
    internal static async Task<(SpeechSynthesizerSocketSession Session, FakeClientWebSocket Server)>
        GetSpeechSynthesizerSessionAsync(string modelId)
    {
        var server = new FakeClientWebSocket();
        var socket = new DashScopeClientWebSocket(server);
        await socket.ConnectAsync(
            new Uri(DashScopeDefaults.WebsocketBaseAddress()),
            CancellationToken.None);
        var pool = new DashScopeClientWebSocketPool(new List<DashScopeClientWebSocket> { socket });
        return (new SpeechSynthesizerSocketSession(new DashScopeClientWebSocketWrapper(socket, pool), modelId), server);
    }
}
