using System.Reflection;
using System.Text.Json;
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
        AssertJsonEquivalent(sessionCreated.Message.Session!, sessionConfig);
        Assert.Equal("duplex", sessionConfig.TurnDetection?.Type);
        Assert.Equal("pcm16", sessionConfig.InputAudioFormat);
    }

    [Fact]
    public async Task Connect_DuplexModel_DuplexTurnDetectionAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        await server.WriteServerMessageAsync(Snapshots.AudioLiveDuplex.SessionCreated.GetMessageJson());
        using var session = new AudioLiveSocketSession(server);

        // Act
        var sessionConfig = await session.StartAsync();

        // Assert
        // the default turn detection of the entry point, the capture of the duplex model
        Assert.Equal("qwen-audio-3.1-live", sessionConfig.Model);
        Assert.Equal("duplex", sessionConfig.TurnDetection?.Type);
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
        AssertJsonEquivalent(sessionUpdated.Message.Session!, updated);
        // the applied session answers without a turn_detection, the duplex of the entry point
        // is gone
        Assert.Null(updated.TurnDetection);
        // the undocumented members of the echo are read as well
        Assert.NotNull(updated.Tts);
        Assert.Equal(1, updated.Revision);
    }

    [Fact]
    public async Task UpdateSession_ReceivedFromServer_LeavesOutTheServerSideMembersAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        await server.WriteServerMessageAsync(Snapshots.AudioLiveText.SessionCreated.GetMessageJson());
        var applied = JsonSerializer.Deserialize<AudioLiveServerEvent>(
            Snapshots.AudioLiveText.SessionUpdated.GetMessageJson(),
            DashScopeDefaults.SerializationOptions)!;
        // a session of a server event handed back with a change: the server rejects its own
        // members (the id, the object, ...) in a session.update
        applied.Session!.Instructions = "Be brief.";
        server.Playlist.Enqueue(async s => await s.WriteServerMessageAsync(Snapshots.AudioLiveText.SessionUpdated.GetMessageJson()));
        using var session = new AudioLiveSocketSession(server);
        await session.StartAsync();

        // Act
        await session.UpdateSessionAsync(applied.Session);

        // Assert
        var sent = Checkers.GetSentMessage(server, 0)["session"]!.AsObject();
        Assert.Equal("Be brief.", sent["instructions"]!.GetValue<string>());
        Assert.Equal("qwen-audio-3.1-realtime-flash", sent["model"]!.GetValue<string>());
        Assert.Equal("client", sent["delegation"]!["type"]!.GetValue<string>());
        foreach (var member in new[] { "id", "object", "status", "tts", "revision", "debug_stats", "audio_processing" })
        {
            Assert.False(sent.ContainsKey(member));
        }
    }

    [Fact]
    public async Task UpdateSession_ServerRejects_ThrowAndKeepTheSessionUsableAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        var sessionCreated = Snapshots.AudioLiveInvalidTurnDetection.SessionCreated;
        var error = Snapshots.AudioLiveInvalidTurnDetection.Error;
        var sessionUpdate = Snapshots.AudioLiveInvalidTurnDetection.SessionUpdate;
        await server.WriteServerMessageAsync(sessionCreated.GetMessageJson());
        server.Playlist.Enqueue(async s =>
        {
            await s.WriteServerMessageAsync(Snapshots.AudioLiveInvalidTurnDetection.UsageUpdated.GetMessageJson());
            // the error names the event_id of the rejected session.update
            await s.WriteServerMessageAsync(EchoSentEventId(server, "evt_live_error_update", error));
        });
        server.Playlist.Enqueue(
            async s => await s.WriteServerMessageAsync(EchoSentEventId(server, "evt_live_mute", Snapshots.AudioLiveMute.Muted)));
        using var session = new AudioLiveSocketSession(server);
        await session.StartAsync();

        // Act
        var ex = await Assert.ThrowsAsync<DashScopeException>(
            () => session.UpdateSessionAsync(
                new AudioLiveSession
                {
                    Model = "qwen-audio-3.1-realtime-flash",
                    TurnDetection = new AudioLiveTurnDetection { Type = "invalid_value" },
                    Delegation = new AudioLiveDelegation { Type = "client" }
                }));

        // Assert
        Assert.Equal("invalid_value", ex.Error?.Code);
        Assert.Equal(error.Message.Error?.Message, ex.Error?.Message);
        // the sent session.update matches the fixture of the rejected capture
        Assert.True(Checkers.IsJsonEquivalent(
            Checkers.NormalizeEventId(server, 0, sessionUpdate.GetMessageJson()),
            sessionUpdate.GetMessageJson()));
        // the connection stays up, the error does not fail the next wait
        var muted = await session.MuteInputAudioAsync();
        Assert.Equal("session.input_audio.muted", muted.Type);
    }

    [Fact]
    public async Task ErrorForAnEventNobodyWaitsFor_DoesNotFailTheNextWaitAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        var error = Snapshots.AudioLiveInvalidTurnDetection.Error;
        await server.WriteServerMessageAsync(Snapshots.AudioLive.SessionCreated.GetMessageJson());
        // the item.create is rejected: its error names the event_id of the item, nobody waits
        // for the item
        server.Playlist.Enqueue(
            async s => await s.WriteServerMessageAsync(EchoSentEventId(server, "evt_live_error_update", error)));
        // the close behind it is acknowledged properly
        server.Playlist.Enqueue(async s => await s.WriteServerMessageAsync(Snapshots.AudioLive.SessionClosed.GetMessageJson()));
        using var session = new AudioLiveSocketSession(server);
        await session.StartAsync();
        await session.CreateItemAsync(
            new AudioLiveItem { Type = "function_call_output", CallId = "no-such-call", Output = "{}" });

        // Act
        var closed = await session.CloseAsync();

        // Assert
        Assert.Equal("close_requested", closed.Reason);
        // the error reached the event stream, like every event
        var delivered = await session.GetEventsAsync().FirstAsync(e => e.Type == "error");
        Assert.Equal("invalid_value", delivered.Error?.Code);
    }

    [Fact]
    public async Task ErrorForAnotherEvent_DoesNotFailTheWaitInFlightAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        var error = Snapshots.AudioLiveInvalidTurnDetection.Error;
        await server.WriteServerMessageAsync(Snapshots.AudioLive.SessionCreated.GetMessageJson());
        server.Playlist.Enqueue(async s =>
        {
            // an error that answers another client event arrives while the mute waits
            await s.WriteServerMessageAsync(error.GetMessageJson().Replace("evt_live_error_update", "evt_of_the_item"));
            await s.WriteServerMessageAsync(EchoSentEventId(server, "evt_live_mute", Snapshots.AudioLiveMute.Muted));
        });
        using var session = new AudioLiveSocketSession(server);
        await session.StartAsync();

        // Act
        var muted = await session.MuteInputAudioAsync();

        // Assert
        Assert.Equal("session.input_audio.muted", muted.Type);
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
        server.Playlist.Enqueue(async s => await s.WriteServerMessageAsync(EchoSentEventId(server, "evt_live_mute", muted)));
        server.Playlist.Enqueue(async s => await s.WriteServerMessageAsync(EchoSentEventId(server, "evt_live_unmute", unmuted)));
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
        AssertJsonEquivalent(muted.Message with { ClientEventId = mutedEvent.ClientEventId }, mutedEvent);
        AssertJsonEquivalent(unmuted.Message with { ClientEventId = unmutedEvent.ClientEventId }, unmutedEvent);
        // each acknowledgement is matched by the event_id of its own request
        Assert.Equal(
            Checkers.GetSentMessage(server, 1)["event_id"]!.GetValue<string>(),
            mutedEvent.ClientEventId);
        Assert.Equal(
            Checkers.GetSentMessage(server, 2)["event_id"]!.GetValue<string>(),
            unmutedEvent.ClientEventId);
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
    public async Task CreateItem_FunctionCallResult_UsesTheCallIdOfTheSessionEventAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        // the frontend model announces its call twice, with the same call_id
        await server.WriteServerMessageAsync(Snapshots.AudioLiveFunctionCall.SessionCreated.GetMessageJson());
        await server.WriteServerMessageAsync(Snapshots.AudioLiveFunctionCall.SessionEvent.GetMessageJson());
        await server.WriteServerMessageAsync(Snapshots.AudioLiveFunctionCall.SessionEvent2.GetMessageJson());
        server.Playlist.Enqueue(_ => Task.CompletedTask); // item.create has no ack
        using var session = new AudioLiveSocketSession(server);
        await session.StartAsync();
        var executed = new List<string>();

        // Act
        await foreach (var e in session.GetEventsAsync())
        {
            var call = e.Type == "session.event" ? e.Event?.Item : null;
            if (call?.CallId is { Length: > 0 } callId && executed.Contains(callId) == false)
            {
                executed.Add(callId);
                await session.CreateItemAsync(new AudioLiveItem
                {
                    Type = "function_call_output",
                    CallId = callId,
                    Output = "{\"stock\":7}"
                });
            }
        }

        // Assert
        Assert.Equal(new[] { "f0:call_1" }, executed);
        Assert.True(Checkers.IsJsonEquivalent(
            Checkers.NormalizeEventId(server, 0, Snapshots.AudioLiveFunctionCall.ItemCreate.GetMessageJson()),
            Snapshots.AudioLiveFunctionCall.ItemCreate.GetMessageJson()));
    }

    [Fact]
    public async Task GetEvents_FunctionCallOfTheFlashModel_ArgumentsStreamAfterTheAddedEventAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        await server.WriteServerMessageAsync(Snapshots.AudioLiveFunctionCallFlash.SessionCreated.GetMessageJson());
        await server.WriteServerMessageAsync(Snapshots.AudioLiveFunctionCallFlash.SessionUpdated.GetMessageJson());
        await server.WriteServerMessageAsync(Snapshots.AudioLiveFunctionCallFlash.InputTranscriptDelta.GetMessageJson());
        var announced = new[]
        {
            Snapshots.AudioLiveFunctionCallFlash.SessionEvent, Snapshots.AudioLiveFunctionCallFlash.SessionEvent2, Snapshots.AudioLiveFunctionCallFlash.SessionEvent3, Snapshots.AudioLiveFunctionCallFlash.SessionEvent4,
            Snapshots.AudioLiveFunctionCallFlash.SessionEvent5, Snapshots.AudioLiveFunctionCallFlash.SessionEvent6, Snapshots.AudioLiveFunctionCallFlash.SessionEvent7, Snapshots.AudioLiveFunctionCallFlash.SessionEvent8,
            Snapshots.AudioLiveFunctionCallFlash.SessionEvent9, Snapshots.AudioLiveFunctionCallFlash.SessionEvent10
        };
        foreach (var snapshot in announced)
        {
            await server.WriteServerMessageAsync(snapshot.GetMessageJson());
        }

        server.Playlist.Enqueue(_ => Task.CompletedTask); // item.create has no ack
        using var session = new AudioLiveSocketSession(server);
        await session.StartAsync();
        var innerEvents = new List<AudioLiveEventPayload>();
        var argumentDeltas = new List<string>();
        var writtenBack = new List<string>();

        // Act
        // an app runs the call once its arguments are complete, which is not the added event with this model
        await foreach (var e in session.GetEventsAsync())
        {
            if (e.Type != "session.event" || e.Event is not { } inner)
            {
                continue;
            }

            innerEvents.Add(inner);
            switch (inner.Type)
            {
                case "response.function_call_arguments.delta":
                    argumentDeltas.Add(inner.Delta ?? string.Empty);
                    break;
                case "response.output_item.done" when inner.Item is { CallId: { } callId, Arguments.Length: > 0 } item:
                    writtenBack.Add(item.CallId!);
                    await session.CreateItemAsync(new AudioLiveItem
                    {
                        Type = "function_call_output",
                        CallId = callId,
                        Output = "{\"stock\":7}"
                    });
                    break;
            }
        }

        // Assert
        var arguments = string.Concat(argumentDeltas);
        Assert.Equal("{\"item\": \"黑色折叠伞\"}", arguments);
        // the added event announces the call without its arguments, the deltas complete them
        Assert.Equal(10, innerEvents.Count);
        Assert.Equal("response.output_item.added", innerEvents[0].Type);
        Assert.Equal("f0:call_e91311c522dd4c40b0144b2b", innerEvents[0].Item?.CallId);
        Assert.Equal(string.Empty, innerEvents[0].Item?.Arguments);
        Assert.Equal("in_progress", innerEvents[0].Item?.Status);
        Assert.All(innerEvents.Skip(1).Take(7), delta => Assert.Equal("response.function_call_arguments.delta", delta.Type));
        Assert.Equal("response.function_call_arguments.done", innerEvents[8].Type);
        Assert.Equal(arguments, innerEvents[8].Arguments);
        Assert.Equal("lookup_stock", innerEvents[8].Name);
        Assert.Equal("response.output_item.done", innerEvents[9].Type);
        Assert.Equal("completed", innerEvents[9].Item?.Status);
        Assert.Equal(arguments, innerEvents[9].Item?.Arguments);
        // the result goes back at the done event only
        Assert.Equal(new[] { "f0:call_e91311c522dd4c40b0144b2b" }, writtenBack);
        Assert.True(Checkers.IsJsonEquivalent(
            Checkers.NormalizeEventId(server, 0, Snapshots.AudioLiveFunctionCallFlash.ItemCreate.GetMessageJson()),
            Snapshots.AudioLiveFunctionCallFlash.ItemCreate.GetMessageJson()));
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
        AssertJsonEquivalent(sessionClosed.Message, closed);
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
        AssertJsonEquivalent(sessionClosed.Message, closed);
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
            var acknowledgement = JsonSerializer.Serialize(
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

    [Fact]
    public async Task AppendThinking_InstructionCommentary_MatchTheirAcksByTheEventIdAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        await server.WriteServerMessageAsync(Snapshots.AudioLiveClientDelegation.SessionCreated.GetMessageJson());
        // the acknowledgements of the capture, each one echoing the event_id of its request
        server.Playlist.Enqueue(
            async s => await s.WriteServerMessageAsync(
                EchoSentEventId(server, "evt_live_thinking", Snapshots.AudioLiveClientDelegation.ThinkingAppended)));
        server.Playlist.Enqueue(
            async s => await s.WriteServerMessageAsync(
                EchoSentEventId(server, "evt_live_instruction", Snapshots.AudioLiveClientDelegation.InstructionsAppended)));
        server.Playlist.Enqueue(
            async s => await s.WriteServerMessageAsync(
                EchoSentEventId(server, "evt_live_commentary", Snapshots.AudioLiveClientDelegation.CommentaryAppended)));
        using var session = new AudioLiveSocketSession(server);
        await session.StartAsync();
        var delegationId = Snapshots.AudioLiveClientDelegation.DelegationCreated.Message.DelegationId!;

        // Act
        var thinking = await session.AppendThinkingAsync(delegationId, "正在查询该门店的库存。");
        var instruction = await session.AppendInstructionAsync(delegationId, "请告知用户查询大约需要多长时间。");
        var commentary = await session.AppendCommentaryAsync(delegationId, "黑色折叠伞还有七把。");

        // Assert
        AssertJsonEquivalent(Snapshots.AudioLiveClientDelegation.ThinkingAppended.Message with { ClientEventId = thinking.ClientEventId }, thinking);
        AssertJsonEquivalent(Snapshots.AudioLiveClientDelegation.InstructionsAppended.Message with { ClientEventId = instruction.ClientEventId }, instruction);
        AssertJsonEquivalent(Snapshots.AudioLiveClientDelegation.CommentaryAppended.Message with { ClientEventId = commentary.ClientEventId }, commentary);
        // the sent events match the fixtures of the capture
        var fixtures = new[]
        {
            Snapshots.AudioLiveClientDelegation.ThinkingAppend,
            Snapshots.AudioLiveClientDelegation.InstructionAppend,
            Snapshots.AudioLiveClientDelegation.CommentaryAppend
        };
        for (var i = 0; i < fixtures.Length; i++)
        {
            Assert.True(Checkers.IsJsonEquivalent(
                Checkers.NormalizeEventId(server, i, fixtures[i].GetMessageJson()),
                fixtures[i].GetMessageJson()));
        }
    }

    [Fact]
    public async Task AppendInstruction_OptionalMembers_SentWhenSetAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        await server.WriteServerMessageAsync(Snapshots.AudioLive.SessionCreated.GetMessageJson());
        // the acknowledgement without the echoed event_id: the wait of that acknowledgement
        // type answers
        server.Playlist.Enqueue(
            async s => await s.WriteServerMessageAsync(
                "{\"type\":\"session.instructions.appended\",\"event_id\":\"event_ack\",\"start_ms\":1000.5,\"end_ms\":2500}"));
        using var session = new AudioLiveSocketSession(server);
        await session.StartAsync();

        // Act
        var appended = await session.AppendInstructionAsync(
            "task_stock",
            "请问要查哪种商品的库存？",
            1000.5,
            2500,
            "task_1");

        // Assert
        Assert.Equal("session.instructions.appended", appended.Type);
        var sent = Checkers.GetSentMessage(server, 0);
        Assert.Equal("task_stock", sent["delegation_id"]!.GetValue<string>());
        Assert.Equal("task_1", sent["task_id"]!.GetValue<string>());
        Assert.Equal(1000.5, sent["start_ms"]!.GetValue<double>());
        Assert.Equal(2500, sent["end_ms"]!.GetValue<double>());
    }

    [Fact]
    public async Task AppendCommentary_UserTextAndFailedTask_SendTheOptionalMembersAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        await server.WriteServerMessageAsync(Snapshots.AudioLiveClientDelegation.SessionCreated.GetMessageJson());
        server.Playlist.Enqueue(
            async s => await s.WriteServerMessageAsync(
                EchoSentEventId(server, "evt_live_commentary", Snapshots.AudioLiveClientDelegation.CommentaryAppended)));
        server.Playlist.Enqueue(
            async s => await s.WriteServerMessageAsync(
                EchoSentEventId(server, "evt_live_commentary", Snapshots.AudioLiveClientDelegation.CommentaryAppended)));
        using var session = new AudioLiveSocketSession(server);
        await session.StartAsync();

        // Act
        var userText = await session.AppendCommentaryAsync(content: "请查询雨伞库存。");
        var failed = await session.AppendCommentaryAsync(
            "task_stock",
            "查询库存失败。",
            error: JsonNode.Parse("{\"code\":\"timeout\"}"));

        // Assert
        Assert.Equal("session.commentary.appended", userText.Type);
        Assert.Equal("session.commentary.appended", failed.Type);
        // a user text carries no delegation_id
        var text = Checkers.GetSentMessage(server, 0).AsObject();
        Assert.Equal("请查询雨伞库存。", text["content"]!.GetValue<string>());
        Assert.False(text.ContainsKey("delegation_id"));
        Assert.False(text.ContainsKey("start_ms"));
        Assert.False(text.ContainsKey("error"));
        // the error of a failed task goes out as it is
        var failure = Checkers.GetSentMessage(server, 1);
        Assert.Equal("task_stock", failure["delegation_id"]!.GetValue<string>());
        Assert.Equal("timeout", failure["error"]!["code"]!.GetValue<string>());
    }

    [Fact]
    public async Task CreateResponseItem_SendsTheBackendInputAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        await server.WriteServerMessageAsync(Snapshots.AudioLiveResponses.SessionCreated.GetMessageJson());
        server.Playlist.Enqueue(_ => Task.CompletedTask); // response.item.create has no ack
        using var session = new AudioLiveSocketSession(server);
        await session.StartAsync();

        // Act
        await session.CreateResponseItemAsync(new AudioLiveItem
        {
            Type = "message",
            Role = "user",
            Content = new List<AudioLiveItemContent>
            {
                new("input_text", "单价 327 元，数量 13，计算总价。")
            }
        });

        // Assert
        Assert.True(Checkers.IsJsonEquivalent(
            Checkers.NormalizeEventId(server, 0, Snapshots.AudioLiveResponses.ResponseItemCreate.GetMessageJson()),
            Snapshots.AudioLiveResponses.ResponseItemCreate.GetMessageJson()));
    }

    [Fact]
    public async Task CreateResponse_DelegatedCompletionDoesNotEndTheWaitAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        await server.WriteServerMessageAsync(Snapshots.AudioLiveResponses.SessionCreated.GetMessageJson());
        server.Playlist.Enqueue(async s =>
        {
            // the backend generation of a task the frontend model delegated by itself ends
            // first: it carries a delegation_id and no client_event_id
            await s.WriteServerMessageAsync(Snapshots.AudioLiveResponsesAuto.ResponseEvent17.GetMessageJson());
            // then the generation the app started: its events echo the event_id of the request
            await s.WriteServerMessageAsync(
                EchoSentEventId(server, "evt_live_responses_create", Snapshots.AudioLiveResponses.ResponseEvent2));
            await s.WriteServerMessageAsync(
                EchoSentEventId(server, "evt_live_responses_create", Snapshots.AudioLiveResponses.ResponseEvent13));
            await s.WriteServerMessageAsync(
                EchoSentEventId(server, "evt_live_responses_create", Snapshots.AudioLiveResponses.ResponseEvent18));
            await s.WriteServerMessageAsync(
                EchoSentEventId(server, "evt_live_responses_create", Snapshots.AudioLiveResponses.ResponseEvent20));
        });
        using var session = new AudioLiveSocketSession(server);
        await session.StartAsync();

        // Act
        var completed = await session.CreateResponseAsync(JsonNode.Parse("{\"temperature\":0.7}"));
        // the stream ends by itself once the fake socket runs dry
        var events = await session.GetEventsAsync().ToListAsync();

        // Assert
        // the response.completed of the app's own generation, not the delegated one
        Assert.Equal("response.completed", completed.Event?.Type);
        Assert.Equal(Checkers.GetSentMessage(server, 0)["event_id"]!.GetValue<string>(), completed.ClientEventId);
        Assert.True(
            JsonNode.DeepEquals(Snapshots.AudioLiveResponses.ResponseEvent18.Message.Event!.Response, completed.Event!.Response));
        Assert.NotEqual(Snapshots.AudioLiveResponsesAuto.ResponseEvent17.Message.DelegationId, completed.DelegationId);
        // every inner event reached the stream, the delegated completion included
        var innerTypes = events.Where(e => e.Type == "response.event").Select(e => e.Event?.Type).ToList();
        Assert.Equal(5, innerTypes.Count);
        Assert.Equal(
            new[] { "response.completed", "response.created", "response.output_text.delta", "response.completed" },
            innerTypes.Take(4));
        // the configuration of the generation travels in the response member
        Assert.Equal("{\"temperature\":0.7}", Checkers.GetSentMessage(server, 0)["response"]!.ToJsonString());
    }

    [Fact]
    public async Task ReceiveMessages_UnreadableEvent_KeepsTheSessionUpAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        await server.WriteServerMessageAsync(Snapshots.AudioLive.SessionCreated.GetMessageJson());
        // a member the model does not read any more: its type changed
        server.Playlist.Enqueue(async s =>
        {
            await s.WriteServerMessageAsync(
                "{\"type\":\"session.delegation.created\",\"event_id\":\"event_unreadable\",\"start_ms\":\"soon\",\"delta\":42}");
            await s.WriteServerMessageAsync(EchoSentEventId(server, "evt_live_mute", Snapshots.AudioLiveMute.Muted));
        });
        using var session = new AudioLiveSocketSession(server);
        await session.StartAsync();

        // Act
        var muted = await session.MuteInputAudioAsync();
        // the stream ends by itself once the fake socket runs dry
        var events = await session.GetEventsAsync().ToListAsync();

        // Assert
        // the session stayed up, and the event reached the stream with its type and the raw json
        Assert.Equal("session.input_audio.muted", muted.Type);
        var unreadable = Assert.Single(events, e => e.Raw is not null);
        Assert.Equal("session.delegation.created", unreadable.Type);
        Assert.Null(unreadable.EventId);
        Assert.Null(unreadable.StartMs);
        Assert.Equal("soon", unreadable.Raw?["start_ms"]?.GetValue<string>());
    }

    [Fact]
    public async Task Start_GatewayRejectsModel_ThrowModelErrorAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        var gatewayError = Snapshots.AudioLiveUnknownModel.GatewayError;
        // a model the gateway does not know: its answer comes instead of session.created
        await server.WriteServerMessageAsync(gatewayError.GetMessageJson());
        using var session = new AudioLiveSocketSession(server);

        // Act
        var ex = await Assert.ThrowsAsync<DashScopeException>(() => session.StartAsync());

        // Assert
        Assert.Equal("Model not exist.", ex.Message);
        Assert.Equal("InvalidParameter", ex.Error?.Code);
        Assert.Equal(gatewayError.Message.RequestId, ex.Error?.RequestId);
    }

    [Fact]
    public async Task CreateAudioLiveSocketSession_ConnectsWithTheLivePath_AwaitSessionCreatedAsync()
    {
        // Arrange
        var fakeSocket = new FakeClientWebSocket();
        await fakeSocket.WriteServerMessageAsync(Snapshots.AudioLive.SessionCreated.GetMessageJson());
        var pool = new DashScopeClientWebSocketPool(
            new DashScopeOptions { WorkspaceId = "llm-test" },
            null,
            (_, _, _) => fakeSocket);
        var client = new DashScopeClientCore(new HttpClient(), pool, new HttpClient());

        // Act
        using var session = await client.CreateAudioLiveSocketSessionAsync("qwen-audio-3.1-live");

        // Assert
        Assert.Equal(
            new Uri("wss://llm-test.cn-beijing.maas.aliyuncs.com/api-ws/v1/live?model=qwen-audio-3.1-live"),
            fakeSocket.ConnectedUri);
        var first = await session.GetEventsAsync().FirstAsync();
        AssertJsonEquivalent(Snapshots.AudioLive.SessionCreated.Message, first);
    }

    [Fact]
    public async Task CreateAudioLiveSocketSession_GatewayRejectsModel_ThrowAndDisposeConnectionAsync()
    {
        // Arrange
        var fakeSocket = new FakeClientWebSocket();
        // a model the gateway does not know: its answer comes instead of session.created
        await fakeSocket.WriteServerMessageAsync(Snapshots.AudioLiveUnknownModel.GatewayError.GetMessageJson());
        var pool = new DashScopeClientWebSocketPool(new DashScopeOptions(), null, (_, _, _) => fakeSocket);
        var client = new DashScopeClientCore(new HttpClient(), pool, new HttpClient());

        // Act
        var ex = await Assert.ThrowsAsync<DashScopeException>(
            () => client.CreateAudioLiveSocketSessionAsync("no-such-model"));

        // Assert
        Assert.Equal("Model not exist.", ex.Message);
        // the caller never gets the session, its connection must not stay behind
        Assert.True(fakeSocket.DisposeCalled);
    }

    public static TheoryData<SocketMessageSnapshot<AudioLiveServerEvent>> ServerEvents => CreateServerEventData();

    [Theory]
    [MemberData(nameof(ServerEvents))]
    public async Task ServerEvents_CapturedEvents_DeserializeIntoSnapshotsAsync(
        SocketMessageSnapshot<AudioLiveServerEvent> snapshot)
    {
        // Arrange
        var json = snapshot.GetMessageJson();

        // Act
        var actual = JsonSerializer.Deserialize<AudioLiveServerEvent>(json, DashScopeDefaults.SerializationOptions)!;

        // Assert
        // every captured event of every group reads into the typed model, member by member
        Assert.Equal(snapshot.Message.Type, actual.Type);
        if (snapshot.Message.Delta == "<base64>")
        {
            // the fixtures keep the real audio payload, the snapshots the placeholder
            actual = actual with { Delta = "<base64>" };
        }

        AssertJsonEquivalent(snapshot.Message, actual);
    }

    // The fixture of an answer to a client event with the event_id of the event just sent in
    // the place of the captured one: the server echoes it in the client_event_id.
    private static string EchoSentEventId(FakeClientWebSocket server, string capturedEventId, SocketMessageSnapshot snapshot)
        => snapshot.GetMessageJson().Replace(
            capturedEventId,
            Checkers.GetSentMessage(server, server.ServerReceivedMessages.Count - 1)["event_id"]!.GetValue<string>());

    private static void AssertJsonEquivalent<T>(T expected, T actual)
    {
        // both go through the same serializer, so the comparison is about the members and their values
        var expectedJson = JsonSerializer.Serialize(expected, DashScopeDefaults.SerializationOptions);
        var actualJson = JsonSerializer.Serialize(actual, DashScopeDefaults.SerializationOptions);
        Assert.True(
            JsonNode.DeepEquals(JsonNode.Parse(expectedJson), JsonNode.Parse(actualJson)),
            $"Expected:{Environment.NewLine}{expectedJson}{Environment.NewLine}Actual:{Environment.NewLine}{actualJson}");
    }

    private static TheoryData<SocketMessageSnapshot<AudioLiveServerEvent>> CreateServerEventData()
    {
        var data = new TheoryData<SocketMessageSnapshot<AudioLiveServerEvent>>();
        var groups = typeof(Snapshots).GetNestedTypes(BindingFlags.Public)
            .Where(t => t.Name.StartsWith("AudioLive", StringComparison.Ordinal));
        foreach (var field in groups.SelectMany(g => g.GetFields(BindingFlags.Public | BindingFlags.Static)))
        {
            if (field.FieldType == typeof(SocketMessageSnapshot<AudioLiveServerEvent>))
            {
                data.Add((SocketMessageSnapshot<AudioLiveServerEvent>)field.GetValue(null)!);
            }
        }

        return data;
    }
}
