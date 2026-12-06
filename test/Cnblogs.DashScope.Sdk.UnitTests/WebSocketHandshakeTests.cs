using System.Net;
using System.Net.WebSockets;
using System.Reflection;
using Cnblogs.DashScope.Core.Internals;

namespace Cnblogs.DashScope.Sdk.UnitTests;

public class WebSocketHandshakeTests
{
    private static readonly PropertyInfo RequestHeadersInfo =
        typeof(ClientWebSocketOptions).GetProperty("RequestHeaders", BindingFlags.NonPublic | BindingFlags.Instance)
        ?? throw new InvalidOperationException(
            $"Can not found {nameof(ClientWebSocketOptions)}.RequestHeaders property, please update this test after framework change");

    [Fact]
    public void CreateSocket_UseApiKeyAndWorkspaceId_SetAuthorizationAndWorkspaceHeaders()
    {
        // Arrange
        const string apiKey = "apiKey";
        const string workspaceId = "workspaceId";

        // Act
        var socket = WebSocketHandshake.CreateSocket(apiKey, workspaceId, false);
        var headers = ExtractHeaders(socket);

        // Assert
        Assert.Equal($"bearer {apiKey}", headers.GetValues("Authorization")?.First());
        Assert.Equal(workspaceId, headers.GetValues("X-DashScope-WorkSpace")?.First());
        // the service ignores the misspelled one, it used to be sent here
        Assert.Null(headers.GetValues("X-DashScope-WorkspaceId"));
        Assert.Null(headers.GetValues("X-DashScope-DataInspection"));
    }

    [Fact]
    public void CreateSocket_UseApiKeyWithoutWorkspaceId_SetNoWorkspaceHeader()
    {
        // Arrange
        const string apiKey = "apiKey";

        // Act
        var socket = WebSocketHandshake.CreateSocket(apiKey, null, false);
        var headers = ExtractHeaders(socket);

        // Assert
        Assert.Equal($"bearer {apiKey}", headers.GetValues("Authorization")?.First());
        Assert.Null(headers.GetValues("X-DashScope-WorkSpace"));
        Assert.Null(headers.GetValues("X-DashScope-DataInspection"));
    }

    [Fact]
    public void CreateSocket_EnableDataInspection_SetInspectionHeader()
    {
        // Arrange
        const string apiKey = "apiKey";

        // Act
        var socket = WebSocketHandshake.CreateSocket(apiKey, null, true);
        var headers = ExtractHeaders(socket);

        // Assert
        Assert.Equal($"bearer {apiKey}", headers.GetValues("Authorization")?.First());
        Assert.Equal("enable", headers.GetValues("X-DashScope-DataInspection")?.First());
    }

    [Fact]
    public void WithBrowserAuth_OutsideBrowser_ReturnUriUnchanged()
    {
        // Arrange
        var uri = new Uri("wss://dashscope.aliyuncs.com/api-ws/v1/inference/");

        // Act
        var result = WebSocketHandshake.WithBrowserAuth(uri, "apiKey");

        // Assert
        Assert.Equal(uri, result);
    }

    [Theory]
    [InlineData(
        "wss://dashscope.aliyuncs.com/api-ws/v1/inference/",
        "wss://dashscope.aliyuncs.com/api-ws/v1/inference/?api_key=sk-abc")]
    [InlineData(
        "wss://dashscope.aliyuncs.com/api-ws/v1/realtime?model=qwen3-tts-flash-realtime",
        "wss://dashscope.aliyuncs.com/api-ws/v1/realtime?model=qwen3-tts-flash-realtime&api_key=sk-abc")]
    public void AppendApiKey_UriWithOrWithoutQuery_AppendApiKeyParameter(string address, string expected)
    {
        // Arrange
        var uri = new Uri(address);

        // Act
        var result = WebSocketHandshake.AppendApiKey(uri, "sk-abc");

        // Assert
        Assert.Equal(new Uri(expected), result);
    }

    [Fact]
    public void AppendApiKey_ApiKeyWithReservedCharacters_EscapeApiKey()
    {
        // Arrange
        var uri = new Uri("wss://dashscope.aliyuncs.com/api-ws/v1/inference/");

        // Act
        var result = WebSocketHandshake.AppendApiKey(uri, "sk-a+b/c?d&e=f");

        // Assert
        Assert.Equal("wss://dashscope.aliyuncs.com/api-ws/v1/inference/?api_key=sk-a%2Bb%2Fc%3Fd%26e%3Df", result.AbsoluteUri);
    }

    private static WebHeaderCollection ExtractHeaders(IClientWebSocket socket)
    {
        return (WebHeaderCollection)RequestHeadersInfo.GetValue(socket.Options)!;
    }
}
