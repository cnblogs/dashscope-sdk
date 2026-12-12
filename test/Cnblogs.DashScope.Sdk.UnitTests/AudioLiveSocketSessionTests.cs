using System.Text.Json.Nodes;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Tests.Shared.Utils;

namespace Cnblogs.DashScope.Sdk.UnitTests;

[Collection(nameof(SocketTestsCollection))]
public class AudioLiveSocketSessionTests
{
    [Fact]
    public async Task Connect_WaitSessionCreated_SuccessAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        var sessionCreated = Snapshots.AudioLive.SessionCreated;
        await server.WriteServerMessageAsync(sessionCreated.GetMessageJson());
        using var session = new AudioLiveSocketSession(server);

        // Act
        var sessionConfig = await session.StartAsync();

        // Assert
        Assert.Equivalent(sessionCreated.Message.Session, sessionConfig);
        Assert.Equal("duplex", sessionConfig.TurnDetection?.Type);
        Assert.Equal("pcm16", sessionConfig.InputAudioFormat);
    }

    [Fact]
    public async Task UpdateSession_AppliesConfiguration_SuccessAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        var sessionCreated = Snapshots.AudioLive.SessionCreated;
        var sessionUpdated = Snapshots.AudioLive.SessionUpdated;
        var sessionUpdate = Snapshots.AudioLive.SessionUpdate;
        await server.WriteServerMessageAsync(sessionCreated.GetMessageJson());
        server.Playlist.Enqueue(async s =>
        {
            // the usage heartbeat passes by while the configuration is applied
            await s.WriteServerMessageAsync(Snapshots.AudioLive.UsageUpdated.GetMessageJson());
            await s.WriteServerMessageAsync(sessionUpdated.GetMessageJson());
        });
        using var session = new AudioLiveSocketSession(server);
        await session.StartAsync();

        // Act
        var updated = await session.UpdateSessionAsync(
            new AudioLiveSession
            {
                Model = "qwen-audio-3.1-realtime-flash",
                Delegation = new AudioLiveDelegation { Type = "client" }
            });

        // Assert
        Assert.True(Checkers.IsJsonEquivalent(
            Checkers.NormalizeEventId(server, 0, sessionUpdate.GetMessageJson()),
            sessionUpdate.GetMessageJson()));
        Assert.Equivalent(sessionUpdated.Message.Session, updated);
        // the applied session answers without a turn_detection, the duplex of the entry point
        // is gone
        Assert.Null(updated.TurnDetection);
    }

    [Fact]
    public async Task AppendAudio_ChunkedIntoAppendEvents_SuccessAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        var sessionCreated = Snapshots.AudioLive.SessionCreated;
        await server.WriteServerMessageAsync(sessionCreated.GetMessageJson());
        for (var i = 0; i < 39; i++)
        {
            server.Playlist.Enqueue(_ => Task.CompletedTask); // append has no ack, 123520 bytes / 3200
        }

        using var session = new AudioLiveSocketSession(server);
        await session.StartAsync();

        // Act
        await using var audio = File.OpenRead(Path.Combine("RawHttpData", "socket-qwen-audio-live.input.pcm"));
        await session.AppendAudioAsync(audio);

        // Assert
        // 39 appends, the audio is base64 encoded inside the json
        Assert.Equal(39, server.ServerReceivedMessages.Count);
        var firstAppend = Checkers.GetSentMessage(server, 0);
        Assert.Equal("session.input_audio.append", firstAppend["type"]!.GetValue<string>());
        Assert.Equal(
            3200,
            Convert.FromBase64String(firstAppend["audio"]!.GetValue<string>()).Length);
    }

    [Fact]
    public async Task MuteUnmute_EchoesClientEventId_SuccessAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        var sessionCreated = Snapshots.AudioLiveMute.SessionCreated;
        var sessionUpdated = Snapshots.AudioLiveMute.SessionUpdated;
        var muted = Snapshots.AudioLiveMute.Muted;
        var unmuted = Snapshots.AudioLiveMute.Unmuted;
        await server.WriteServerMessageAsync(sessionCreated.GetMessageJson());
        server.Playlist.Enqueue(async s => await s.WriteServerMessageAsync(sessionUpdated.GetMessageJson()));
        server.Playlist.Enqueue(async s => await s.WriteServerMessageAsync(muted.GetMessageJson()));
        server.Playlist.Enqueue(async s => await s.WriteServerMessageAsync(unmuted.GetMessageJson()));
        using var session = new AudioLiveSocketSession(server);
        await session.StartAsync();
        await session.UpdateSessionAsync(
            new AudioLiveSession
            {
                Model = "qwen-audio-3.1-realtime-flash",
                Delegation = new AudioLiveDelegation { Type = "client" }
            });

        // Act
        var mutedEvent = await session.MuteInputAudioAsync();
        var unmutedEvent = await session.UnmuteInputAudioAsync();

        // Assert
        Assert.Equivalent(muted.Message, mutedEvent);
        Assert.Equivalent(unmuted.Message, unmutedEvent);
        // the mute goes out with a generated event_id, the unmute with another one
        var muteEventId = Checkers.GetSentMessage(server, 1)["event_id"]!.GetValue<string>();
        var unmuteEventId = Checkers.GetSentMessage(server, 2)["event_id"]!.GetValue<string>();
        Assert.NotEqual(muteEventId, unmuteEventId);
    }

    [Fact]
    public async Task CreateItem_SendsTextMessage_SuccessAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        var sessionCreated = Snapshots.AudioLiveText.SessionCreated;
        await server.WriteServerMessageAsync(sessionCreated.GetMessageJson());
        server.Playlist.Enqueue(_ => Task.CompletedTask); // item.create has no ack
        using var session = new AudioLiveSocketSession(server);
        await session.StartAsync();

        // Act
        await session.CreateItemAsync(new AudioLiveItem
        {
            Type = "message",
            Role = "user",
            Content = new List<AudioLiveItemContent>
            {
                new("input_text", "请用一句话介绍你自己。")
            }
        });

        // Assert
        var sent = Checkers.GetSentMessage(server, 0);
        Assert.Equal("session.item.create", sent["type"]!.GetValue<string>());
        var item = sent["item"]!;
        Assert.Equal("message", item["type"]!.GetValue<string>());
        Assert.Equal("user", item["role"]!.GetValue<string>());
        Assert.Equal(
            "请用一句话介绍你自己。",
            item["content"]![0]!["text"]!.GetValue<string>());
    }

    [Fact]
    public async Task CloseSession_WaitsSessionClosed_SuccessAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        var sessionCreated = Snapshots.AudioLive.SessionCreated;
        var sessionClosed = Snapshots.AudioLive.SessionClosed;
        var sessionClose = Snapshots.AudioLive.SessionClose;
        await server.WriteServerMessageAsync(sessionCreated.GetMessageJson());
        server.Playlist.Enqueue(async s =>
        {
            await s.WriteServerMessageAsync(sessionClosed.GetMessageJson());
        });
        using var session = new AudioLiveSocketSession(server);
        await session.StartAsync();

        // Act
        var closed = await session.CloseAsync();

        // Assert
        Assert.True(Checkers.IsJsonEquivalent(
            Checkers.NormalizeEventId(server, 0, sessionClose.GetMessageJson()),
            sessionClose.GetMessageJson()));
        Assert.Equivalent(sessionClosed.Message, closed);
        Assert.Equal("close_requested", closed.Reason);
        Assert.Equal(16.111, closed.Usage?.Seconds);
    }

    [Fact]
    public async Task FullConversation_StreamsEventsAndAudio_SuccessAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        var sessionCreated = Snapshots.AudioLive.SessionCreated;
        var sessionUpdated = Snapshots.AudioLive.SessionUpdated;
        var inputTranscript = Snapshots.AudioLive.InputTranscriptDelta;
        var outputTranscript = Snapshots.AudioLive.OutputTranscriptDelta;
        var sessionClosed = Snapshots.AudioLive.SessionClosed;
        await server.WriteServerMessageAsync(sessionCreated.GetMessageJson());
        server.Playlist.Enqueue(async s =>
        {
            await s.WriteServerMessageAsync(Snapshots.AudioLive.UsageUpdated.GetMessageJson());
            await s.WriteServerMessageAsync(sessionUpdated.GetMessageJson());
        });
        for (var i = 0; i < 39; i++)
        {
            server.Playlist.Enqueue(_ => Task.CompletedTask); // append has no ack
        }

        server.Playlist.Enqueue(async s =>
        {
            // the reply arrives while the session is already closing
            await s.WriteServerMessageAsync(inputTranscript.GetMessageJson());
            await s.WriteServerMessageAsync(outputTranscript.GetMessageJson());
            await s.WriteServerMessageAsync(
                new SocketMessageSnapshot("qwen-audio-live", "session.output_audio.delta").GetMessageJson());
            await s.WriteServerMessageAsync(
                new SocketMessageSnapshot("qwen-audio-live", "session.output_audio.delta-2").GetMessageJson());
            await s.WriteServerMessageAsync(Snapshots.AudioLive.UsageUpdated.GetMessageJson());
            await s.WriteServerMessageAsync(Snapshots.AudioLive.UsageUpdatedLast.GetMessageJson());
            await s.WriteServerMessageAsync(sessionClosed.GetMessageJson());
        });
        using var session = new AudioLiveSocketSession(server);
        await session.StartAsync();
        await session.UpdateSessionAsync(
            new AudioLiveSession
            {
                Model = "qwen-audio-3.1-realtime-flash",
                Delegation = new AudioLiveDelegation { Type = "client" }
            });

        // Act
        await using var audio = File.OpenRead(Path.Combine("RawHttpData", "socket-qwen-audio-live.input.pcm"));
        await session.AppendAudioAsync(audio);
        var closed = await session.CloseAsync();
        var events = await session.GetEventsAsync().ToListAsync();
        var replyAudio = await session.GetAudioChunksAsync().ToListAsync();

        // Assert
        Assert.Equivalent(sessionClosed.Message, closed);
        // session.created, usage.updated, session.updated, transcripts, audio deltas, usages,
        // session.closed
        Assert.Equal(10, events.Count);
        Assert.Equal("博客园成立于2004年，代码改变世界。", events[3].Delta);
        Assert.Equal("session.input_transcript.delta", events[3].Type);
        Assert.Equal(4980, events[3].StartMs);
        Assert.Equal(3360, events[4].EndMs);
        Assert.Equal("session.output_audio.delta", events[5].Type);
        Assert.Equal(15.0, events[8].Usage?.Seconds);
        // the payloads of the two audio deltas surface on the audio stream
        Assert.Equal(2, replyAudio.Count);
        Assert.Equal(15360, replyAudio.Sum(chunk => chunk.Length));
    }

    [Fact]
    public async Task UpdateSession_ServerRejects_ThrowModelErrorAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        var sessionCreated = Snapshots.AudioLiveError.SessionCreated;
        var error = Snapshots.AudioLiveError.Error;
        var sessionUpdate = Snapshots.AudioLiveError.SessionUpdate;
        await server.WriteServerMessageAsync(sessionCreated.GetMessageJson());
        server.Playlist.Enqueue(async s =>
        {
            await s.WriteServerMessageAsync(Snapshots.AudioLive.UsageUpdated.GetMessageJson());
            await s.WriteServerMessageAsync(error.GetMessageJson());
        });
        using var session = new AudioLiveSocketSession(server);
        await session.StartAsync();

        // Act
        var call = session.UpdateSessionAsync(
            new AudioLiveSession
            {
                Model = "qwen-audio-3.1-realtime-flash",
                TurnDetection = new AudioLiveTurnDetection { Type = "invalid_value" },
                Delegation = new AudioLiveDelegation { Type = "client" }
            });

        // Assert
        var ex = await Assert.ThrowsAsync<DashScopeException>(() => call);
        Assert.Equal("invalid_value", ex.Error?.Code);
        Assert.Equal("The request parameter is invalid, please check the request parameter.", ex.Error?.Message);
        // the sent session.update matches the fixture of the rejected capture
        Assert.True(Checkers.IsJsonEquivalent(
            Checkers.NormalizeEventId(server, 0, sessionUpdate.GetMessageJson()),
            sessionUpdate.GetMessageJson()));
    }

    [Fact]
    public async Task AppendThinking_EchoesClientEventId_SuccessAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        var sessionCreated = Snapshots.AudioLive.SessionCreated;
        await server.WriteServerMessageAsync(sessionCreated.GetMessageJson());
        server.Playlist.Enqueue(async s =>
        {
            // the acknowledgement of the appended progress, matched by the event_id of the
            // request
            var eventId = Checkers.GetSentMessage(server, 0)["event_id"]!.GetValue<string>();
            var acknowledgement = System.Text.Json.JsonSerializer.Serialize(
                new AudioLiveServerEvent(
                    EventId: "event_ack",
                    Type: "session.thinking.appended",
                    StartMs: 2000,
                    EndMs: 2000,
                    ClientEventId: eventId),
                DashScopeDefaults.SerializationOptions);
            await s.WriteServerMessageAsync(acknowledgement);
        });
        using var session = new AudioLiveSocketSession(server);
        await session.StartAsync();

        // Act
        var appended = await session.AppendThinkingAsync("task_stock", "正在查询库存。");

        // Assert
        Assert.Equal("session.thinking.appended", appended.Type);
        var sent = Checkers.GetSentMessage(server, 0);
        Assert.Equal("session.thinking.append", sent["type"]!.GetValue<string>());
        Assert.Equal("task_stock", sent["delegation_id"]!.GetValue<string>());
        Assert.Equal("正在查询库存。", sent["content"]!.GetValue<string>());
        // the optional timestamps stay out when unset
        Assert.False(sent.AsObject().ContainsKey("start_ms"));
        Assert.False(sent.AsObject().ContainsKey("end_ms"));
        // the acknowledgement echoed the generated event_id of the request
        Assert.Equal(
            sent["event_id"]!.GetValue<string>(),
            appended.ClientEventId);
    }
}
