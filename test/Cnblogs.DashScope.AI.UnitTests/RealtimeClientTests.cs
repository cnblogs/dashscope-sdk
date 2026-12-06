using System.ComponentModel;
using System.Text.Json;
using System.Text.Json.Nodes;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Tests.Shared.Utils;
using Microsoft.Extensions.AI;
using NSubstitute;

// ReSharper disable AccessToDisposedClosure
namespace Cnblogs.DashScope.AI.UnitTests;

/// <summary>
/// The client of the realtime sessions and the mapping of the messages it sends.
/// </summary>
[Collection(nameof(RealtimeClientCollection))]
public partial class RealtimeClientTests
{
    /// <summary>
    /// The name of the activity source the telemetry tests listen to. Each test class uses its own,
    /// so the classes running in parallel do not see each other's activities.
    /// </summary>
    private const string TelemetrySourceName = "Cnblogs.DashScope.AI.UnitTests.RealtimeClientTests";

    private const string ModelId = "qwen3.8-omni-flash-realtime";

    private const string Instructions = "你是个人助理小云，请你准确且友好地解答用户的问题，始终以乐于助人的态度回应。";

    [Fact]
    public void DashScopeRealtimeClient_NullArguments_ThrowArgumentNullException()
    {
        // Arrange
        var dashScopeClient = Substitute.For<IDashScopeClient>();

        // Act
        var noClient = () => new DashScopeRealtimeClient(null!, ModelId);
        var noModel = () => new DashScopeRealtimeClient(dashScopeClient, null!);

        // Assert
        Assert.Throws<ArgumentNullException>(noClient);
        Assert.Throws<ArgumentNullException>(noModel);
    }

    [Fact]
    public async Task CreateSessionAsync_WithoutOptions_OpensTheSessionWithoutAnUpdateAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtime.SessionCreated);
        var client = dashScopeClient.AsRealtimeClient(ModelId);

        // Act
        var session = await client.CreateSessionAsync();

        // Assert
        _ = dashScopeClient.Received(1).CreateOmniRealtimeSocketSessionAsync(ModelId, null, Arg.Any<CancellationToken>());
        Assert.Empty(server.ServerReceivedMessages);
        Assert.Null(session.Options); // nothing was requested, and nothing was read yet

        // the session ends with the dispose
        await session.DisposeAsync();
        Assert.True(server.DisposeCalled);
    }

    [Fact]
    public async Task CreateSessionAsync_WithModelInOptions_OpensTheSessionOfThatModelAsync()
    {
        // Arrange
        const string modelId = "qwen3.5-omni-plus-realtime";
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtimeManual.SessionCreated);
        Acknowledge(server, Snapshots.OmniRealtimeManual.SessionUpdated);
        Acknowledge(server, Snapshots.OmniRealtimeManual.SessionUpdated);
        var client = dashScopeClient.AsRealtimeClient(ModelId);

        // Act
        await using var session = await client.CreateSessionAsync(new RealtimeSessionOptions { Model = modelId });
        // the model is bound to the connection, a later update cannot change it
        await session.SendAsync(new SessionUpdateRealtimeClientMessage(new RealtimeSessionOptions { Model = "qwen3-omni-flash-realtime" }));

        // Assert
        _ = dashScopeClient.Received(1).CreateOmniRealtimeSocketSessionAsync(modelId, null, Arg.Any<CancellationToken>());
        Assert.Equal(modelId, session.GetService<ChatClientMetadata>()?.DefaultModelId);
        Assert.Equal(2, server.ServerReceivedMessages.Count);
        Assert.Empty(Checkers.GetSentMessage(server, 1)["session"]!.AsObject());
    }

    [Fact]
    public async Task CreateSessionAsync_WithOptions_SendsTheUpdateAndTakesTheAppliedConfigurationAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtimeManual.SessionCreated);
        Acknowledge(server, Snapshots.OmniRealtimeManual.SessionUpdated);
        var client = dashScopeClient.AsRealtimeClient(ModelId);
        var options = new RealtimeSessionOptions
        {
            Voice = "Serena",
            Instructions = Instructions,
            InputAudioFormat = new RealtimeAudioFormat("audio/pcm", 16000),
            OutputAudioFormat = new RealtimeAudioFormat("audio/wav", 24000),
            TranscriptionOptions = new TranscriptionOptions { ModelId = "qwen3-asr-flash-realtime" },
            MaxOutputTokens = 16384,
            OutputModalities = new List<string> { "text", "audio" },
            VoiceActivityDetection = new VoiceActivityDetectionOptions { Enabled = false }
        };

        // Act
        await using var session = await client.CreateSessionAsync(options);

        // Assert
        // nothing but the session.update went out
        Assert.Single(server.ServerReceivedMessages);
        var sent = Checkers.GetSentMessage(server, 0);
        Assert.Equal("session.update", (string?)sent["type"]);
        Assert.Equivalent(
            new OmniRealtimeSession
            {
                Voice = "Serena",
                Instructions = Instructions,
                Audio = new OmniRealtimeAudio(
                    Input: new(new OmniRealtimeAudioFormat(Type: "pcm", SampleRate: 16000)),
                    Output: new(new OmniRealtimeAudioFormat(Type: "wav", SampleRate: 24000))),
                InputAudioTranscription = new OmniRealtimeTranscription("qwen3-asr-flash-realtime"),
                TurnDetection = null,
                MaxTokens = 16384,
                Modalities = new List<string> { "text", "audio" }
            },
            sent["session"]!.Deserialize<OmniRealtimeSession>(DashScopeDefaults.SerializationOptions));

        // the manual mode is an explicit turn_detection null
        var sentSession = sent["session"]!.AsObject();
        Assert.True(sentSession.ContainsKey("turn_detection"));
        Assert.Null(sentSession["turn_detection"]);

        // the options are the configuration the server applied
        Assert.Equivalent(
            new RealtimeSessionOptions
            {
                Model = ModelId,
                Voice = "Serena",
                Instructions = Instructions,
                MaxOutputTokens = 16384,
                OutputModalities = new List<string> { "text", "audio" },
                InputAudioFormat = new RealtimeAudioFormat("audio/pcm", 16000),
                OutputAudioFormat = new RealtimeAudioFormat("audio/wav", 24000),
                TranscriptionOptions = new TranscriptionOptions { ModelId = "qwen3-asr-flash-realtime" },
                VoiceActivityDetection = new VoiceActivityDetectionOptions { Enabled = false }
            },
            session.Options);
    }

    [Fact]
    public async Task CreateSessionAsync_WithRejectedConfiguration_ThrowsAndClosesTheSessionAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtimeInvalidModalities.SessionCreated);
        server.Playlist.Enqueue(
            async s =>
            {
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeInvalidModalities.ServerError.GetMessageJson());
                // the server closes the connection right behind the rejection
                await s.WriteServerCloseAsync();
            });
        var client = dashScopeClient.AsRealtimeClient(ModelId);

        // Act
        var create = () => client.CreateSessionAsync(new RealtimeSessionOptions { OutputModalities = new List<string> { "audio" } });

        // Assert
        var exception = await Assert.ThrowsAsync<DashScopeException>(create);
        Assert.Equal("invalid_value", exception.Error!.Code);
        Assert.Equal(Snapshots.OmniRealtimeInvalidModalities.ServerError.Message.Error!.Message, exception.Error.Message);
        Assert.True(server.DisposeCalled);
    }

    [Fact]
    public async Task CreateSessionAsync_WithRetiredModel_ThrowsTheAnswerOfTheGatewayAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtimeRetiredModel.SessionCreated);
        server.Playlist.Enqueue(
            async s =>
            {
                await s.WriteServerMessageAsync(Snapshots.OmniRealtimeRetiredModel.GatewayError.GetMessageJson());
                // the gateway closes the connection right behind its answer
                await s.WriteServerCloseAsync();
            });
        var client = dashScopeClient.AsRealtimeClient(ModelId);

        // Act
        var create = () => client.CreateSessionAsync(new RealtimeSessionOptions { Voice = "Serena" });

        // Assert
        var exception = await Assert.ThrowsAsync<DashScopeException>(create);
        Assert.Equal("InvalidParameter", exception.Error!.Code);
        Assert.Equal("Model not exist.", exception.Error.Message);
        Assert.Equal(Snapshots.OmniRealtimeRetiredModel.GatewayError.Message.RequestId, exception.Error.RequestId);
        Assert.True(server.DisposeCalled);
    }

    [Fact]
    public async Task CreateSessionAsync_WithTranscriptionSession_ThrowsNotSupportedExceptionAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtime.SessionCreated);
        var client = dashScopeClient.AsRealtimeClient(ModelId);
        var options = new RealtimeSessionOptions { SessionKind = RealtimeSessionKind.Transcription };

        // Act
        var create = () => client.CreateSessionAsync(options);
        var update = async () =>
        {
            await using var session = await client.CreateSessionAsync();
            await session.SendAsync(new SessionUpdateRealtimeClientMessage(options));
        };

        // Assert
        await Assert.ThrowsAsync<NotSupportedException>(create);
        await Assert.ThrowsAsync<NotSupportedException>(update);
        Assert.Empty(server.ServerReceivedMessages);
    }

    public static TheoryData<ChatToolMode> ToolModesWithoutCounterpart { get; } = new()
    {
        ChatToolMode.None,
        new RequiredChatToolMode(null),
        new RequiredChatToolMode("get_current_weather")
    };

    [Theory]
    [MemberData(nameof(ToolModesWithoutCounterpart))]
    public async Task CreateSessionAsync_WithToolChoice_ThrowsNotSupportedExceptionAsync(ChatToolMode toolMode)
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtime.SessionCreated);
        var client = dashScopeClient.AsRealtimeClient(ModelId);
        var options = new RealtimeSessionOptions { ToolMode = toolMode };

        // Act
        var create = () => client.CreateSessionAsync(options);
        var update = async () =>
        {
            await using var session = await client.CreateSessionAsync();
            await session.SendAsync(new SessionUpdateRealtimeClientMessage(options));
        };

        // Assert
        await Assert.ThrowsAsync<NotSupportedException>(create);
        await Assert.ThrowsAsync<NotSupportedException>(update);
        Assert.Empty(server.ServerReceivedMessages);
    }

    [Fact]
    public void GetService_ReturnsMetadataAndClient()
    {
        // Arrange
        var baseAddress = new Uri("https://dashscope.aliyuncs.com/api/v1/");
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.BaseAddress.Returns(baseAddress);
        var client = dashScopeClient.AsRealtimeClient(ModelId);
        IRealtimeClient realtimeClient = client;

        // Act
        var metadata = realtimeClient.GetService<ChatClientMetadata>();
        var innerClient = realtimeClient.GetService<IDashScopeClient>();
        var self = realtimeClient.GetService<IRealtimeClient>();
        var withKey = realtimeClient.GetService(typeof(ChatClientMetadata), "key");

        // Assert
        Assert.Equal("dashscope", metadata?.ProviderName);
        Assert.Equal(baseAddress, metadata?.ProviderUri);
        Assert.Equal(ModelId, metadata?.DefaultModelId);
        Assert.Same(dashScopeClient, innerClient);
        Assert.Same(client, self);
        Assert.Null(withKey);
    }

    [Fact]
    public async Task SendAsync_WithRawSession_KeepsItsSettingsAndIsNeverEditedAsync()
    {
        // Arrange
        var raw = new OmniRealtimeSession
        {
            Temperature = 0.6f,
            TopP = 0.95f,
            MaxTokens = 4096,
            Seed = 1314,
            Video = new OmniRealtimeVideo(new OmniRealtimeVideoInput(RepresentationCompact: "normal"))
        };

        // Act
        var sent = await SendUpdateAsync(
            Snapshots.OmniRealtime.SessionCreated,
            new RealtimeSessionOptions
            {
                RawRepresentationFactory = () => raw,
                Voice = "Serena",
                Instructions = Instructions
            });

        // Assert
        Assert.Equal("Serena", (string?)sent["voice"]);
        Assert.Equal(Instructions, (string?)sent["instructions"]);
        Assert.Equal(0.6f, (float?)sent["temperature"]);
        Assert.Equal(0.95f, (float?)sent["top_p"]);
        Assert.Equal(4096, (int?)sent["max_tokens"]);
        Assert.Equal(1314, (int?)sent["seed"]);
        Assert.Equal("normal", (string?)sent["video"]!["input"]!["representation_compact"]);

        // the turn detection and the transcription keep their defaults, which leave the members out
        Assert.False(sent.ContainsKey("turn_detection"));
        Assert.False(sent.ContainsKey("input_audio_transcription"));

        // a raw instance may be handed to several updates, nothing of this one may stick to it
        Assert.Null(raw.Voice);
        Assert.Null(raw.Instructions);
    }

    [Fact]
    public async Task SendAsync_WithRawSessionInManualMode_SendsExplicitNullsAsync()
    {
        // Act
        var sent = await SendUpdateAsync(
            Snapshots.OmniRealtimeManual.SessionCreated,
            new RealtimeSessionOptions
            {
                RawRepresentationFactory = () => new OmniRealtimeSession { TurnDetection = null, InputAudioTranscription = null }
            });

        // Assert
        Assert.True(sent.ContainsKey("turn_detection"));
        Assert.Null(sent["turn_detection"]);
        Assert.True(sent.ContainsKey("input_audio_transcription"));
        Assert.Null(sent["input_audio_transcription"]);
    }

    [Fact]
    public async Task SendAsync_WithVoiceActivityDetection_SwitchesBetweenTheModesAsync()
    {
        // Arrange
        var sessionCreated = Snapshots.OmniRealtime.SessionCreated;
        var disabled = new VoiceActivityDetectionOptions { Enabled = false };
        var enabled = new VoiceActivityDetectionOptions();

        // Act
        // disabling switches to the manual mode whatever the raw session configures
        var manual = await SendUpdateAsync(
            sessionCreated,
            new RealtimeSessionOptions
            {
                VoiceActivityDetection = disabled,
                RawRepresentationFactory = () => new OmniRealtimeSession { TurnDetection = new OmniRealtimeTurnDetection { Type = "semantic_vad" } }
            });

        // enabling keeps the configuration of the raw session ...
        var semantic = await SendUpdateAsync(
            sessionCreated,
            new RealtimeSessionOptions
            {
                VoiceActivityDetection = enabled,
                RawRepresentationFactory = () => new OmniRealtimeSession
                {
                    TurnDetection = new OmniRealtimeTurnDetection { Type = "semantic_vad", Threshold = 0.3f }
                }
            });

        // ... and enables the server VAD otherwise, so that the manual mode of a session ends
        var serverVad = await SendUpdateAsync(
            sessionCreated,
            new RealtimeSessionOptions
            {
                VoiceActivityDetection = enabled,
                RawRepresentationFactory = () => new OmniRealtimeSession { TurnDetection = null }
            });

        // Assert
        Assert.True(manual.ContainsKey("turn_detection"));
        Assert.Null(manual["turn_detection"]);
        Assert.Equal("semantic_vad", (string?)semantic["turn_detection"]!["type"]);
        Assert.Equal(0.3f, (float?)semantic["turn_detection"]!["threshold"]);
        Assert.Equal("server_vad", (string?)serverVad["turn_detection"]!["type"]);
    }

    [Fact]
    public async Task SendAsync_WithAudioFormats_ReplacesTheFormatAndKeepsTheRestOfTheRawSessionAsync()
    {
        // Act
        var sent = await SendUpdateAsync(
            Snapshots.OmniRealtimeManual.SessionCreated,
            new RealtimeSessionOptions
            {
                InputAudioFormat = new RealtimeAudioFormat("audio/pcm", 16000),
                OutputAudioFormat = new RealtimeAudioFormat("audio/wav", 24000),
                Voice = "Serena",
                RawRepresentationFactory = () => new OmniRealtimeSession
                {
                    Audio = new OmniRealtimeAudio(
                        Input: new(new OmniRealtimeAudioFormat(
                            Type: "pcm",
                            SampleRate: 8000,
                            SampleFormat: "s16le",
                            Channels: 2,
                            ChannelLayout: "raw_mic_array")),
                        Output: new(new OmniRealtimeAudioFormat(Type: "wav", SampleRate: 16000), Voice: "Tina"))
                }
            });

        // Assert
        var input = sent["audio"]!["input"]!["format"]!.AsObject();
        Assert.Equal("pcm", (string?)input["type"]);
        Assert.Equal(16000, (int?)input["sample_rate"]);

        // the members the options don't name stay
        Assert.Equal("s16le", (string?)input["sample_format"]);
        Assert.Equal(2, (int?)input["channels"]);
        Assert.Equal("raw_mic_array", (string?)input["channel_layout"]);

        var output = sent["audio"]!["output"]!;
        Assert.Equal("wav", (string?)output["format"]!["type"]);
        Assert.Equal(24000, (int?)output["format"]!["sample_rate"]);

        // the voice goes wherever the raw session put it
        Assert.Equal("Serena", (string?)sent["voice"]);
        Assert.Equal("Serena", (string?)output["voice"]);
    }

    public static TheoryData<string, string> AudioMediaTypes { get; } = new()
    {
        { "audio/pcm", "pcm" },
        { "pcm", "pcm" },
        { "audio/wav", "wav" },
        { "audio/x-wav", "wav" },
        { "AUDIO/L16;rate=8000", "pcm" }
    };

    [Theory]
    [MemberData(nameof(AudioMediaTypes))]
    public async Task SendAsync_WithInputAudioFormat_SendsTheFormatOfTheApiAsync(string mediaType, string format)
    {
        // Act
        var sent = await SendUpdateAsync(
            Snapshots.OmniRealtimeManual.SessionCreated,
            new RealtimeSessionOptions { InputAudioFormat = new RealtimeAudioFormat(mediaType, 8000) });

        // Assert
        var input = sent["audio"]!["input"]!["format"]!.AsObject();
        Assert.Equal(format, (string?)input["type"]);
        Assert.Equal(8000, (int?)input["sample_rate"]);
    }

    [Fact]
    public async Task SendAsync_WithTools_MapsFunctionsAndMcpServersAsync()
    {
        // Arrange
        var weatherReporter = Substitute.For<IWeatherReporter>();
        var function = AIFunctionFactory.Create(
            ([Description("要获取天气的省市名称，例如浙江省杭州市")] string location) => weatherReporter.GetWeather(location),
            "get_current_weather");
        var mcp = new HostedMcpServerTool("deepwiki", new Uri("https://mcp.deepwiki.com/mcp"))
        {
            Headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { ["Authorization"] = "Bearer token", ["X-Other"] = "value" },
            AllowedTools = new List<string> { "read_wiki_structure" },
            ApprovalMode = HostedMcpServerToolApprovalMode.NeverRequire
        };

        // Act
        var sent = await SendUpdateAsync(
            Snapshots.OmniRealtimeManual.SessionCreated,
            new RealtimeSessionOptions { Tools = new List<AITool> { function, mcp } });

        // Assert
        var tools = sent["tools"]!.AsArray();
        Assert.Equal(2, tools.Count);

        var sentFunction = tools[0]!;
        Assert.Equal("function", (string?)sentFunction["type"]);
        Assert.Equal("get_current_weather", (string?)sentFunction["function"]!["name"]);
        Assert.Equal("object", (string?)sentFunction["function"]!["parameters"]!["type"]);
        Assert.Equal("string", (string?)sentFunction["function"]!["parameters"]!["properties"]!["location"]!["type"]);

        var sentServer = tools[1]!;
        Assert.Equal("mcp", (string?)sentServer["type"]);
        Assert.Equal("deepwiki", (string?)sentServer["server_label"]);
        Assert.Equal("https://mcp.deepwiki.com/mcp", (string?)sentServer["server_url"]);
        Assert.Equal("never", (string?)sentServer["require_approval"]);
        Assert.Equal("read_wiki_structure", (string?)sentServer["allowed_tools"]![0]);

        // the API takes the Authorization header apart from the other ones
        Assert.Equal("Bearer token", (string?)sentServer["authorization"]);
        var headers = sentServer["headers"]!.AsObject();
        Assert.Equal("value", (string?)Assert.Single(headers).Value);
    }

    [Fact]
    public async Task SendAsync_WithMcpServerWithoutApprovalMode_LeavesItToTheServerAsync()
    {
        // Act
        var sent = await SendUpdateAsync(
            Snapshots.OmniRealtimeManual.SessionCreated,
            new RealtimeSessionOptions
            {
                Tools = new List<AITool> { new HostedMcpServerTool("deepwiki", "https://mcp.deepwiki.com/mcp") }
            });

        // Assert
        // the server asks before every call by default; an approval mode for specific tools has no counterpart either
        var serverTool = sent["tools"]![0]!.AsObject();
        Assert.False(serverTool.ContainsKey("require_approval"));
        Assert.False(serverTool.ContainsKey("headers"));
        Assert.False(serverTool.ContainsKey("allowed_tools"));
    }

    [Fact]
    public async Task SendAsync_WithToolWithoutCounterpart_ThrowsNotSupportedExceptionAsync()
    {
        // Arrange
        var sessionCreated = Snapshots.OmniRealtimeManual.SessionCreated;

        // Act
        var webSearch = () => SendUpdateAsync(
            sessionCreated,
            new RealtimeSessionOptions { Tools = [new HostedWebSearchTool()] });
        var builtInServer = () => SendUpdateAsync(
            sessionCreated,
            new RealtimeSessionOptions { Tools = [new HostedMcpServerTool("deepwiki", "a-built-in-server")] });

        // Assert
        await Assert.ThrowsAsync<NotSupportedException>(webSearch);
        await Assert.ThrowsAsync<NotSupportedException>(builtInServer);
    }

    [Fact]
    public async Task SendAsync_WithAudioAppended_SendsBase64ChunksThenTheCommitAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtimeManual.SessionCreated);
        await using var session = await dashScopeClient.AsRealtimeClient(ModelId).CreateSessionAsync();

        // Act
        await session.SendAsync(
            new InputAudioBufferAppendRealtimeClientMessage(new DataContent(new byte[] { 1, 2, 3 }, "audio/pcm")) { MessageId = "event-1" });
        // a data uri carries the bytes the same way
        await session.SendAsync(
            new InputAudioBufferAppendRealtimeClientMessage(new DataContent("data:audio/pcm;base64,BQU=")) { MessageId = "event-2" });
        await session.SendAsync(new InputAudioBufferCommitRealtimeClientMessage { MessageId = "event-3" });

        // Assert
        AssertSent(server, 0, """{"event_id":"event-1","type":"input_audio_buffer.append","audio":"AQID"}""");
        AssertSent(server, 1, """{"event_id":"event-2","type":"input_audio_buffer.append","audio":"BQU="}""");
        AssertSent(server, 2, """{"event_id":"event-3","type":"input_audio_buffer.commit"}""");
    }

    [Fact]
    public async Task SendAsync_WithOtherMediaAppended_ThrowsNotSupportedExceptionAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtimeManual.SessionCreated);
        await using var session = await dashScopeClient.AsRealtimeClient(ModelId).CreateSessionAsync();

        // Act
        var append = () => session.SendAsync(
            new InputAudioBufferAppendRealtimeClientMessage(new DataContent(new byte[] { 1, 2, 3 }, "image/jpeg")));

        // Assert
        await Assert.ThrowsAsync<NotSupportedException>(append);
        Assert.Empty(server.ServerReceivedMessages);
    }

    [Fact]
    public async Task SendAsync_WithTextMessage_CreatesAMessageItemAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtimeManual.SessionCreated);
        await using var session = await dashScopeClient.AsRealtimeClient(ModelId).CreateSessionAsync();

        // Act
        await session.SendAsync(
            new CreateConversationItemRealtimeClientMessage(
                new RealtimeConversationItem([new TextContent("用一句话介绍博客园。")], "item-local", ChatRole.User)) { MessageId = "event-1" });
        // a role the API does not know reads as the user, a missing text as an empty one
        await session.SendAsync(
            new CreateConversationItemRealtimeClientMessage(new RealtimeConversationItem([new TextContent(null)], role: ChatRole.System)));

        // Assert
        AssertSent(
            server,
            0,
            """{"event_id":"event-1","type":"conversation.item.create","item":{"id":"item-local","type":"message","role":"user","content":[{"type":"input_text","text":"用一句话介绍博客园。"}]}}""");
        var system = Checkers.GetSentMessage(server, 1)["item"]!.AsObject();
        Assert.Equal("system", (string?)system["role"]);
        Assert.False(system.ContainsKey("id"));
        Assert.Equal(string.Empty, (string?)system["content"]![0]!["text"]);
    }

    [Fact]
    public async Task SendAsync_WithMessageOfOtherContent_ThrowsNotSupportedExceptionAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtimeManual.SessionCreated);
        await using var session = await dashScopeClient.AsRealtimeClient(ModelId).CreateSessionAsync();

        // Act
        var create = () => session.SendAsync(
            new CreateConversationItemRealtimeClientMessage(
                new RealtimeConversationItem([new DataContent(new byte[] { 1 }, "audio/pcm")], role: ChatRole.User)));

        // Assert
        await Assert.ThrowsAsync<NotSupportedException>(create);
        Assert.Empty(server.ServerReceivedMessages);
    }

    [Fact]
    public async Task SendAsync_WithEmptyItem_SendsNothingAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtimeManual.SessionCreated);
        await using var session = await dashScopeClient.AsRealtimeClient(ModelId).CreateSessionAsync();

        // Act
        await session.SendAsync(new CreateConversationItemRealtimeClientMessage(new RealtimeConversationItem([])));

        // Assert
        Assert.Empty(server.ServerReceivedMessages);
    }

    [Fact]
    public async Task SendAsync_WithFunctionResult_CreatesAFunctionCallOutputAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtimeManual.SessionCreated);
        await using var session = await dashScopeClient.AsRealtimeClient(ModelId).CreateSessionAsync();

        // Act
        // the result goes out as JSON, a string as a JSON string
        await session.SendAsync(
            new CreateConversationItemRealtimeClientMessage(
                new RealtimeConversationItem([new FunctionResultContent("call-1", "北京今天天气为霾转晴")])) { MessageId = "event-1" });

        // the string an AIFunction returns arrives as a JsonElement, it goes out the same way
        await session.SendAsync(
            new CreateConversationItemRealtimeClientMessage(
                new RealtimeConversationItem(
                    [new FunctionResultContent("call-2", JsonSerializer.SerializeToElement("北京今天天气为霾转晴"))])));

        // any other result is serialized with the defaults of Microsoft.Extensions.AI
        var weather = new { temperature = 4, locations = new[] { "北京" } };
        await session.SendAsync(
            new CreateConversationItemRealtimeClientMessage(
                new RealtimeConversationItem([new FunctionResultContent("call-3", weather)])));
        await session.SendAsync(
            new CreateConversationItemRealtimeClientMessage(new RealtimeConversationItem([new FunctionResultContent("call-4", null)])));

        // Assert
        AssertSent(
            server,
            0,
            """{"event_id":"event-1","type":"conversation.item.create","item":{"type":"function_call_output","call_id":"call-1","output":"\"北京今天天气为霾转晴\""}}""");
        AssertSent(
            server,
            1,
            """{"type":"conversation.item.create","item":{"type":"function_call_output","call_id":"call-2","output":"\"北京今天天气为霾转晴\""}}""");
        var serialized = Checkers.GetSentMessage(server, 2)["item"]!;
        Assert.Equal("call-3", (string?)serialized["call_id"]);
        var output = serialized["output"]!.GetValue<string>();
        Assert.Equal(JsonSerializer.Serialize(weather, AIJsonUtilities.DefaultOptions), output);
        Assert.Contains('\n', output);
        AssertSent(server, 3, """{"type":"conversation.item.create","item":{"type":"function_call_output","call_id":"call-4","output":""}}""");
    }

    [Fact]
    public async Task SendAsync_WithFunctionCall_CreatesAFunctionCallItemAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtimeManual.SessionCreated);
        await using var session = await dashScopeClient.AsRealtimeClient(ModelId).CreateSessionAsync();

        // Act
        await session.SendAsync(
            new CreateConversationItemRealtimeClientMessage(
                new RealtimeConversationItem(
                    [new FunctionCallContent("call-1", "get_current_weather", new Dictionary<string, object?> { ["location"] = "北京" })])));
        // a call without arguments names an empty object
        await session.SendAsync(
            new CreateConversationItemRealtimeClientMessage(new RealtimeConversationItem([new FunctionCallContent("call-2", "get_current_time")])));

        // Assert
        var first = Checkers.GetSentMessage(server, 0)["item"]!;
        Assert.Equal("function_call", (string?)first["type"]);
        Assert.Equal("call-1", (string?)first["call_id"]);
        Assert.Equal("get_current_weather", (string?)first["name"]);
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse("""{"location":"北京"}"""),
                JsonNode.Parse(first["arguments"]!.GetValue<string>())));
        AssertSent(
            server,
            1,
            """{"type":"conversation.item.create","item":{"type":"function_call","call_id":"call-2","name":"get_current_time","arguments":"{}"}}""");
    }

    [Fact]
    public async Task SendAsync_WithMcpApprovalResponse_CreatesTheAnswerAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtimeManual.SessionCreated);
        await using var session = await dashScopeClient.AsRealtimeClient(ModelId).CreateSessionAsync();

        // Act
        await session.SendAsync(
            new CreateConversationItemRealtimeClientMessage(
                new RealtimeConversationItem(
                    [
                        new ToolApprovalResponseContent(
                            "mcpr-1",
                            approved: false,
                            new McpServerToolCallContent("call-1", "read_wiki_structure", "deepwiki"))
                    ])) { MessageId = "event-1" });

        // Assert
        AssertSent(
            server,
            0,
            """{"event_id":"event-1","type":"conversation.item.create","item":{"type":"mcp_approval_response","approval_request_id":"mcpr-1","approve":false}}""");
    }

    [Fact]
    public async Task SendAsync_WithResponseCreate_CreatesTheItemsThenTriggersTheResponseAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtimeManual.SessionCreated);
        await using var session = await dashScopeClient.AsRealtimeClient(ModelId).CreateSessionAsync();

        // Act
        await session.SendAsync(
            new CreateResponseRealtimeClientMessage
            {
                MessageId = "event-2",
                Instructions = "Answer briefly", // the per-response overrides have no counterpart
                Items = new List<RealtimeConversationItem> { new([new TextContent("你好")], role: ChatRole.User) }
            });

        // Assert
        var item = Checkers.GetSentMessage(server, 0);
        Assert.Equal("conversation.item.create", (string?)item["type"]);
        Assert.True(Guid.TryParse((string?)item["event_id"]!, out _));
        AssertSent(server, 1, """{"event_id":"event-2","type":"response.create"}""");
    }

    [Fact]
    public async Task SendAsync_WithRawJson_SendsTheEventWithTheIdOfTheMessageAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtimeManual.SessionCreated);
        await using var session = await dashScopeClient.AsRealtimeClient(ModelId).CreateSessionAsync();

        // Act
        await session.SendAsync(
            new RealtimeClientMessage { MessageId = "event-1", RawRepresentation = new JsonObject { ["type"] = "input_audio_buffer.clear" } });
        await session.SendAsync(
            new RealtimeClientMessage { MessageId = "event-2", RawRepresentation = """{"event_id":"event-x","type":"response.cancel"}""" });
        await session.SendAsync(
            new RealtimeClientMessage { MessageId = "event-3", RawRepresentation = """{"type":"input_image_buffer.append","image":"AQID"}""" });
        var unsupported = () => session.SendAsync(new RealtimeClientMessage { RawRepresentation = new OmniRealtimeSession() });

        // Assert
        AssertSent(server, 0, """{"type":"input_audio_buffer.clear","event_id":"event-1"}""");
        // an event id of the raw event is kept
        AssertSent(server, 1, """{"event_id":"event-x","type":"response.cancel"}""");
        AssertSent(server, 2, """{"type":"input_image_buffer.append","image":"AQID","event_id":"event-3"}""");
        await Assert.ThrowsAsync<NotSupportedException>(unsupported);
        Assert.Equal(3, server.ServerReceivedMessages.Count);
    }

    [Fact]
    public async Task SendAsync_AfterDispose_ThrowsObjectDisposedExceptionAsync()
    {
        // Arrange
        var (dashScopeClient, _, _) = await GetDashScopeClientAsync(Snapshots.OmniRealtimeManual.SessionCreated);
        var session = await dashScopeClient.AsRealtimeClient(ModelId).CreateSessionAsync();

        // Act
        await session.DisposeAsync();
        await session.DisposeAsync();
        var send = () => session.SendAsync(new InputAudioBufferCommitRealtimeClientMessage());

        // Assert
        await Assert.ThrowsAsync<ObjectDisposedException>(send);
    }

    [Fact]
    public async Task SendAsync_Concurrently_SendsEveryMessageWholeAsync()
    {
        // Arrange
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(Snapshots.OmniRealtimeManual.SessionCreated);
        await using var session = await dashScopeClient.AsRealtimeClient(ModelId).CreateSessionAsync();
        var messages = Enumerable.Range(0, 20)
            .Select(i => new InputAudioBufferAppendRealtimeClientMessage(new DataContent(new[] { (byte)i }, "audio/pcm")) { MessageId = $"event-{i}" })
            .ToList();

        // Act
        await Task.WhenAll(messages.Select(message => session.SendAsync(message)));

        // Assert
        Assert.Equal(20, server.ServerReceivedMessages.Count);
        Assert.Equal(
            Enumerable.Range(0, 20).Select(i => $"event-{i}").Order(StringComparer.Ordinal),
            server.ServerReceivedMessages
                .Select(message => JsonNode.Parse(message)!["event_id"]!.GetValue<string>())
                .Order(StringComparer.Ordinal));
    }

    /// <summary>
    /// A DashScope client whose realtime sessions run over a fake socket, the session.created
    /// event of the given capture answered already.
    /// </summary>
    private static async Task<(IDashScopeClient DashScopeClient, OmniRealtimeSocketSession SocketSession, FakeClientWebSocket Server)>
        GetDashScopeClientAsync(SocketMessageSnapshot<OmniRealtimeServerEvent> sessionCreated)
    {
        var (session, server) = await Sut.GetOmniRealtimeSessionAsync(sessionCreated);
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient
            .CreateOmniRealtimeSocketSessionAsync(Arg.Any<string>(), Arg.Any<DataInspectionOptions?>(), Arg.Any<CancellationToken>())
            .Returns(session);
        return (dashScopeClient, session, server);
    }

    /// <summary>
    /// Scripts the server to answer the next client message with a session.updated confirmation.
    /// </summary>
    private static void Acknowledge(FakeClientWebSocket server, SocketMessageSnapshot<OmniRealtimeServerEvent> sessionUpdated)
        => server.Playlist.Enqueue(s => s.WriteServerMessageAsync(sessionUpdated.GetMessageJson()));

    /// <summary>
    /// Sends a session update over a session of its own, confirmed by the server, and answers the
    /// session of the event that went out.
    /// </summary>
    private static async Task<JsonObject> SendUpdateAsync(
        SocketMessageSnapshot<OmniRealtimeServerEvent> sessionCreated,
        RealtimeSessionOptions options)
    {
        var (dashScopeClient, _, server) = await GetDashScopeClientAsync(sessionCreated);
        Acknowledge(server, Snapshots.OmniRealtimeManual.SessionUpdated);
        await using var session = await dashScopeClient.AsRealtimeClient(ModelId).CreateSessionAsync();
        await session.SendAsync(new SessionUpdateRealtimeClientMessage(options));
        return Checkers.GetSentMessage(server, 0)["session"]!.AsObject();
    }

    /// <summary>
    /// The client message at the index is the event of the expected JSON. The event id is left to
    /// the session - which generates one - when the expectation names none.
    /// </summary>
    private static void AssertSent(FakeClientWebSocket server, int index, string expectedJson)
    {
        var actual = Checkers.GetSentMessage(server, index).AsObject();
        var expected = JsonNode.Parse(expectedJson)!.AsObject();
        if (expected.ContainsKey("event_id") == false)
        {
            Assert.True(Guid.TryParse((string?)actual["event_id"]!, out _));
            actual.Remove("event_id");
        }

        Assert.True(JsonNode.DeepEquals(actual, expected), $"Sent: {actual.ToJsonString()}{Environment.NewLine}Expected: {expectedJson}");
    }

    /// <summary>
    /// Plays a server that fires events on its own (the VAD mode): the enumeration starts first,
    /// the events follow, then the connection closes.
    /// </summary>
    private static async Task<List<RealtimeServerMessage>> ReadServerEventsAsync(
        IRealtimeClientSession session,
        FakeClientWebSocket server,
        params SocketMessageSnapshot[] serverEvents)
    {
        var messages = session.GetStreamingResponseAsync().ToListAsync();
        foreach (var serverEvent in serverEvents)
        {
            await server.WriteServerMessageAsync(serverEvent.GetMessageJson());
        }

        await server.WriteServerCloseAsync();
        return await messages;
    }
}
