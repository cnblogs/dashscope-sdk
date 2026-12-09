using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Tests.Shared.Utils;

namespace Cnblogs.DashScope.Sdk.UnitTests;

[Collection(nameof(SocketTestsCollection))]
public class AudioChatSocketSessionTests
{
    [Fact]
    public async Task Start_GatewayRejectsModel_ThrowModelErrorAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        var gatewayError = Snapshots.AudioChat.GatewayError;
        // a model the gateway does not serve: its answer comes instead of session.created,
        // the connection closes right behind it
        await server.WriteServerMessageAsync(gatewayError.GetMessageJson());
        server.Playlist.Enqueue(async s => await s.WriteServerCloseAsync());
        using var session = new AudioChatSocketSession(server);

        // Act
        var call = session.StartAsync();

        // Assert
        // the wait gives up instead of staying pending forever, with the detail of the gateway
        Assert.Same(call, await Task.WhenAny(call, Task.Delay(5000)));
        var ex = await Assert.ThrowsAsync<DashScopeException>(() => call);
        Assert.Equal("InvalidParameter", ex.Error?.Code);
        Assert.Equal("Model not exist.", ex.Error?.Message);
        Assert.Equal(gatewayError.Message.RequestId, ex.Error?.RequestId);
    }

    [Fact]
    public async Task Connect_WaitSessionCreated_SuccessAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        var sessionCreated = Snapshots.AudioChat.SessionCreated;
        await server.WriteServerMessageAsync(sessionCreated.GetMessageJson());
        using var session = new AudioChatSocketSession(server);

        // Act
        var sessionConfig = await session.StartAsync();

        // Assert
        Assert.Equivalent(sessionCreated.Message.Session, sessionConfig);
    }

    [Fact]
    public async Task UpdateSession_ApplyVoiceAndServerVad_SuccessAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        var sessionCreated = Snapshots.AudioChat.SessionCreated;
        var sessionUpdated = Snapshots.AudioChat.SessionUpdated;
        var sessionUpdate = Snapshots.AudioChat.SessionUpdate;
        await server.WriteServerMessageAsync(sessionCreated.GetMessageJson());
        server.Playlist.Enqueue(async s => await s.WriteServerMessageAsync(sessionUpdated.GetMessageJson()));
        using var session = new AudioChatSocketSession(server);
        await session.StartAsync();

        // Act
        var updated = await session.UpdateSessionAsync(
            new AudioChatSession
            {
                Modalities = new List<string> { "text", "audio" },
                Voice = "longanqian",
                TurnDetection = new AudioChatTurnDetection
                {
                    Type = "server_vad",
                    Threshold = 0.5f,
                    SilenceDurationMs = 500
                }
            });

        // Assert
        Assert.True(
            Checkers.IsJsonEquivalent(
                Checkers.NormalizeEventId(server, 0, sessionUpdate.GetMessageJson()),
                sessionUpdate.GetMessageJson()));
        Assert.Equivalent(sessionUpdated.Message.Session, updated);
    }

    [Fact]
    public async Task UpdateSession_ApplySpeechRateAndHotwords_SuccessAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        var sessionCreated = Snapshots.AudioChatParams.SessionCreated;
        var sessionUpdated = Snapshots.AudioChatParams.SessionUpdated;
        var sessionUpdate = Snapshots.AudioChatParams.SessionUpdate;
        await server.WriteServerMessageAsync(sessionCreated.GetMessageJson());
        server.Playlist.Enqueue(async s => await s.WriteServerMessageAsync(sessionUpdated.GetMessageJson()));
        using var session = new AudioChatSocketSession(server);
        await session.StartAsync();

        // Act
        var updated = await session.UpdateSessionAsync(
            new AudioChatSession
            {
                Modalities = new List<string> { "text", "audio" },
                Voice = "longanqian",
                SpeechRate = 1.2f,
                InputAudioTranscription = new AudioChatTranscription
                {
                    Corpus = new AudioChatTranscriptionCorpus
                    {
                        Vocabulary = new Dictionary<string, int>
                        {
                            ["博客园"] = 5,
                            ["代码改变世界"] = 50
                        }
                    }
                },
                TurnDetection = new AudioChatTurnDetection
                {
                    Type = "server_vad",
                    Threshold = 0.5f,
                    SilenceDurationMs = 500
                }
            });

        // Assert
        Assert.True(
            Checkers.IsJsonEquivalent(
                Checkers.NormalizeEventId(server, 0, sessionUpdate.GetMessageJson()),
                sessionUpdate.GetMessageJson()));
        Assert.Equivalent(sessionUpdated.Message.Session, updated);
        Assert.Equal(1.2f, updated.SpeechRate);
        Assert.Equal(
            new Dictionary<string, int> { ["博客园"] = 5, ["代码改变世界"] = 50 },
            updated.InputAudioTranscription!.Corpus!.Vocabulary);
    }

    [Fact]
    public async Task UpdateSession_SmartTurnV2WithVoiceprint_WaitsForSessionUpdatedAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        var sessionCreated = Snapshots.AudioChatSmartTurnV2.SessionCreated;
        var voiceprintStarted = Snapshots.AudioChatSmartTurnV2.VoiceprintAudioListInProgress;
        var sessionUpdated = Snapshots.AudioChatSmartTurnV2.SessionUpdated;
        var sessionUpdate = Snapshots.AudioChatSmartTurnV2.SessionUpdate;
        await server.WriteServerMessageAsync(sessionCreated.GetMessageJson());
        // the registration of the voiceprint starts before the update is acknowledged
        server.Playlist.Enqueue(async s => await s.WriteServerMessageAsync(voiceprintStarted.GetMessageJson()));
        using var session = new AudioChatSocketSession(server);
        await session.StartAsync();

        // Act
        var update = session.UpdateSessionAsync(
            new AudioChatSession
            {
                Modalities = new List<string> { "text", "audio" },
                Voice = "longanqian_v3.1",
                TurnDetection = new AudioChatTurnDetection
                {
                    Type = "smart_turn_v2",
                    Threshold = 0.5f,
                    VoiceprintAudioUrls =
                        new List<string> { Snapshots.AudioChatSmartTurnV2.VoiceprintAudioUrl }
                }
            });

        // Assert
        Assert.True(
            Checkers.IsJsonEquivalent(
                Checkers.NormalizeEventId(server, 0, sessionUpdate.GetMessageJson()),
                sessionUpdate.GetMessageJson()));
        // the registration events belong to the event stream, the update still waits for its ack
        var events = session.GetEventsAsync().GetAsyncEnumerator();
        Assert.True(await events.MoveNextAsync()); // session.created
        Assert.True(await events.MoveNextAsync());
        Assert.Equal("voiceprint_audio_list.in_progress", events.Current.Type);
        Assert.Equal(voiceprintStarted.Message.ItemId, events.Current.ItemId);
        Assert.False(update.IsCompleted);

        await server.WriteServerMessageAsync(sessionUpdated.GetMessageJson());
        var updated = await update;
        Assert.Equivalent(sessionUpdated.Message.Session, updated);
        // the server echoes the type as sent, with the silence duration of its own
        Assert.Equal("smart_turn_v2", updated.TurnDetection!.Type);
        Assert.Equal(3000, updated.TurnDetection.SilenceDurationMs);
        Assert.Equal(
            new List<string> { Snapshots.AudioChatSmartTurnV2.VoiceprintAudioUrl },
            updated.TurnDetection.VoiceprintAudioUrls);
    }

    [Fact]
    public async Task UpdateSession_SpeechRateOutOfRange_ThrowsAndKeepsSessionAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        var sessionCreated = Snapshots.AudioChatInvalidSpeechRate.SessionCreated;
        var error = Snapshots.AudioChatInvalidSpeechRate.ServerError;
        await server.WriteServerMessageAsync(sessionCreated.GetMessageJson());
        // a rejected session.update is a client error: unlike the omni session, the audio chat
        // session stays open after it
        server.Playlist.Enqueue(async s => await s.WriteServerMessageAsync(error.GetMessageJson()));
        using var session = new AudioChatSocketSession(server);
        await session.StartAsync();

        // Act
        var ex = await Assert.ThrowsAsync<DashScopeException>(
            () => session.UpdateSessionAsync(new AudioChatSession { SpeechRate = 2.5f }));

        // Assert
        Assert.Equal(400, ex.Status);
        Assert.Equal("invalid_value", ex.Error!.Code);
        Assert.Equal(error.Message.Error!.Message, ex.Error.Message);
        // the rejection reaches the event stream as well
        var events = session.GetEventsAsync().GetAsyncEnumerator();
        Assert.True(await events.MoveNextAsync()); // session.created
        Assert.True(await events.MoveNextAsync());
        Assert.Equal(error.Message.EventId, events.Current.EventId);
        Assert.Equal("error", events.Current.Type);
        Assert.Equal("invalid_request_error", events.Current.Error!.Type);
        Assert.Equal("session.update", events.Current.Error.Param);
        // the session is not over: the next update goes out and waits for its acknowledgement...
        var retry = session.UpdateSessionAsync(new AudioChatSession { SpeechRate = 1.2f });
        Assert.Equal(2, server.ServerReceivedMessages.Count);
        Assert.False(retry.IsCompleted);
        // ...until the connection ends
        await server.WriteServerCloseAsync();
        var ended = await Assert.ThrowsAsync<DashScopeException>(() => retry);
        Assert.Equal(0, ended.Status);
        Assert.Contains("session.updated", ended.Message);
    }

    [Fact]
    public async Task UpdateSession_NullTurnDetection_SendsExplicitNullAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        var sessionCreated = Snapshots.AudioChatManual.SessionCreated;
        var sessionUpdated = Snapshots.AudioChatManual.SessionUpdated;
        var sessionUpdate = Snapshots.AudioChatManual.SessionUpdate;
        await server.WriteServerMessageAsync(sessionCreated.GetMessageJson());
        server.Playlist.Enqueue(async s => await s.WriteServerMessageAsync(sessionUpdated.GetMessageJson()));
        using var session = new AudioChatSocketSession(server);
        await session.StartAsync();

        // Act
        var updated = await session.UpdateSessionAsync(
            new AudioChatSession
            {
                Modalities = new List<string> { "text", "audio" },
                Voice = "longanqian",
                TurnDetection = null // the push-to-talk mode, which the server acknowledges without turn_detection
            });

        // Assert
        // the fixture carries an explicit "turn_detection": null
        Assert.True(
            Checkers.IsJsonEquivalent(
                Checkers.NormalizeEventId(server, 0, sessionUpdate.GetMessageJson()),
                sessionUpdate.GetMessageJson()));
        Assert.Equivalent(sessionUpdated.Message.Session, updated);
        Assert.Null(updated.TurnDetection);
    }

    [Fact]
    public async Task UpdateSession_DefaultTurnDetection_OmitsMemberAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        var sessionCreated = Snapshots.AudioChat.SessionCreated;
        var sessionUpdated = Snapshots.AudioChat.SessionUpdated;
        await server.WriteServerMessageAsync(sessionCreated.GetMessageJson());
        // the ack only completes the handshake here
        server.Playlist.Enqueue(async s => await s.WriteServerMessageAsync(sessionUpdated.GetMessageJson()));
        using var session = new AudioChatSocketSession(server);
        await session.StartAsync();

        // Act
        // TurnDetection keeps its default, which leaves the member out
        await session.UpdateSessionAsync(
            new AudioChatSession { Voice = "longanqian" });
        // Assert
        // so the server keeps the default turn detection of session.created
        var sent = Checkers.GetSentMessage(server, 0)["session"]!.AsObject();
        Assert.False(sent.ContainsKey("turn_detection"));
        Assert.Equal("longanqian", (string?)sent["voice"]);
    }

    [Fact]
    public async Task AppendCommitCreateResponse_PushToTalk_SuccessAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        var sessionCreated = Snapshots.AudioChatManual.SessionCreated;
        var commitAudio = Snapshots.AudioChatManual.CommitAudio;
        var responseCreate = Snapshots.AudioChatManual.ResponseCreate;
        var committed = Snapshots.AudioChatManual.InputAudioBufferCommitted;
        var transcriptionCompleted = Snapshots.AudioChatManual.ConversationItemInputAudioTranscriptionCompleted;
        var responseDone = Snapshots.AudioChatManual.ResponseDone;
        await server.WriteServerMessageAsync(sessionCreated.GetMessageJson());
        server.Playlist.Enqueue(async s =>
            await s.WriteServerMessageAsync(Snapshots.AudioChatManual.SessionUpdated.GetMessageJson()));
        for (var i = 0; i < 39; i++)
        {
            server.Playlist.Enqueue(_ => Task.CompletedTask); // appends have no ack, 123554 bytes / 3200
        }

        server.Playlist.Enqueue(async s =>
        {
            await s.WriteServerMessageAsync(committed.GetMessageJson());
            await s.WriteServerMessageAsync(transcriptionCompleted.GetMessageJson());
        });
        server.Playlist.Enqueue(async s => await s.WriteServerMessageAsync(responseDone.GetMessageJson()));
        using var session = new AudioChatSocketSession(server);
        await session.StartAsync();
        await session.UpdateSessionAsync(new AudioChatSession()); // push-to-talk: turn_detection null

        // Act
        await using var audio =
            File.OpenRead(Path.Combine("RawHttpData", "socket-qwen-audio-realtime-manual.input.pcm"));
        await session.AppendAudioAsync(audio);
        var itemId = await session.CommitAudioAsync();
        var response = await session.CreateResponseAsync(new List<string> { "text", "audio" });

        // Assert
        // 39 audio appends, the commit and the response.create
        Assert.Equal(42, server.ServerReceivedMessages.Count);
        Assert.True(
            Checkers.IsJsonEquivalent(
                Checkers.NormalizeEventId(server, 40, commitAudio.GetMessageJson()),
                commitAudio.GetMessageJson()));
        Assert.True(
            Checkers.IsJsonEquivalent(
                Checkers.NormalizeEventId(server, 41, responseCreate.GetMessageJson()),
                responseCreate.GetMessageJson()));
        Assert.Equal(committed.Message.ItemId, itemId);
        Assert.Equal("completed", response.Status);
        Assert.Equal("item_BTciU9CfDIRXyf6BjSZOJ", response.Output![0].Id);
        Assert.Equal("audio", response.Output[0].Content![0].Type);
        Assert.Equal(526, response.Usage!.TotalTokens);
        Assert.Equal(178, response.Usage.OutputTokensDetails!.AudioTokens);
    }

    [Fact]
    public async Task FullFlow_VadMode_StreamsTextAndAudio_SuccessAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        var sessionCreated = Snapshots.AudioChat.SessionCreated;
        var sessionUpdated = Snapshots.AudioChat.SessionUpdated;
        var speechStarted = Snapshots.AudioChat.InputAudioBufferSpeechStarted;
        var itemCreated = Snapshots.AudioChat.ConversationItemCreated;
        var responseDone = Snapshots.AudioChat.ResponseDone;
        await server.WriteServerMessageAsync(sessionCreated.GetMessageJson());
        server.Playlist.Enqueue(async s => await s.WriteServerMessageAsync(sessionUpdated.GetMessageJson()));
        for (var i = 0; i < 38; i++)
        {
            server.Playlist.Enqueue(_ => Task.CompletedTask); // appends have no ack
        }

        // the server fires the whole vad + response flow while the last audio chunk arrives
        server.Playlist.Enqueue(async s =>
        {
            await s.WriteServerMessageAsync(speechStarted.GetMessageJson());
            await s.WriteServerMessageAsync(
                Snapshots.AudioChat.ConversationItemInputAudioTranscriptionDelta.GetMessageJson());
            await s.WriteServerMessageAsync(Snapshots.AudioChat.InputAudioBufferSpeechStopped.GetMessageJson());
            await s.WriteServerMessageAsync(Snapshots.AudioChat.InputAudioBufferCommitted.GetMessageJson());
            await s.WriteServerMessageAsync(itemCreated.GetMessageJson());
            await s.WriteServerMessageAsync(Snapshots.AudioChat.ResponseCreated.GetMessageJson());
            await s.WriteServerMessageAsync(Snapshots.AudioChat.ResponseAudioTranscriptDelta.GetMessageJson());
            await s.WriteServerMessageAsync(Snapshots.AudioChat.ResponseAudioDelta.GetMessageJson());
            await s.WriteServerMessageAsync(Snapshots.AudioChat.ResponseAudioTranscriptDone.GetMessageJson());
            await s.WriteServerMessageAsync(Snapshots.AudioChat.ResponseAudioDone.GetMessageJson());
            await s.WriteServerMessageAsync(responseDone.GetMessageJson());
            await s.WriteServerCloseAsync();
        });
        using var session = new AudioChatSocketSession(server);
        await session.StartAsync();
        await session.UpdateSessionAsync(
            new AudioChatSession
            {
                Voice = "longanqian",
                TurnDetection = new AudioChatTurnDetection
                {
                    Type = "server_vad",
                    Threshold = 0.5f,
                    SilenceDurationMs = 500
                }
            });

        // Act
        await using var audio = File.OpenRead(Path.Combine("RawHttpData", "socket-qwen-audio-realtime.input.pcm"));
        await session.AppendAudioAsync(audio);
        var events = await session.GetEventsAsync().ToListAsync();
        var audioBytes = await session.GetAudioAsync().ToListAsync();

        // Assert
        // session.created, session.updated, vad + committed events, response events and the trimmed deltas
        Assert.Equal(13, events.Count);
        Assert.Equal(
            Snapshots.AudioChat.ResponseAudioTranscriptDone.Message.Transcript,
            events.First(e => e.Type == "response.audio_transcript.done").Transcript);
        Assert.Equal(
            responseDone.Message.Response!.Output![0].Content![0].Transcript,
            events[12].Response!.Output![0].Content![0].Transcript);
        Assert.Equal("驳", events.First(e => e.Type == "conversation.item.input_audio_transcription.delta").Stash);
        Assert.NotEmpty(audioBytes); // the base64 deltas are decoded into the audio stream
    }

    [Fact]
    public async Task FullFlow_SmartTurnV2WithVoiceprint_StreamsTextAndAudioAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        var sessionCreated = Snapshots.AudioChatSmartTurnV2.SessionCreated;
        var voiceprintStarted = Snapshots.AudioChatSmartTurnV2.VoiceprintAudioListInProgress;
        var sessionUpdated = Snapshots.AudioChatSmartTurnV2.SessionUpdated;
        var voiceprintCompleted = Snapshots.AudioChatSmartTurnV2.VoiceprintAudioListCompleted;
        var speechStarted = Snapshots.AudioChatSmartTurnV2.InputAudioBufferSpeechStarted;
        var heard = Snapshots.AudioChatSmartTurnV2.ConversationItemInputAudioTranscriptionDelta;
        var heard2 = Snapshots.AudioChatSmartTurnV2.ConversationItemInputAudioTranscriptionDelta2;
        var speechStopped = Snapshots.AudioChatSmartTurnV2.InputAudioBufferSpeechStopped;
        var committed = Snapshots.AudioChatSmartTurnV2.InputAudioBufferCommitted;
        var itemCreated = Snapshots.AudioChatSmartTurnV2.ConversationItemCreated;
        var responseDone = Snapshots.AudioChatSmartTurnV2.ResponseDone;
        await server.WriteServerMessageAsync(sessionCreated.GetMessageJson());
        // the registration starts before the update is acknowledged
        server.Playlist.Enqueue(async s =>
        {
            await s.WriteServerMessageAsync(voiceprintStarted.GetMessageJson());
            await s.WriteServerMessageAsync(sessionUpdated.GetMessageJson());
        });
        for (var i = 0; i < 102; i++)
        {
            server.Playlist.Enqueue(_ => Task.CompletedTask); // appends have no ack, 327300 bytes / 3200
        }

        // the registration completes and the server fires the whole flow while the last audio chunk arrives
        server.Playlist.Enqueue(async s =>
        {
            await s.WriteServerMessageAsync(voiceprintCompleted.GetMessageJson());
            await s.WriteServerMessageAsync(speechStarted.GetMessageJson());
            await s.WriteServerMessageAsync(heard.GetMessageJson());
            await s.WriteServerMessageAsync(heard2.GetMessageJson());
            await s.WriteServerMessageAsync(speechStopped.GetMessageJson());
            await s.WriteServerMessageAsync(committed.GetMessageJson());
            await s.WriteServerMessageAsync(itemCreated.GetMessageJson());
            await s.WriteServerMessageAsync(Snapshots.AudioChatSmartTurnV2.ResponseCreated.GetMessageJson());
            await s.WriteServerMessageAsync(Snapshots.AudioChatSmartTurnV2.ResponseOutputItemAdded.GetMessageJson());
            await s.WriteServerMessageAsync(Snapshots.AudioChatSmartTurnV2.ConversationItemCreated2.GetMessageJson());
            await s.WriteServerMessageAsync(Snapshots.AudioChatSmartTurnV2.ResponseContentPartAdded.GetMessageJson());
            await s.WriteServerMessageAsync(Snapshots.AudioChatSmartTurnV2.ResponseAudioTranscriptDelta.GetMessageJson());
            await s.WriteServerMessageAsync(Snapshots.AudioChatSmartTurnV2.ResponseAudioTranscriptDelta2.GetMessageJson());
            await s.WriteServerMessageAsync(
                Snapshots.AudioChatSmartTurnV2.ConversationItemInputAudioTranscriptionCompleted.GetMessageJson());
            await s.WriteServerMessageAsync(Snapshots.AudioChatSmartTurnV2.ResponseAudioDelta.GetMessageJson());
            await s.WriteServerMessageAsync(Snapshots.AudioChatSmartTurnV2.ResponseAudioDelta2.GetMessageJson());
            await s.WriteServerMessageAsync(Snapshots.AudioChatSmartTurnV2.ResponseAudioTranscriptDone.GetMessageJson());
            await s.WriteServerMessageAsync(Snapshots.AudioChatSmartTurnV2.ResponseAudioDone.GetMessageJson());
            await s.WriteServerMessageAsync(Snapshots.AudioChatSmartTurnV2.ResponseContentPartDone.GetMessageJson());
            await s.WriteServerMessageAsync(Snapshots.AudioChatSmartTurnV2.ResponseOutputItemDone.GetMessageJson());
            await s.WriteServerMessageAsync(responseDone.GetMessageJson());
            await s.WriteServerCloseAsync();
        });
        using var session = new AudioChatSocketSession(server);
        await session.StartAsync();
        await session.UpdateSessionAsync(
            new AudioChatSession
            {
                Modalities = new List<string> { "text", "audio" },
                Voice = "longanqian_v3.1",
                TurnDetection = new AudioChatTurnDetection
                {
                    Type = "smart_turn_v2",
                    Threshold = 0.5f,
                    VoiceprintAudioUrls =
                        new List<string> { Snapshots.AudioChatSmartTurnV2.VoiceprintAudioUrl }
                }
            });

        // Act
        // the fixture audio is the registered voiceprint recording followed by silence: the
        // smart turn detection ends the turn only when audio keeps arriving after the speech
        await using var audio =
            File.OpenRead(Path.Combine("RawHttpData", "socket-qwen-audio-realtime-smart-turn-v2.input.pcm"));
        await session.AppendAudioAsync(audio);
        var events = await session.GetEventsAsync().ToListAsync();
        var audioBytes = await session.GetAudioAsync().ToListAsync();

        // Assert
        // 103 audio appends after the session.update
        Assert.Equal(104, server.ServerReceivedMessages.Count);
        Assert.Equal(
            new[]
            {
                "session.created",
                "voiceprint_audio_list.in_progress",
                "session.updated",
                "voiceprint_audio_list.completed",
                "input_audio_buffer.speech_started",
                "conversation.item.input_audio_transcription.delta",
                "conversation.item.input_audio_transcription.delta",
                "input_audio_buffer.speech_stopped",
                "input_audio_buffer.committed",
                "conversation.item.created",
                "response.created",
                "response.output_item.added",
                "conversation.item.created",
                "response.content_part.added",
                "response.audio_transcript.delta",
                "response.audio_transcript.delta",
                "conversation.item.input_audio_transcription.completed",
                "response.audio.delta",
                "response.audio.delta",
                "response.audio_transcript.done",
                "response.audio.done",
                "response.content_part.done",
                "response.output_item.done",
                "response.done"
            },
            events.Select(e => e.Type).ToArray());
        // the registration events reach the stream with the id of their task
        Assert.Equal(voiceprintCompleted.Message.ItemId, events[3].ItemId);
        Assert.Equal(
            Snapshots.AudioChatSmartTurnV2.ConversationItemInputAudioTranscriptionCompleted.Message.Transcript,
            events.First(e => e.Type == "conversation.item.input_audio_transcription.completed").Transcript);
        Assert.Equal(
            Snapshots.AudioChatSmartTurnV2.ResponseAudioTranscriptDone.Message.Transcript,
            events.First(e => e.Type == "response.audio_transcript.done").Transcript);
        var response = events[^1].Response!;
        Assert.Equal("completed", response.Status);
        Assert.Equal(responseDone.Message.Response!.Usage!.TotalTokens, response.Usage!.TotalTokens);
        // the base64 deltas are decoded into the audio stream, in arrival order
        var expectedAudio = ReadDelta(Snapshots.AudioChatSmartTurnV2.ResponseAudioDelta)
            .Concat(ReadDelta(Snapshots.AudioChatSmartTurnV2.ResponseAudioDelta2)).ToArray();
        Assert.Equal(expectedAudio, audioBytes);
    }

    [Fact]
    public async Task GetAudioChunks_TwoAudioDeltas_OneChunkPerDeltaAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        var first = Snapshots.AudioChat.ResponseAudioDelta;
        var second = Snapshots.AudioChat.ResponseAudioDelta2;
        await server.WriteServerMessageAsync(Snapshots.AudioChat.SessionCreated.GetMessageJson());
        using var session = new AudioChatSocketSession(server);
        await session.StartAsync();

        // Act
        await server.WriteServerMessageAsync(first.GetMessageJson());
        await server.WriteServerMessageAsync(second.GetMessageJson());
        await server.WriteServerCloseAsync();
        var chunks = await session.GetAudioChunksAsync().ToListAsync();

        // Assert
        Assert.Equal(2, chunks.Count);
        Assert.Equal(ReadDelta(first), chunks[0].ToArray());
        Assert.Equal(ReadDelta(second), chunks[1].ToArray());
    }

    [Fact]
    public async Task Start_ServerClosesBeforeSessionCreated_ThrowsAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        // the server closes the connection instead of sending session.created
        await server.WriteServerCloseAsync();
        using var session = new AudioChatSocketSession(server);

        // Act
        var call = session.StartAsync();

        // Assert
        // the wait gives up instead of staying pending forever
        Assert.Same(call, await Task.WhenAny(call, Task.Delay(5000)));
        var exception = await Assert.ThrowsAsync<DashScopeException>(() => call);
        Assert.Equal(0, exception.Status);
        Assert.Contains("session.created", exception.Message);
    }

    [Fact]
    public async Task UpdateSession_ServerEndsSession_ThrowsAsync()
    {
        // Arrange
        var server = new FakeClientWebSocket();
        await server.WriteServerMessageAsync(Snapshots.AudioChat.SessionCreated.GetMessageJson());
        // the server closes the connection instead of answering the session.update
        server.Playlist.Enqueue(async s => await s.WriteServerCloseAsync());
        using var session = new AudioChatSocketSession(server);
        await session.StartAsync();

        // Act
        var call = session.UpdateSessionAsync(new AudioChatSession { Voice = "longanqian" });

        // Assert
        // the wait gives up instead of staying pending forever
        Assert.Same(call, await Task.WhenAny(call, Task.Delay(5000)));
        var exception = await Assert.ThrowsAsync<DashScopeException>(() => call);
        Assert.Equal(0, exception.Status);
        Assert.Contains("session.updated", exception.Message);
    }

    private static byte[] ReadDelta(SocketMessageSnapshot snapshot)
        => Convert.FromBase64String(
            System.Text.Json.JsonDocument.Parse(snapshot.GetMessageJson()).RootElement.GetProperty("delta").GetString()!);
}
