using System.Text.Json.Nodes;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Tests.Shared.Utils;
using Microsoft.Extensions.AI;

// ReSharper disable AccessToDisposedClosure
namespace Cnblogs.DashScope.AI.UnitTests;

/// <summary>
/// The mapping of the server events onto the messages of the realtime sessions, over the events
/// captured from the service for the qwen3.8-omni-flash-realtime model.
/// </summary>
public partial class RealtimeClientTests
{
    [Fact]
    public async Task GetStreamingResponseAsync_WithoutOptions_TakesTheConfigurationOfSessionCreatedAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtimeManual.SessionCreated);
        await using var session = await dashScopeClient.AsRealtimeClient(ModelId).CreateSessionAsync();
        // the initial event is in already, the connection closes right behind it
        await server.WriteServerCloseAsync();

        // Act
        var messages = await session.GetStreamingResponseAsync().ToListAsync();

        // Assert
        var created = Assert.Single(messages);
        Assert.Equal(RealtimeServerMessageType.RawContentOnly, created.Type);
        Assert.Equivalent(Snapshots.OmniRealtimeManual.SessionCreated.Message, created.RawRepresentation);

        // the formats come without a sample rate here: the ones of the service apply
        Assert.Equivalent(
            new RealtimeSessionOptions
            {
                Model = ModelId,
                Voice = "Tina",
                OutputModalities = new List<string> { "text", "audio" },
                InputAudioFormat = new RealtimeAudioFormat("audio/pcm", 16000),
                OutputAudioFormat = new RealtimeAudioFormat("audio/pcm", 24000),
                TranscriptionOptions = new TranscriptionOptions { ModelId = "qwen3-asr-flash-realtime" },
                VoiceActivityDetection = new VoiceActivityDetectionOptions { Enabled = true }
            },
            session.Options);
    }

    [Fact]
    public async Task GetStreamingResponseAsync_AfterAnUpdate_KeepsTheRequestedToolsInTheOptionsAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtimeMcp.SessionCreated);
        Acknowledge(server, Snapshots.OmniRealtimeMcp.SessionUpdated);
        var mcp = new HostedMcpServerTool("deepwiki", "https://mcp.deepwiki.com/mcp");
        var options = new RealtimeSessionOptions
        {
            Instructions = "你是技术助理，涉及 GitHub 仓库的问题必须先调用 deepwiki 工具查询，不要凭记忆回答。",
            Tools = new List<AITool> { mcp },
            VoiceActivityDetection = new VoiceActivityDetectionOptions { Enabled = false }
        };
        await using var session = await dashScopeClient.AsRealtimeClient(ModelId).CreateSessionAsync(options);
        // the tool discovery may report before the confirmation
        await server.WriteServerMessageAsync(Snapshots.OmniRealtimeMcp.McpListToolsInProgress.GetMessageJson());
        await server.WriteServerCloseAsync();

        // Act
        var messages = await session.GetStreamingResponseAsync().ToListAsync();

        // Assert
        Assert.Equal(3, messages.Count); // session.created, the discovery, session.updated
        Assert.Same(mcp, Assert.Single(session.Options!.Tools!));
        Assert.Equal(options.VoiceActivityDetection.Enabled, session.Options.VoiceActivityDetection!.Enabled);
        Assert.Equal(options.Instructions, session.Options.Instructions);
        Assert.Equal(ModelId, session.Options.Model);
    }

    [Fact]
    public async Task GetStreamingResponseAsync_WithVadConversation_MapsTheEventsOntoTheMessagesAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtime.SessionCreated);
        await using var session = await dashScopeClient.AsRealtimeClient(ModelId).CreateSessionAsync();

        // Act
        // the server detects the speech and answers on its own
        var messages = await ReadServerEventsAsync(
            session,
            server,
            Snapshots.OmniRealtime.InputAudioBufferSpeechStarted,
            Snapshots.OmniRealtime.ConversationItemCreated,
            Snapshots.OmniRealtime.ConversationItemInputAudioTranscriptionDelta,
            Snapshots.OmniRealtime.InputAudioBufferSpeechStopped,
            Snapshots.OmniRealtime.InputAudioBufferCommitted,
            Snapshots.OmniRealtime.ConversationItemInputAudioTranscriptionDelta2,
            Snapshots.OmniRealtime.ConversationItemInputAudioTranscriptionCompleted,
            Snapshots.OmniRealtime.ResponseCreated,
            Snapshots.OmniRealtime.ResponseOutputItemAdded,
            Snapshots.OmniRealtime.ConversationItemCreated2,
            Snapshots.OmniRealtime.ResponseContentPartAdded,
            Snapshots.OmniRealtime.ResponseAudioTranscriptDelta,
            Snapshots.OmniRealtime.ResponseAudioDelta,
            Snapshots.OmniRealtime.ResponseAudioDelta2,
            Snapshots.OmniRealtime.ResponseAudioTranscriptDelta2,
            Snapshots.OmniRealtime.ResponseAudioTranscriptDone,
            Snapshots.OmniRealtime.ResponseAudioDone,
            Snapshots.OmniRealtime.ResponseContentPartDone,
            Snapshots.OmniRealtime.ResponseOutputItemDone,
            Snapshots.OmniRealtime.ResponseDone);

        // Assert
        Assert.Equal(
            new[]
            {
                RealtimeServerMessageType.RawContentOnly, // session.created
                RealtimeServerMessageType.RawContentOnly, // input_audio_buffer.speech_started
                RealtimeServerMessageType.ConversationItemAdded,
                RealtimeServerMessageType.InputAudioTranscriptionDelta,
                RealtimeServerMessageType.RawContentOnly, // input_audio_buffer.speech_stopped
                RealtimeServerMessageType.RawContentOnly, // input_audio_buffer.committed
                RealtimeServerMessageType.InputAudioTranscriptionDelta,
                RealtimeServerMessageType.InputAudioTranscriptionCompleted,
                RealtimeServerMessageType.ResponseCreated,
                RealtimeServerMessageType.ResponseOutputItemAdded,
                RealtimeServerMessageType.ConversationItemAdded,
                RealtimeServerMessageType.RawContentOnly, // response.content_part.added
                RealtimeServerMessageType.OutputAudioTranscriptionDelta,
                RealtimeServerMessageType.OutputAudioDelta,
                RealtimeServerMessageType.OutputAudioDelta,
                RealtimeServerMessageType.OutputAudioTranscriptionDelta,
                RealtimeServerMessageType.OutputAudioTranscriptionDone,
                RealtimeServerMessageType.OutputAudioDone,
                RealtimeServerMessageType.RawContentOnly, // response.content_part.done
                RealtimeServerMessageType.ResponseOutputItemDone,
                RealtimeServerMessageType.ResponseDone
            },
            messages.Select(m => m.Type));
        Assert.Equal("博客", ((OutputTextAudioRealtimeServerMessage)messages[12]).Text);
        Assert.Equal("代码改变世界", ((OutputTextAudioRealtimeServerMessage)messages[15]).Text);
        Assert.Null(((OutputTextAudioRealtimeServerMessage)messages[17]).Audio);

        // the user item is announced with the type of its audio part only
        Assert.Equivalent(
            new ResponseOutputItemRealtimeServerMessage(RealtimeServerMessageType.ConversationItemAdded)
            {
                MessageId = Snapshots.OmniRealtime.ConversationItemCreated.Message.EventId,
                Item = new RealtimeConversationItem([], "item_P5UBjFSatjYjp2QfJoULj", ChatRole.User)
                {
                    RawRepresentation = Snapshots.OmniRealtime.ConversationItemCreated.Message.Item
                },
                RawRepresentation = Snapshots.OmniRealtime.ConversationItemCreated.Message
            },
            messages[2]);

        // the preview of the speech so far is the confirmed text followed by the tentative one
        Assert.Equivalent(
            new InputAudioTranscriptionRealtimeServerMessage(RealtimeServerMessageType.InputAudioTranscriptionDelta)
            {
                MessageId = Snapshots.OmniRealtime.ConversationItemInputAudioTranscriptionDelta2.Message.EventId,
                ItemId = "item_P5UBjFSatjYjp2QfJoULj",
                ContentIndex = 0,
                Transcription = "博客园成立于二零零四年，代码改变世界。",
                RawRepresentation = Snapshots.OmniRealtime.ConversationItemInputAudioTranscriptionDelta2.Message
            },
            messages[6]);
        Assert.Equal(
            Snapshots.OmniRealtime.ConversationItemInputAudioTranscriptionCompleted.Message.Transcript,
            ((InputAudioTranscriptionRealtimeServerMessage)messages[7]).Transcription);

        Assert.Equivalent(
            new ResponseCreatedRealtimeServerMessage(RealtimeServerMessageType.ResponseCreated)
            {
                MessageId = Snapshots.OmniRealtime.ResponseCreated.Message.EventId,
                ResponseId = "resp_Cji2pDtIdPEtHWCNdT7eH",
                Status = "in_progress",
                OutputAudioOptions = new RealtimeAudioFormat("audio/pcm", 24000),
                OutputVoice = "Tina",
                OutputModalities = new List<string> { "text", "audio" },
                RawRepresentation = Snapshots.OmniRealtime.ResponseCreated.Message
            },
            messages[8]);

        Assert.Equivalent(
            new ResponseOutputItemRealtimeServerMessage(RealtimeServerMessageType.ResponseOutputItemAdded)
            {
                MessageId = Snapshots.OmniRealtime.ResponseOutputItemAdded.Message.EventId,
                ResponseId = "resp_Cji2pDtIdPEtHWCNdT7eH",
                OutputIndex = 0,
                Item = new RealtimeConversationItem([], "item_IGKcsW8RQfcQcTAzct5ou", ChatRole.Assistant)
                {
                    RawRepresentation = Snapshots.OmniRealtime.ResponseOutputItemAdded.Message.Item
                },
                RawRepresentation = Snapshots.OmniRealtime.ResponseOutputItemAdded.Message
            },
            messages[9]);

        var audioDelta = Assert.IsType<OutputTextAudioRealtimeServerMessage>(messages[13]);
        Assert.Equal(Snapshots.OmniRealtime.ResponseAudioDelta.Message.EventId, audioDelta.MessageId);
        Assert.Equal("resp_Cji2pDtIdPEtHWCNdT7eH", audioDelta.ResponseId);
        Assert.Equal("item_IGKcsW8RQfcQcTAzct5ou", audioDelta.ItemId);
        Assert.Equal(0, audioDelta.OutputIndex);
        Assert.Equal(0, audioDelta.ContentIndex);
        Assert.Null(audioDelta.Text);

        // the audio stays base64, the way it arrived (the typed snapshot carries a placeholder, the payload is in the fixture)
        Assert.Equal(
            JsonNode.Parse(Snapshots.OmniRealtime.ResponseAudioDelta.GetMessageJson())!["delta"]!.GetValue<string>(),
            audioDelta.Audio);
        Assert.Equal(
            Snapshots.OmniRealtime.ResponseAudioTranscriptDone.Message.Transcript,
            ((OutputTextAudioRealtimeServerMessage)messages[16]).Text);

        // the output item is done without its content, the text came with the deltas
        Assert.Equivalent(
            new ResponseOutputItemRealtimeServerMessage(RealtimeServerMessageType.ResponseOutputItemDone)
            {
                MessageId = Snapshots.OmniRealtime.ResponseOutputItemDone.Message.EventId,
                ResponseId = "resp_Cji2pDtIdPEtHWCNdT7eH",
                OutputIndex = 0,
                Item = new RealtimeConversationItem([], "item_IGKcsW8RQfcQcTAzct5ou", ChatRole.Assistant)
                {
                    RawRepresentation = Snapshots.OmniRealtime.ResponseOutputItemDone.Message.Item
                },
                RawRepresentation = Snapshots.OmniRealtime.ResponseOutputItemDone.Message
            },
            messages[19]);

        Assert.Equivalent(
            new ResponseCreatedRealtimeServerMessage(RealtimeServerMessageType.ResponseDone)
            {
                MessageId = Snapshots.OmniRealtime.ResponseDone.Message.EventId,
                ResponseId = "resp_Cji2pDtIdPEtHWCNdT7eH",
                Status = RealtimeResponseStatus.Completed,
                OutputAudioOptions = new RealtimeAudioFormat("audio/pcm", 24000),
                OutputVoice = "Tina",
                OutputModalities = new List<string> { "text", "audio" },
                Items = new List<RealtimeConversationItem>
                {
                    new(
                        [new TextContent("博客园成立于2004年，代码改变世界")],
                        "item_IGKcsW8RQfcQcTAzct5ou",
                        ChatRole.Assistant)
                    {
                        RawRepresentation = Snapshots.OmniRealtime.ResponseDone.Message.Response!.Output![0]
                    }
                },
                Usage = new UsageDetails
                {
                    InputTokenCount = 742,
                    OutputTokenCount = 67,
                    TotalTokenCount = 809,
                    InputTextTokenCount = 714,
                    InputAudioTokenCount = 28,
                    OutputTextTokenCount = 13,
                    OutputAudioTokenCount = 54,
                    AdditionalCounts = []
                },
                RawRepresentation = Snapshots.OmniRealtime.ResponseDone.Message
            },
            messages[20]);

        // the VAD stays on: the turn detection of the session is the one of the service
        Assert.True(session.Options!.VoiceActivityDetection!.Enabled);
    }

    [Fact]
    public async Task GetStreamingResponseAsync_WithErrorEvent_MapsTheErrorAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtimeInvalidModalities.SessionCreated);
        await using var session = await dashScopeClient.AsRealtimeClient(ModelId).CreateSessionAsync();

        // Act
        var messages = await ReadServerEventsAsync(session, server, Snapshots.OmniRealtimeInvalidModalities.ServerError);

        // Assert
        var error = Assert.IsType<ErrorRealtimeServerMessage>(messages[1]);
        Assert.Equivalent(
            new ErrorRealtimeServerMessage
            {
                MessageId = Snapshots.OmniRealtimeInvalidModalities.ServerError.Message.EventId,
                Error = new ErrorContent(Snapshots.OmniRealtimeInvalidModalities.ServerError.Message.Error!.Message) { ErrorCode = "invalid_value" },
                RawRepresentation = Snapshots.OmniRealtimeInvalidModalities.ServerError.Message
            },
            error);

        // the error of the service names no client event
        Assert.Null(error.OriginatingMessageId);
    }

    [Fact]
    public async Task GetStreamingResponseAsync_WithGatewayError_MapsTheErrorAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtimeRetiredModel.SessionCreated);
        await using var session = await dashScopeClient.AsRealtimeClient(ModelId).CreateSessionAsync();
        var gatewayError = Snapshots.OmniRealtimeRetiredModel.GatewayError.Message;

        // Act
        // the answer of the gateway to the event of a retired model carries no event type
        var messages = await ReadServerEventsAsync(session, server, Snapshots.OmniRealtimeRetiredModel.GatewayError);

        // Assert
        // it reaches the stream as an error event, like a rejection of the protocol
        var error = Assert.IsType<ErrorRealtimeServerMessage>(messages[1]);
        Assert.Equivalent(
            new ErrorRealtimeServerMessage
            {
                Error = new ErrorContent("Model not exist.") { ErrorCode = "InvalidParameter" },
                RawRepresentation = gatewayError with
                {
                    Type = "error",
                    Error = new OmniRealtimeError { Code = gatewayError.Code, Message = gatewayError.Message }
                }
            },
            error);
        Assert.Null(error.OriginatingMessageId);
    }

    [Fact]
    public async Task GetStreamingResponseAsync_WithCancelledResponse_MapsTheStatusAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtimeCancel.SessionCreated);
        await using var session = await dashScopeClient.AsRealtimeClient(ModelId).CreateSessionAsync();

        // Act
        var messages = await ReadServerEventsAsync(session, server, Snapshots.OmniRealtimeCancel.ResponseCreated, Snapshots.OmniRealtimeCancel.ResponseDone);

        // Assert
        var done = Assert.IsType<ResponseCreatedRealtimeServerMessage>(messages[2]);
        Assert.Equal(RealtimeServerMessageType.ResponseDone, done.Type);
        Assert.Equal(Snapshots.OmniRealtimeCancel.ResponseDone.Message.EventId, done.MessageId);
        Assert.Equal(Snapshots.OmniRealtimeCancel.ResponseDone.Message.Response!.Id, done.ResponseId);
        Assert.Equal(RealtimeResponseStatus.Cancelled, done.Status);

        // a cancelled response reports no usage and is no error
        Assert.Null(done.Usage);
        Assert.Null(done.Error);

        // the text generated so far is kept
        var item = Assert.Single(done.Items!);
        Assert.Equal(Snapshots.OmniRealtimeCancel.ResponseDone.Message.Response.Output![0].Id, item.Id);
        Assert.Equivalent(Snapshots.OmniRealtimeCancel.ResponseDone.Message.Response.Output[0], item.RawRepresentation);
    }

    [Fact]
    public async Task GetStreamingResponseAsync_WithImageTokens_ReportsThemInTheAdditionalCountsAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtimeImage.SessionCreated);
        await using var session = await dashScopeClient.AsRealtimeClient(ModelId).CreateSessionAsync();

        // Act
        var messages = await ReadServerEventsAsync(session, server, Snapshots.OmniRealtimeImage.ResponseCreated, Snapshots.OmniRealtimeImage.ResponseDone);

        // Assert
        var usage = Assert.IsType<ResponseCreatedRealtimeServerMessage>(messages[2]).Usage;
        Assert.Equivalent(
            new UsageDetails
            {
                InputTokenCount = 865,
                OutputTokenCount = 202,
                TotalTokenCount = 1067,
                InputTextTokenCount = 716,
                InputAudioTokenCount = 21,
                OutputTextTokenCount = 36,
                OutputAudioTokenCount = 166,
                AdditionalCounts = new AdditionalPropertiesDictionary<long> { [nameof(OmniRealtimeTokenDetails.VideoTokens)] = 128 }
            },
            usage);
    }
}
