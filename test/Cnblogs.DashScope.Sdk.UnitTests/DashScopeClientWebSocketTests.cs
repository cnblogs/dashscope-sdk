using System.Net;
using System.Net.WebSockets;
using System.Reflection;
using System.Text.Json;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Core.Internals;
using Cnblogs.DashScope.Tests.Shared.Utils;
using NSubstitute;

namespace Cnblogs.DashScope.Sdk.UnitTests;

[Collection(nameof(SocketTestsCollection))]
public class DashScopeClientWebSocketTests
{
    private static readonly FieldInfo InnerSocketInfo =
        typeof(DashScopeClientWebSocket).GetField("_socket", BindingFlags.NonPublic | BindingFlags.Instance)
        ?? throw new InvalidOperationException(
            $"Can not found {nameof(DashScopeClientWebSocket)}._client, please update this test after refactoring");

    private static readonly PropertyInfo InnerRequestHeaderInfo =
        typeof(ClientWebSocketOptions).GetProperty("RequestHeaders", BindingFlags.NonPublic | BindingFlags.Instance)
        ?? throw new InvalidOperationException(
            $"Can not found {nameof(ClientWebSocketOptions)}.RequestHeaders property, please update this test after framework change");

    // the receive loop keeps its task to itself, its outcome (a closed socket, or the error of a
    // failed task) is what the tests below read from it
    private static readonly FieldInfo ReceiveTaskInfo =
        typeof(DashScopeClientWebSocket).GetField("_receiveTask", BindingFlags.NonPublic | BindingFlags.Instance)
        ?? throw new InvalidOperationException(
            $"Can not found {nameof(DashScopeClientWebSocket)}._receiveTask, please update this test after refactoring");

    [Fact]
    public void Constructor_UseApiKeyAndWorkspaceId_EnsureConfigured()
    {
        // Arrange
        const string apiKey = "apiKey";
        const string workspaceId = "workspaceId";

        // Act
        var client = new DashScopeClientWebSocket(apiKey, workspaceId);
        var headers = ExtractHeaders(client);

        // Assert
        Assert.Equal($"bearer {apiKey}", headers.GetValues("Authorization")?.First());
        Assert.Null(headers.GetValues("X-DashScope-DataInspection"));
        Assert.Equal(workspaceId, headers.GetValues("X-DashScope-WorkSpace")?.First());
        // the service ignores the misspelled one, it used to be sent here
        Assert.Null(headers.GetValues("X-DashScope-WorkspaceId"));
    }

    [Fact]
    public void Constructor_UseApiKeyWithoutWorkspaceId_EnsureConfigured()
    {
        // Arrange
        const string apiKey = "apiKey";

        // Act
        var client = new DashScopeClientWebSocket(apiKey);
        var headers = ExtractHeaders(client);

        // Assert
        Assert.Equal($"bearer {apiKey}", headers.GetValues("Authorization")?.First());
        Assert.Null(headers.GetValues("X-DashScope-DataInspection"));
        Assert.Null(headers.GetValues("X-DashScope-WorkSpace"));
    }

    [Fact]
    public void Constructor_EnableDataInspection_SetHeader()
    {
        // Arrange
        const string apiKey = "apiKey";

        // Act
        var client = new DashScopeClientWebSocket(apiKey, enableDataInspection: true);
        var headers = ExtractHeaders(client);

        // Assert
        Assert.Equal($"bearer {apiKey}", headers.GetValues("Authorization")?.First());
        Assert.Equal("enable", headers.GetValues("X-DashScope-DataInspection")?.First());
    }

    [Fact]
    public void Constructor_UsePreconfiguredSocket_EnsureConfigured()
    {
        // Arrange
        using var socket = new ClientWebSocketWrapper(new ClientWebSocket());

        // Act
        var client = new DashScopeClientWebSocket(socket);

        // Assert
        Assert.StrictEqual(socket, InnerSocketInfo.GetValue(client));
    }

    [Fact]
    public async Task ConnectAsync_InitialConnect_ChangeStateAsync()
    {
        // Arrange
        var socket = Substitute.For<IClientWebSocket>();
        var client = new DashScopeClientWebSocket(socket);
        var apiUri = new Uri("ws://test.com");

        // Act
        await client.ConnectAsync(apiUri);

        // Assert
        Assert.Equal(DashScopeWebSocketState.Ready, client.State);
        await socket.Received(1).ConnectAsync(Arg.Is(apiUri), Arg.Any<CancellationToken>());
        await socket.Received().ReceiveAsync(Arg.Any<ArraySegment<byte>>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ResetOutput_WithInitialOutput_CompleteThenCreateNewOutputAsync()
    {
        // Arrange
        var socket = Substitute.For<IClientWebSocket>();
        var client = new DashScopeClientWebSocket(socket);
        client.ResetOutput();
        var oldBinary = client.BinaryOutput;
        var oldJson = client.JsonOutput;
        var oldSignal = client.TaskStarted;

        // Act
        client.ResetOutput();

        // Assert
        Assert.False(await oldSignal);
        Assert.True(oldBinary.Completion.IsCompletedSuccessfully);
        Assert.NotSame(oldBinary, client.BinaryOutput);
        Assert.True(oldJson.Completion.IsCompletedSuccessfully);
        Assert.NotSame(oldJson, client.JsonOutput);
        Assert.NotSame(oldSignal, client.TaskStarted);
    }

    [Fact]
    public async Task SendMessageAsync_SocketClosed_ThrowAsync()
    {
        // Arrange
        var socket = Substitute.For<IClientWebSocket>();
        var client = new DashScopeClientWebSocket(socket);
        var snapshot = Snapshots.SpeechSynthesizer.RunTask;
        await client.CloseAsync();

        // Act
        var act = () => client.SendMessageAsync(snapshot.Message);

        // Assert
        await Assert.ThrowsAsync<InvalidOperationException>(act);
    }

    [Fact]
    public async Task SendMessageAsync_Connected_SendAsync()
    {
        // Arrange
        var socket = Substitute.For<IClientWebSocket>();
        var client = new DashScopeClientWebSocket(socket);
        var snapshot = Snapshots.SpeechSynthesizer.RunTask;

        // Act
        await client.ConnectAsync(new Uri(DashScopeDefaults.WebsocketBaseAddress()));
        await client.SendMessageAsync(snapshot.Message);

        // Assert
        await socket.Received().SendAsync(
            Arg.Is<ArraySegment<byte>>(s => Checkers.IsJsonEquivalent(s, snapshot.GetMessageJson())),
            WebSocketMessageType.Text,
            true,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ReceiveMessageAsync_ServerClosed_CloseAsync()
    {
        // Arrange
        var (_, dashScopeClientWebSocket, server) = await Sut.GetSocketTestClientAsync();

        // Act
        await server.WriteServerCloseAsync();

        // Assert
        // the receive loop records the close on another thread, wait for it
        await WaitUtils.UntilAsync(() => dashScopeClientWebSocket.State == DashScopeWebSocketState.Closed);
        Assert.Equal(DashScopeWebSocketState.Closed, dashScopeClientWebSocket.State);
        Assert.Equal(WebSocketCloseStatus.NormalClosure, server.CloseStatus);
    }

    [Fact]
    public async Task ReceiveMessageAsync_TaskStarted_UpdateStateToRunningAsync()
    {
        // Arrange
        var (_, clientWebSocket, server) = await Sut.GetSocketTestClientAsync();
        var snapshot = Snapshots.SpeechSynthesizer.TaskStarted;
        var taskStarted = clientWebSocket.TaskStarted;

        // Act
        await server.WriteServerMessageAsync(snapshot.GetMessageJson());
        var timeout = Task.Delay(2000); // socket handles message in other thread, wait for it.
        var any = await Task.WhenAny(timeout, taskStarted);

        // Assert
        Assert.Equal(any, taskStarted);
        Assert.Equal(DashScopeWebSocketState.RunningTask, clientWebSocket.State);
    }

    [Fact]
    public async Task ReceiveMessageAsync_TaskFinished_UpdateStateToReadyAsync()
    {
        // Arrange
        var (_, clientWebSocket, server) = await Sut.GetSocketTestClientAsync();
        await server.WriteServerMessageAsync(Snapshots.SpeechSynthesizer.TaskStarted.GetMessageJson());
        await clientWebSocket.TaskStarted;
        var snapshot = Snapshots.SpeechSynthesizer.TaskFinished;
        var binaryOutput = clientWebSocket.BinaryOutput;
        var jsonOutput = clientWebSocket.JsonOutput;

        // Act
        await server.WriteServerMessageAsync(snapshot.GetMessageJson());
        var json = await jsonOutput.ReadAllAsync().ToListAsync();

        // Assert
        Assert.True(binaryOutput.Completion.IsCompleted);
        Assert.True(jsonOutput.Completion.IsCompleted);
        Assert.Equal(2, json.Count);
        Assert.Equal(DashScopeWebSocketState.Ready, clientWebSocket.State);
    }

    [Fact]
    public async Task ReceiveMessageAsync_TaskFailed_CloseAndThrowAsync()
    {
        // Arrange
        var (_, clientWebSocket, server) = await Sut.GetSocketTestClientAsync();
        await server.WriteServerMessageAsync(Snapshots.SpeechSynthesizer.TaskStarted.GetMessageJson());
        await clientWebSocket.TaskStarted;
        var taskFailed = Snapshots.SpeechSynthesizer.TaskFailed;
        var binary = clientWebSocket.BinaryOutput;
        var json = clientWebSocket.JsonOutput;

        // Act
        await server.WriteServerMessageAsync(taskFailed.GetMessageJson());
        await server.WriteServerCloseAsync();
        var messages = await json.ReadAllAsync().ToListAsync();

        // Assert
        Assert.True(binary.Completion.IsCompleted);
        Assert.True(json.Completion.IsCompleted);
        Assert.Equal(2, messages.Count);
        Assert.Equal(DashScopeWebSocketState.Closed, clientWebSocket.State);
    }

    [Fact]
    public async Task ReceiveMessageAsync_TaskFailedWithoutAttributes_FaultsReceiveLoopWithTaskErrorAsync()
    {
        // Arrange
        var (_, clientWebSocket, server) = await Sut.GetSocketTestClientAsync();
        await server.WriteServerMessageAsync(Snapshots.SpeechSynthesizer.TaskStarted.GetMessageJson());
        await clientWebSocket.TaskStarted;
        // the service answers a failed synthesis without the attributes the other events carry
        var taskFailed = Snapshots.SpeechSynthesizerInvalidVoice.TaskFailed;
        Assert.Null(taskFailed.Message.Header.Attributes);
        var receiveTask = (Task)ReceiveTaskInfo.GetValue(clientWebSocket)!;

        // Act
        await server.WriteServerMessageAsync(taskFailed.GetMessageJson());
        await server.WriteServerCloseAsync();

        // Assert
        // the receive loop ends with the error of the task. It used to end with a
        // ChannelClosedException: the outputs were completed a second time, and the error never came out.
        var exception = await Assert.ThrowsAsync<DashScopeException>(() => receiveTask);
        Assert.Equal("InvalidParameter", exception.Error!.Code);
        Assert.Equal("[cosyvoice:]Engine return error code: 418", exception.Error.Message);
        Assert.Equal(string.Empty, exception.Error.RequestId);
        Assert.Equal(DashScopeWebSocketState.Closed, clientWebSocket.State);
    }

    [Fact]
    public async Task ReceiveMessageAsync_ReceiveBinary_WriteToBinaryOutputAsync()
    {
        // Arrange
        var (_, clientWebSocket, server) = await Sut.GetSocketTestClientAsync();
        await server.WriteServerMessageAsync(Snapshots.SpeechSynthesizer.TaskStarted.GetMessageJson());
        await clientWebSocket.TaskStarted;
        var expectedAudio = Snapshots.SpeechSynthesizer.AudioTts;
        var output = clientWebSocket.BinaryOutput;
        var audioTask = output.ReadAllAsync().ToArrayAsync();

        // Act
        await server.WriteServerMessageAsync(expectedAudio);
        await server.WriteServerMessageAsync(Snapshots.SpeechSynthesizer.TaskFinished.GetMessageJson());
        var audio = await audioTask;

        // Assert
        Assert.True(output.Completion.IsCompleted);
        Assert.Equal(expectedAudio, audio);
        Assert.Equal(DashScopeWebSocketState.Ready, clientWebSocket.State);
    }

    [Fact]
    public async Task ReceiveMessageAsync_ReceiveLongBinary_WriteOneChunkPerReceivedPartAsync()
    {
        // Arrange
        var (_, clientWebSocket, server) = await Sut.GetSocketTestClientAsync();
        await server.WriteServerMessageAsync(Snapshots.SpeechSynthesizer.TaskStarted.GetMessageJson());
        await clientWebSocket.TaskStarted;
        // one message of the service, longer than the 4096 bytes the socket reads at once
        var audio = Snapshots.SpeechSynthesizer.AudioTtsFull;
        var chunks = clientWebSocket.BinaryChunks;
        var partsTask = chunks.ReadAllAsync().Select(part => part.ToArray()).ToListAsync();

        // Act
        await server.WriteServerMessageAsync(audio);
        await server.WriteServerMessageAsync(Snapshots.SpeechSynthesizer.TaskFinished.GetMessageJson());
        var parts = await partsTask;

        // Assert
        Assert.Equal(new[] { 4096, 4096, 4096, 4096, 701 }, parts.Select(part => part.Length).ToArray());
        Assert.Equal(audio, parts.SelectMany(part => part).ToArray());
        Assert.True(chunks.Completion.IsCompleted);
    }

    [Fact]
    public async Task ReceiveMessageAsync_ReceiveLongText_AssembleThePartsOfTheMessageAsync()
    {
        // Arrange
        var (_, clientWebSocket, server) = await Sut.GetSocketTestClientAsync();
        // longer than the 4096 bytes the socket reads at once, the fake delivers it in parts
        var message = Snapshots.SpeechSynthesizer.GetLongResultGeneratedJson();
        Assert.True(message.Length > 1024 * 8);
        var output = clientWebSocket.JsonOutput;
        var messagesTask = output.ReadAllAsync().ToListAsync();

        // Act
        await server.WriteServerMessageAsync(message);
        await server.WriteServerMessageAsync(Snapshots.SpeechSynthesizer.TaskFinished.GetMessageJson());
        var messages = await messagesTask;

        // Assert
        // the parts after the first one used to be read as messages of their own: the first one
        // failed to deserialize and closed the socket, the event never reached the output
        Assert.Equal(2, messages.Count);
        Assert.Equal("result-generated", messages[0].Header.Event);
        Assert.Equal(
            130,
            messages[0].Payload.Output.GetProperty("sentence").GetProperty("words").GetArrayLength());
        Assert.Equal("task-finished", messages[1].Header.Event);
        Assert.Equal(DashScopeWebSocketState.Ready, clientWebSocket.State);
    }

    [Fact]
    public async Task TaskStarted_ServerClosesBeforeTaskStarted_CompletesWithErrorAsync()
    {
        // Arrange
        var (_, clientWebSocket, server) = await Sut.GetSocketTestClientAsync();
        var taskStarted = clientWebSocket.TaskStarted;
        var json = clientWebSocket.JsonOutput;

        // Act
        await server.WriteServerCloseAsync();

        // Assert
        // the wait gives up instead of staying pending forever, the outputs end with the socket
        await WaitUtils.UntilAsync(() => taskStarted.IsCompleted, 5000);
        var exception = await Assert.ThrowsAsync<DashScopeException>(() => taskStarted);
        Assert.Contains("before the task started", exception.Message);
        Assert.True(json.Completion.IsCompleted);
        Assert.Equal(DashScopeWebSocketState.Closed, clientWebSocket.State);
    }

    [Fact]
    public async Task TaskStarted_MessageFailsToDeserializeBeforeTaskStarted_CompletesWithErrorAsync()
    {
        // Arrange
        var (_, clientWebSocket, server) = await Sut.GetSocketTestClientAsync();
        var taskStarted = clientWebSocket.TaskStarted;

        // Act
        await server.WriteServerMessageAsync("{\"header\":{\"event\":");

        // Assert
        // the message can not be read, the socket is closed for it
        await WaitUtils.UntilAsync(() => taskStarted.IsCompleted, 5000);
        await Assert.ThrowsAsync<DashScopeException>(() => taskStarted);
        Assert.Equal(DashScopeWebSocketState.Closed, clientWebSocket.State);
    }

    [Fact]
    public async Task TaskStarted_SocketDisposedBeforeTaskStarted_CompletesWithErrorAsync()
    {
        // Arrange
        var (_, clientWebSocket, _) = await Sut.GetSocketTestClientAsync();
        var taskStarted = clientWebSocket.TaskStarted;

        // Act
        clientWebSocket.Dispose();

        // Assert
        // the signal is completed on the spot, there is nothing left to wait for
        Assert.True(taskStarted.IsCompleted);
        await Assert.ThrowsAsync<DashScopeException>(() => taskStarted);
    }

    [Fact]
    public async Task ReceiveMessageAsync_MessageFailsToDeserialize_CompletesOutputsWithTheErrorAsync()
    {
        // Arrange
        var (_, clientWebSocket, server) = await Sut.GetSocketTestClientAsync();
        await server.WriteServerMessageAsync(Snapshots.SpeechSynthesizer.TaskStarted.GetMessageJson());
        await clientWebSocket.TaskStarted;
        var json = clientWebSocket.JsonOutput;
        var chunks = clientWebSocket.BinaryChunks;
        var events = new List<DashScopeWebSocketResponse<JsonElement>>();

        // Act
        await server.WriteServerMessageAsync("{\"header\":{\"event\":");
        var jsonException = await Assert.ThrowsAnyAsync<JsonException>(
            async () =>
            {
                await foreach (var response in json.ReadAllAsync())
                {
                    events.Add(response);
                }
            });
        var chunksException = await Assert.ThrowsAnyAsync<JsonException>(async () => await chunks.ReadAllAsync().ToListAsync());

        // Assert
        // the event received before is still delivered, then the error comes in place of a silent end
        Assert.Single(events);
        Assert.Equal("task-started", events[0].Header.Event);
        Assert.Equal(chunksException, jsonException);
        Assert.Equal(DashScopeWebSocketState.Closed, clientWebSocket.State);
    }

    [Fact]
    public async Task ReceiveMessageAsync_MessageWithoutHeader_CompletesOutputsWithTheErrorAsync()
    {
        // Arrange
        var (_, clientWebSocket, server) = await Sut.GetSocketTestClientAsync();
        var json = clientWebSocket.JsonOutput;

        // Act
        // an event of the realtime API, which carries no header
        await server.WriteServerMessageAsync(
            "{\"event_id\":\"event_1\",\"type\":\"response.audio.delta\",\"delta\":\"AAAA\"}");
        var reading = json.ReadAllAsync().ToListAsync().AsTask();

        // Assert
        // the loop used to fail on the missing header, with the outputs left pending forever
        Assert.Same(reading, await Task.WhenAny(reading, Task.Delay(5000)));
        var exception = await Assert.ThrowsAnyAsync<JsonException>(() => reading);
        Assert.Contains("no header", exception.Message);
        Assert.Equal(DashScopeWebSocketState.Closed, clientWebSocket.State);
    }

    [Fact]
    public async Task ReceiveMessageAsync_ConnectionFails_CompletesOutputsWithTheErrorAsync()
    {
        // Arrange
        var (_, clientWebSocket, _) = await Sut.GetSocketTestClientAsync();
        var json = clientWebSocket.JsonOutput;
        var chunks = clientWebSocket.BinaryChunks;
        // nothing arrives: the fake gives up on a message after a second, like a connection that broke

        // Act
        var events = json.ReadAllAsync().ToListAsync().AsTask();
        var parts = chunks.ReadAllAsync().ToListAsync().AsTask();

        // Assert
        await Assert.ThrowsAnyAsync<TimeoutException>(() => events);
        await Assert.ThrowsAnyAsync<TimeoutException>(() => parts);
        Assert.Equal(DashScopeWebSocketState.Closed, clientWebSocket.State);
    }

    [Fact]
    public async Task ReceiveMessageAsync_ReceiveCanceled_CompletesOutputsWithoutErrorAsync()
    {
        // Arrange
        var socket = new FakeClientWebSocket();
        var clientWebSocket = new DashScopeClientWebSocket(socket);
        using var cancellation = new CancellationTokenSource();
        await clientWebSocket.ConnectAsync(
            new Uri(DashScopeDefaults.WebsocketBaseAddress()),
            cancellation.Token);
        clientWebSocket.ResetOutput();
        var json = clientWebSocket.JsonOutput;

        // Act
        cancellation.CancelAfter(TimeSpan.FromMilliseconds(100));

        // Assert
        // a cancellation tears the socket down on purpose, it is not an error for the consumers
        await WaitUtils.UntilAsync(() => json.Completion.IsCompleted);
        Assert.True(json.Completion.IsCompletedSuccessfully);
        Assert.Empty(await json.ReadAllAsync().ToListAsync());
    }

    [Fact]
    public async Task Dispose_ManuallyCalled_DisposeSocketAndOutputTogetherAsync()
    {
        // Arrange
        var (_, clientWebSocket, server) = await Sut.GetSocketTestClientAsync();
        var output = clientWebSocket.BinaryOutput;
        var json = clientWebSocket.JsonOutput;

        // Act
        clientWebSocket.Dispose();

        // Assert
        // the disposal tears the socket down on purpose, the outputs end without an error
        Assert.True(output.Completion.IsCompletedSuccessfully);
        Assert.True(json.Completion.IsCompletedSuccessfully);
        Assert.Equal(DashScopeWebSocketState.Closed, clientWebSocket.State);
        Assert.True(server.DisposeCalled);
    }

    private static WebHeaderCollection ExtractHeaders(DashScopeClientWebSocket socket)
    {
        var obj = InnerSocketInfo.GetValue(socket);
        if (obj is not IClientWebSocket clientWebSocket)
        {
            throw new InvalidOperationException($"Get null when trying to fetch {InnerSocketInfo.Name}");
        }

        obj = InnerRequestHeaderInfo.GetValue(clientWebSocket.Options);
        if (obj is not WebHeaderCollection headers)
        {
            throw new InvalidOperationException(
                $"Wrong type or null when trying to fetch {InnerRequestHeaderInfo.Name}");
        }

        return headers;
    }
}
