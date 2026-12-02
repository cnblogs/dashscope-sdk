using System.Text.Json;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Tests.Shared.Utils;

namespace Cnblogs.DashScope.Sdk.UnitTests;

[Collection(nameof(SocketTestsCollection))]
public class SpeechSynthesizerSerializationTests
{
    [Fact]
    public async Task RunTask_SpecifyTaskId_SuccessAsync()
    {
        // Arrange
        var (client, _, server) = await Sut.GetSocketTestClientAsync();
        var snapshot = Snapshots.SpeechSynthesizer.RunTask;
        var taskStartedEvent = Snapshots.SpeechSynthesizer.TaskStarted;
        server.Playlist.Enqueue(async s => await s.WriteServerMessageAsync(taskStartedEvent.GetMessageJson()));

        // Act
        using var session = await client.CreateSpeechSynthesizerSocketSessionAsync(snapshot.Message.Payload.Model!);
        var taskId = await session.RunTaskAsync(snapshot.Message.Header.TaskId, snapshot.Message.Payload.Parameters!);

        // Assert
        Assert.Equal(snapshot.Message.Header.TaskId, taskId);
        Assert.True(Checkers.IsJsonEquivalent(server.ServerReceivedMessages.First(), snapshot.GetMessageJson()));
    }

    [Fact]
    public async Task RunTask_GenerateTaskId_SuccessAsync()
    {
        // Arrange
        var (client, _, server) = await Sut.GetSocketTestClientAsync();
        var snapshot = Snapshots.SpeechSynthesizer.RunTask;
        var taskStartedEvent = Snapshots.SpeechSynthesizer.TaskStarted;
        server.Playlist.Enqueue(async s => await s.WriteServerMessageAsync(taskStartedEvent.GetMessageJson()));

        // Act
        using var session = await client.CreateSpeechSynthesizerSocketSessionAsync(snapshot.Message.Payload.Model!);
        var taskId = await session.RunTaskAsync(snapshot.Message.Payload.Parameters!);

        // Assert
        var json = snapshot.GetMessageJson().Replace(snapshot.Message.Header.TaskId, taskId);
        Assert.True(Checkers.IsJsonEquivalent(server.ServerReceivedMessages.First(), json));
    }

    [Fact]
    public async Task ContinueTask_WithInput_SuccessAsync()
    {
        // Arrange
        var (client, _, server) = await Sut.GetSocketTestClientAsync();
        var runTask = Snapshots.SpeechSynthesizer.RunTask;
        var continueTask = Snapshots.SpeechSynthesizer.ContinueTask;
        var taskStartedEvent = Snapshots.SpeechSynthesizer.TaskStarted;
        server.Playlist.Enqueue(async s => await s.WriteServerMessageAsync(taskStartedEvent.GetMessageJson()));

        // Act
        using var session = await client.CreateSpeechSynthesizerSocketSessionAsync(runTask.Message.Payload.Model!);
        await session.RunTaskAsync(runTask.Message.Header.TaskId, runTask.Message.Payload.Parameters!);
        await session.ContinueTaskAsync(continueTask.Message.Header.TaskId, continueTask.Message.Payload.Input.Text!);

        // Assert
        Assert.True(Checkers.IsJsonEquivalent(server.ServerReceivedMessages.Last(), continueTask.GetMessageJson()));
    }

    [Fact]
    public async Task FinishTask_NoPayload_SuccessAsync()
    {
        // Arrange
        var (client, _, server) = await Sut.GetSocketTestClientAsync();
        var runTask = Snapshots.SpeechSynthesizer.RunTask;
        var continueTask = Snapshots.SpeechSynthesizer.ContinueTask;
        var finishTask = Snapshots.SpeechSynthesizer.FinishTask;
        var taskStartedEvent = Snapshots.SpeechSynthesizer.TaskStarted;
        server.Playlist.Enqueue(async s => await s.WriteServerMessageAsync(taskStartedEvent.GetMessageJson()));

        // Act
        using var session = await client.CreateSpeechSynthesizerSocketSessionAsync(runTask.Message.Payload.Model!);
        await session.RunTaskAsync(runTask.Message.Header.TaskId, runTask.Message.Payload.Parameters!);
        await session.ContinueTaskAsync(continueTask.Message.Header.TaskId, continueTask.Message.Payload.Input.Text!);
        await session.FinishTaskAsync(finishTask.Message.Header.TaskId);

        // Assert
        Assert.True(Checkers.IsJsonEquivalent(server.ServerReceivedMessages.Last(), finishTask.GetMessageJson()));
    }

    [Fact]
    public async Task CancelTask_AfterRunTask_SuccessAsync()
    {
        // Arrange
        var (client, _, server) = await Sut.GetSocketTestClientAsync();
        var runTask = Snapshots.SpeechSynthesizer.RunTask;
        var cancelTask = Snapshots.SpeechSynthesizer.CancelTask;
        var taskStartedEvent = Snapshots.SpeechSynthesizer.TaskStarted;
        var taskFinishedEvent = Snapshots.SpeechSynthesizer.TaskFinishedAfterCancel;
        server.Playlist.Enqueue(async s => await s.WriteServerMessageAsync(taskStartedEvent.GetMessageJson()));
        server.Playlist.Enqueue(async s =>
        {
            await s.WriteServerMessageAsync(taskFinishedEvent.GetMessageJson());
            await s.WriteServerCloseAsync();
        });

        // Act
        using var session = await client.CreateSpeechSynthesizerSocketSessionAsync(runTask.Message.Payload.Model!);
        await session.RunTaskAsync(runTask.Message.Header.TaskId, runTask.Message.Payload.Parameters!);
        await session.CancelAsync(cancelTask.Message.Header.TaskId);
        var jsonEvents = await session.GetMessagesAsync().ToListAsync();

        // Assert
        Assert.True(Checkers.IsJsonEquivalent(server.ServerReceivedMessages.Last(), cancelTask.GetMessageJson()));
        Assert.Equal(2, jsonEvents.Count); // task-started, task-finished
        Assert.Equivalent(taskFinishedEvent.Message, jsonEvents.Last());
    }

    [Fact]
    public async Task ResultGenerated_WithBinary_SuccessAsync()
    {
        // Arrange
        var (client, _, server) = await Sut.GetSocketTestClientAsync();
        var runTask = Snapshots.SpeechSynthesizer.RunTask;
        var finishTask = Snapshots.SpeechSynthesizer.FinishTask;
        var resultGenerated = Snapshots.SpeechSynthesizer.ResultGenerated;
        var ttsBinary = Snapshots.SpeechSynthesizer.AudioTts;
        var taskStartedEvent = Snapshots.SpeechSynthesizer.TaskStarted;
        server.Playlist.Enqueue(async s => await s.WriteServerMessageAsync(taskStartedEvent.GetMessageJson()));
        server.Playlist.Enqueue(async s =>
        {
            await s.WriteServerMessageAsync(resultGenerated.GetMessageJson());
            await s.WriteServerMessageAsync(ttsBinary);
            await s.WriteServerCloseAsync();
        });

        // Act
        using var session = await client.CreateSpeechSynthesizerSocketSessionAsync(runTask.Message.Payload.Model!);
        await session.RunTaskAsync(runTask.Message.Header.TaskId, runTask.Message.Payload.Parameters!);
        await session.FinishTaskAsync(finishTask.Message.Header.TaskId);
        var jsonEvents = await session.GetMessagesAsync().ToListAsync();
        var binaryContent = await session.GetAudioAsync().ToArrayAsync();

        // Assert
        Assert.Equivalent(ttsBinary, binaryContent);
        Assert.Equal(2, jsonEvents.Count); // task-started, result-generated
        Assert.Equivalent(resultGenerated.Message, jsonEvents.Last());
    }

    [Fact]
    public async Task GetAudioChunks_WithBinaryAudio_YieldsOneChunkPerMessageAsync()
    {
        // Arrange
        var (client, _, server) = await Sut.GetSocketTestClientAsync();
        var runTask = Snapshots.SpeechSynthesizer.RunTask;
        var finishTask = Snapshots.SpeechSynthesizer.FinishTask;
        var taskStarted = Snapshots.SpeechSynthesizer.TaskStarted;
        var taskFinished = Snapshots.SpeechSynthesizer.TaskFinished;
        var first = Snapshots.SpeechSynthesizer.AudioTts;
        var second = Snapshots.SpeechSynthesizer.AudioTtsFull[1000..3048];
        server.Playlist.Enqueue(async s => await s.WriteServerMessageAsync(taskStarted.GetMessageJson()));
        server.Playlist.Enqueue(async s =>
        {
            await s.WriteServerMessageAsync(first);
            await s.WriteServerMessageAsync(second);
            await s.WriteServerMessageAsync(taskFinished.GetMessageJson());
        });

        // Act
        using var session = await client.CreateSpeechSynthesizerSocketSessionAsync(runTask.Message.Payload.Model!);
        await session.RunTaskAsync(runTask.Message.Header.TaskId, runTask.Message.Payload.Parameters!);
        await session.FinishTaskAsync(finishTask.Message.Header.TaskId);
        var chunks = await session.GetAudioChunksAsync().ToListAsync();

        // Assert
        // both messages fit into what the socket reads at once, so each of them is one chunk
        Assert.Equal(new[] { 1000, 2048 }, chunks.Select(chunk => chunk.Length).ToArray());
        Assert.Equal(first, chunks[0].ToArray());
        Assert.Equal(second, chunks[1].ToArray());
    }

    [Fact]
    public async Task GetMessagesAsync_SentenceEndLongerThanTheReceiveBuffer_YieldsTheWholeEventAsync()
    {
        // Arrange
        var (client, _, server) = await Sut.GetSocketTestClientAsync();
        var runTask = Snapshots.SpeechSynthesizer.RunTask;
        var finishTask = Snapshots.SpeechSynthesizer.FinishTask;
        var taskStarted = Snapshots.SpeechSynthesizer.TaskStarted;
        var taskFinished = Snapshots.SpeechSynthesizer.TaskFinished;
        // with word timestamps on, every sentence-end event repeats all the words spoken so far
        var longResultGenerated = Snapshots.SpeechSynthesizer.GetLongResultGeneratedJson();
        server.Playlist.Enqueue(async s => await s.WriteServerMessageAsync(taskStarted.GetMessageJson()));
        server.Playlist.Enqueue(async s =>
        {
            await s.WriteServerMessageAsync(longResultGenerated);
            await s.WriteServerMessageAsync(taskFinished.GetMessageJson());
            await s.WriteServerCloseAsync();
        });

        // Act
        using var session = await client.CreateSpeechSynthesizerSocketSessionAsync(runTask.Message.Payload.Model!);
        await session.RunTaskAsync(runTask.Message.Header.TaskId, runTask.Message.Payload.Parameters!);
        await session.FinishTaskAsync(finishTask.Message.Header.TaskId);
        var events = await session.GetMessagesAsync().ToListAsync();

        // Assert
        // the event used to be cut to its first 4096 bytes, which failed to deserialize and
        // closed the socket: the stream ended without the task-finished event
        Assert.Equal(3, events.Count); // task-started, result-generated, task-finished
        Assert.Equal(130, events[1].Payload.Output!.Sentence!.Words!.Length);
        Assert.Equal("task-finished", events[2].Header.Event);
    }

    [Fact]
    public async Task RunTask_ConnectionClosedBeforeTaskStarted_ThrowsAsync()
    {
        // Arrange
        var (client, _, server) = await Sut.GetSocketTestClientAsync();
        var runTask = Snapshots.SpeechSynthesizer.RunTask;
        // the server closes the connection instead of answering the run-task
        server.Playlist.Enqueue(async s => await s.WriteServerCloseAsync());
        using var session = await client.CreateSpeechSynthesizerSocketSessionAsync(runTask.Message.Payload.Model!);

        // Act
        var call = session.RunTaskAsync(runTask.Message.Header.TaskId, runTask.Message.Payload.Parameters!);

        // Assert
        // the wait used to stay pending forever
        Assert.Same(call, await Task.WhenAny(call, Task.Delay(5000)));
        var exception = await Assert.ThrowsAsync<DashScopeException>(() => call);
        Assert.Contains("before the task started", exception.Message);
    }

    [Fact]
    public async Task RunTask_CanceledWhileWaitingForTaskStarted_ThrowsOperationCanceledAsync()
    {
        // Arrange
        var (client, _, _) = await Sut.GetSocketTestClientAsync();
        var runTask = Snapshots.SpeechSynthesizer.RunTask;
        using var cancellation = new CancellationTokenSource();
        // the server never answers the run-task, the caller gives up on it
        cancellation.CancelAfter(TimeSpan.FromMilliseconds(200));
        using var session = await client.CreateSpeechSynthesizerSocketSessionAsync(runTask.Message.Payload.Model!);

        // Act
        var call = session.RunTaskAsync(
            runTask.Message.Header.TaskId,
            runTask.Message.Payload.Parameters!,
            null,
            cancellation.Token);

        // Assert
        // the wait used to ignore the token
        Assert.Same(call, await Task.WhenAny(call, Task.Delay(5000)));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => call);
    }

    [Fact]
    public async Task GetMessagesAsync_EventFailsToDeserialize_ThrowsAfterTheEventsReceivedAsync()
    {
        // Arrange
        var (client, _, server) = await Sut.GetSocketTestClientAsync();
        var runTask = Snapshots.SpeechSynthesizer.RunTask;
        var taskStarted = Snapshots.SpeechSynthesizer.TaskStarted;
        server.Playlist.Enqueue(async s =>
        {
            await s.WriteServerMessageAsync(taskStarted.GetMessageJson());
            // cut short: the SDK can not read it
            await s.WriteServerMessageAsync(Snapshots.SpeechSynthesizer.ResultGenerated.GetMessageJson()[..100]);
        });
        using var session = await client.CreateSpeechSynthesizerSocketSessionAsync(runTask.Message.Payload.Model!);
        await session.RunTaskAsync(runTask.Message.Header.TaskId, runTask.Message.Payload.Parameters!);
        var events = new List<DashScopeWebSocketResponse<SpeechSynthesizerOutput>>();

        // Act
        var messagesException = await Assert.ThrowsAnyAsync<JsonException>(
            async () =>
            {
                await foreach (var message in session.GetMessagesAsync())
                {
                    events.Add(message);
                }
            });
        var audioException = await Assert.ThrowsAnyAsync<JsonException>(
            async () => await session.GetAudioChunksAsync().ToListAsync());

        // Assert
        // the streams used to end silently, with the session waiting for a task-finished that never came
        Assert.Single(events); // task-started
        Assert.Equal(audioException, messagesException);
    }

    [Fact]
    public async Task TaskFinished_ServerClose_SuccessAsync()
    {
        // Arrange
        var (client, _, server) = await Sut.GetSocketTestClientAsync();
        var runTask = Snapshots.SpeechSynthesizer.RunTask;
        var finishTask = Snapshots.SpeechSynthesizer.FinishTask;
        var resultGenerated = Snapshots.SpeechSynthesizer.ResultGenerated;
        var taskFinished = Snapshots.SpeechSynthesizer.TaskFinished;
        var ttsBinary = Snapshots.SpeechSynthesizer.AudioTts;
        var taskStartedEvent = Snapshots.SpeechSynthesizer.TaskStarted;
        server.Playlist.Enqueue(async s => await s.WriteServerMessageAsync(taskStartedEvent.GetMessageJson()));
        server.Playlist.Enqueue(async s =>
        {
            await s.WriteServerMessageAsync(resultGenerated.GetMessageJson());
            await s.WriteServerMessageAsync(ttsBinary);
            await s.WriteServerMessageAsync(taskFinished.GetMessageJson());
            await s.WriteServerCloseAsync();
        });

        // Act
        using var session = await client.CreateSpeechSynthesizerSocketSessionAsync(runTask.Message.Payload.Model!);
        await session.RunTaskAsync(runTask.Message.Header.TaskId, runTask.Message.Payload.Parameters!);
        await session.FinishTaskAsync(finishTask.Message.Header.TaskId);
        var jsonEvents = await session.GetMessagesAsync().ToListAsync();
        var binaryContent = await session.GetAudioAsync().ToArrayAsync();

        // Assert
        Assert.Equivalent(ttsBinary, binaryContent);
        Assert.Equal(3, jsonEvents.Count); // task-started, result-generated, task-finished
        Assert.Equivalent(taskFinished.Message, jsonEvents.Last());
    }

    [Fact]
    public async Task TaskFailed_ServerClose_SuccessAsync()
    {
        // Arrange
        var (client, _, server) = await Sut.GetSocketTestClientAsync();
        var runTask = Snapshots.SpeechSynthesizer.RunTask;
        var finishTask = Snapshots.SpeechSynthesizer.FinishTask;
        var taskFailed = Snapshots.SpeechSynthesizer.TaskFailed;
        var taskStarted = Snapshots.SpeechSynthesizer.TaskStarted;
        server.Playlist.Enqueue(async s => await s.WriteServerMessageAsync(taskStarted.GetMessageJson()));
        server.Playlist.Enqueue(async s =>
        {
            await s.WriteServerMessageAsync(taskFailed.GetMessageJson());
            await s.WriteServerCloseAsync();
        });

        // Act
        using var session = await client.CreateSpeechSynthesizerSocketSessionAsync(runTask.Message.Payload.Model!);
        await session.RunTaskAsync(runTask.Message.Header.TaskId, runTask.Message.Payload.Parameters!);
        await session.FinishTaskAsync(finishTask.Message.Header.TaskId);
        var jsonEvents = await session.GetMessagesAsync().ToListAsync();
        var binaryContent = await session.GetAudioAsync().ToArrayAsync();

        // Assert
        Assert.Empty(binaryContent);
        Assert.Equal(2, jsonEvents.Count); // task-started, task-failed
        Assert.Equivalent(taskFailed.Message, jsonEvents.Last());
    }

    [Fact]
    public async Task FullFlow_InvalidVoice_TaskFailedAfterFinishTaskAsync()
    {
        // Arrange
        var (client, _, server) = await Sut.GetSocketTestClientAsync();
        var runTask = Snapshots.SpeechSynthesizerInvalidVoice.RunTask;
        var continueTask = Snapshots.SpeechSynthesizerInvalidVoice.ContinueTask;
        var finishTask = Snapshots.SpeechSynthesizerInvalidVoice.FinishTask;
        var taskStarted = Snapshots.SpeechSynthesizerInvalidVoice.TaskStarted;
        var taskFailed = Snapshots.SpeechSynthesizerInvalidVoice.TaskFailed;
        server.Playlist.Enqueue(async s => await s.WriteServerMessageAsync(taskStarted.GetMessageJson()));
        // the voice is only looked up once the input is complete: the task fails after the finish-task
        server.Playlist.Enqueue(_ => Task.CompletedTask);
        server.Playlist.Enqueue(async s =>
        {
            await s.WriteServerMessageAsync(taskFailed.GetMessageJson());
            await s.WriteServerCloseAsync();
        });

        // Act
        using var session = await client.CreateSpeechSynthesizerSocketSessionAsync(runTask.Message.Payload.Model!);
        await session.RunTaskAsync(runTask.Message.Header.TaskId, runTask.Message.Payload.Parameters!);
        await session.ContinueTaskAsync(continueTask.Message.Header.TaskId, continueTask.Message.Payload.Input.Text!);
        await session.FinishTaskAsync(finishTask.Message.Header.TaskId);
        var jsonEvents = await session.GetMessagesAsync().ToListAsync();
        var binaryContent = await session.GetAudioAsync().ToArrayAsync();

        // Assert
        Assert.True(Checkers.IsJsonEquivalent(server.ServerReceivedMessages[0], runTask.GetMessageJson()));
        Assert.True(Checkers.IsJsonEquivalent(server.ServerReceivedMessages[1], continueTask.GetMessageJson()));
        Assert.True(Checkers.IsJsonEquivalent(server.ServerReceivedMessages[2], finishTask.GetMessageJson()));
        Assert.Empty(binaryContent);
        Assert.Equal(2, jsonEvents.Count); // task-started, task-failed
        Assert.Equivalent(taskFailed.Message, jsonEvents.Last());
    }

    [Fact]
    public async Task Dispose_DisposedByUsings_ReturnSocketAsync()
    {
        // Arrange
        var (client, _, server) = await Sut.GetSocketTestClientAsync();
        var runTask = Snapshots.SpeechSynthesizer.RunTask;
        var finishTask = Snapshots.SpeechSynthesizer.FinishTask;
        var resultGenerated = Snapshots.SpeechSynthesizer.ResultGenerated;
        var taskFinished = Snapshots.SpeechSynthesizer.TaskFinished;
        var ttsBinary = Snapshots.SpeechSynthesizer.AudioTts;
        var taskStartedEvent = Snapshots.SpeechSynthesizer.TaskStarted;
        server.Playlist.Enqueue(async s => await s.WriteServerMessageAsync(taskStartedEvent.GetMessageJson()));
        server.Playlist.Enqueue(async s =>
        {
            await s.WriteServerMessageAsync(resultGenerated.GetMessageJson());
            await s.WriteServerMessageAsync(ttsBinary);
            await s.WriteServerMessageAsync(taskFinished.GetMessageJson());
        });

        // Act
        using (var session = await client.CreateSpeechSynthesizerSocketSessionAsync(runTask.Message.Payload.Model!))
        {
            await session.RunTaskAsync(runTask.Message.Header.TaskId, runTask.Message.Payload.Parameters!);
            await session.FinishTaskAsync(finishTask.Message.Header.TaskId);
        }

        // Assert
        Assert.False(server.DisposeCalled);
    }
}
