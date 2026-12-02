using System.Diagnostics;
using System.Text.Json;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Tests.Shared.Utils;
using Microsoft.Extensions.AI;
using NSubstitute;

// ReSharper disable AccessToDisposedClosure
namespace Cnblogs.DashScope.AI.UnitTests;

[Collection(nameof(TextToSpeechClientCollection))]
public class TextToSpeechClientTests
{
    /// <summary>
    /// The name of the activity source the telemetry tests listen to. Each test class uses its own,
    /// so the classes running in parallel do not see each other's activities.
    /// </summary>
    private const string TelemetrySourceName = "Cnblogs.DashScope.AI.UnitTests.TextToSpeechClientTests";

    private const string ModelId = "cosyvoice-v2";
    private const string TaskId = "6d5c4b3a-0000-4000-8000-000000000001";
    private const string Voice = "longxiaochun_v2";

    private static readonly DashScopeWebSocketResponse<SpeechSynthesizerOutput> TaskStarted = new(
        new DashScopeWebSocketResponseHeader(TaskId, "task-started", null, null, new DashScopeWebSocketResponseHeaderAttributes(null)),
        new DashScopeWebSocketResponsePayload<SpeechSynthesizerOutput>(null, null));

    private static readonly DashScopeWebSocketResponse<SpeechSynthesizerOutput> TaskFinished = new(
        new DashScopeWebSocketResponseHeader(TaskId, "task-finished", null, null, new DashScopeWebSocketResponseHeaderAttributes(null)),
        new DashScopeWebSocketResponsePayload<SpeechSynthesizerOutput>(
            new SpeechSynthesizerOutput(null),
            new DashScopeWebSocketResponseUsage(34)));

    // the service answers a failed task without the attributes the other events carry
    private static readonly DashScopeWebSocketResponse<SpeechSynthesizerOutput> TaskFailed = new(
        new DashScopeWebSocketResponseHeader(
            TaskId,
            "task-failed",
            "InvalidParameter",
            "[cosyvoice:]Engine return error code: 418",
            null!),
        new DashScopeWebSocketResponsePayload<SpeechSynthesizerOutput>(null, null));

    [Fact]
    public void TextToSpeechClient_NullArguments_ThrowArgumentNullException()
    {
        // Arrange
        var dashScopeClient = Substitute.For<IDashScopeClient>();

        // Act
        var noClient = () => new DashScopeTextToSpeechClient(null!, ModelId);
        var noModel = () => new DashScopeTextToSpeechClient(dashScopeClient, null!);

        // Assert
        Assert.Throws<ArgumentNullException>(noClient);
        Assert.Throws<ArgumentNullException>(noModel);
    }

    [Fact]
    public async Task TextToSpeechClient_NullText_ThrowsArgumentNullExceptionAsync()
    {
        // Arrange
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var client = dashScopeClient.AsTextToSpeechClient(ModelId);

        // Act
        var audio = () => client.GetAudioAsync(null!);
        var stream = async () => await client.GetStreamingAudioAsync(null!).ToListAsync();

        // Assert
        await Assert.ThrowsAsync<ArgumentNullException>(audio);
        await Assert.ThrowsAsync<ArgumentNullException>(stream);
        _ = dashScopeClient.DidNotReceive().CreateSpeechSynthesizerSocketSessionAsync(
            Arg.Any<string>(), Arg.Any<DataInspectionOptions?>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task TextToSpeechClient_StreamWithMappedOptions_SendsEquivalentRunTaskAsync()
    {
        // Arrange
        var testCase = Snapshots.MicrosoftExtensionsAi.TextToSpeechMappedOptions;
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        PlayFullFlow(server, frames: [Snapshots.MicrosoftExtensionsAi.TextToSpeechAudio]);
        var client = dashScopeClient.AsTextToSpeechClient(testCase.RequestModel.Payload.Model!);
        const string text = "Hello, this is 110.";

        // Act
        var updates = await client.GetStreamingAudioAsync(
            text,
            new TextToSpeechOptions
            {
                VoiceId = Voice,
                AudioFormat = "audio/mpeg",
                Speed = 1.5f,
                Pitch = 1.2f,
                Volume = 0.8f,
                Language = "en-US"
            }).ToArrayAsync();

        // Assert
        var runTask = GetSentMessage<DashScopeWebSocketRequest<SpeechSynthesizerInput, SpeechSynthesizerParameters>>(server, 0);
        var taskId = runTask.Header.TaskId;
        runTask.Header.TaskId = testCase.RequestModel.Header.TaskId;
        Assert.Equivalent(testCase.RequestModel, runTask);

        // the text follows in a continue-task, the finish-task ends the input
        Assert.Equal(3, server.ServerReceivedMessages.Count);
        Assert.Equal("continue-task", Checkers.GetSentMessage(server, 1)["header"]!["action"]!.GetValue<string>());
        Assert.Equal(text, Checkers.GetSentMessage(server, 1)["payload"]!["input"]!["text"]!.GetValue<string>());
        Assert.Equal("finish-task", Checkers.GetSentMessage(server, 2)["header"]!["action"]!.GetValue<string>());
        Assert.All(
            new[] { 1, 2 },
            i => Assert.Equal(taskId, Checkers.GetSentMessage(server, i)["header"]!["task_id"]!.GetValue<string>()));

        // the media type follows the format, the usage is the character count of the task
        var audioUpdates = updates[..^1];
        Assert.Equal("audio/mpeg", Assert.Single(audioUpdates[0].Contents.OfType<DataContent>()).MediaType);
        Assert.All(updates, u => Assert.Equal(taskId, u.ResponseId));
        Assert.All(updates, u => Assert.Equal(ModelId, u.ModelId));
    }

    [Theory]
    [InlineData("mp3", "mp3")]
    [InlineData("audio/mpeg", "mp3")]
    [InlineData("audio/wav", "wav")]
    [InlineData("PCM", "pcm")]
    [InlineData("audio/l16", "pcm")]
    [InlineData("audio/opus", "opus")]
    public async Task TextToSpeechClient_StreamWithAudioFormat_SendsFormatAsync(string audioFormat, string format)
    {
        // Arrange
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        PlayFullFlow(server);
        var client = dashScopeClient.AsTextToSpeechClient(ModelId);

        // Act
        _ = await client.GetStreamingAudioAsync("hello", new TextToSpeechOptions
        {
            VoiceId = Voice,
            AudioFormat = audioFormat
        }).ToListAsync();

        // Assert
        var runTask = GetSentMessage<DashScopeWebSocketRequest<SpeechSynthesizerInput, SpeechSynthesizerParameters>>(server, 0);
        Assert.Equal(format, runTask.Payload.Parameters!.Format);
    }

    [Theory]
    [InlineData("zh", "zh")]
    [InlineData("en-US", "en")]
    [InlineData("pt_BR", "pt")]
    public async Task TextToSpeechClient_StreamWithLanguage_SendsPrimarySubtagAsLanguageHintAsync(string language, string hint)
    {
        // Arrange
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        PlayFullFlow(server);
        var client = dashScopeClient.AsTextToSpeechClient(ModelId);

        // Act
        _ = await client.GetStreamingAudioAsync("hello", new TextToSpeechOptions
        {
            VoiceId = Voice,
            Language = language
        }).ToListAsync();

        // Assert
        var runTask = GetSentMessage<DashScopeWebSocketRequest<SpeechSynthesizerInput, SpeechSynthesizerParameters>>(server, 0);
        Assert.Equal(new List<string> { hint }, runTask.Payload.Parameters!.LanguageHints);
    }

    [Theory]
    [InlineData(-0.1f)]
    [InlineData(1.5f)]
    [InlineData(100f)]
    public async Task TextToSpeechClient_StreamWithVolumeOutsideUnitRange_ThrowsArgumentOutOfRangeExceptionAsync(float volume)
    {
        // Arrange
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        var client = dashScopeClient.AsTextToSpeechClient(ModelId);

        // Act
        var stream = async () => await client.GetStreamingAudioAsync("hello", new TextToSpeechOptions { VoiceId = Voice, Volume = volume }).ToListAsync();

        // Assert
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(stream);
        _ = dashScopeClient.DidNotReceive().CreateSpeechSynthesizerSocketSessionAsync(
            Arg.Any<string>(), Arg.Any<DataInspectionOptions?>(), Arg.Any<CancellationToken>());
        Assert.Empty(server.ServerReceivedMessages);
    }

    [Fact]
    public async Task TextToSpeechClient_StreamWithVolumeNotANumber_ThrowsArgumentOutOfRangeExceptionAsync()
    {
        // Arrange
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var client = dashScopeClient.AsTextToSpeechClient(ModelId);

        // Act
        var nan = () => client.GetAudioAsync("hello", new TextToSpeechOptions { VoiceId = Voice, Volume = float.NaN });
        var infinite = () => client.GetAudioAsync("hello", new TextToSpeechOptions { VoiceId = Voice, Volume = float.PositiveInfinity });

        // Assert
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(nan);
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(infinite);
    }

    [Fact]
    public async Task TextToSpeechClient_StreamWithoutVoice_ThrowsArgumentExceptionAsync()
    {
        // Arrange
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        var client = dashScopeClient.AsTextToSpeechClient(ModelId);

        // Act
        var stream = async () => await client.GetStreamingAudioAsync("hello").ToListAsync();

        // Assert
        await Assert.ThrowsAsync<ArgumentException>(stream);
        Assert.Empty(server.ServerReceivedMessages);
    }

    [Fact]
    public async Task TextToSpeechClient_StreamWithRawRepresentationFactory_KeepsRawMembersAndFillsTheRestAsync()
    {
        // Arrange
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        PlayFullFlow(server);
        var client = dashScopeClient.AsTextToSpeechClient(ModelId);
        // the raw parameters carry a member the options don't expose and one they do (the rate)
        var raw = new SpeechSynthesizerParameters { Voice = "longwan_v2", SampleRate = 24000, Rate = 1.1f };

        // Act
        _ = await client.GetStreamingAudioAsync("hello", new TextToSpeechOptions
        {
            VoiceId = Voice,
            Speed = 2f,
            Pitch = 0.9f,
            RawRepresentationFactory = _ => raw
        }).ToListAsync();

        // Assert
        var parameters = GetSentMessage<DashScopeWebSocketRequest<SpeechSynthesizerInput, SpeechSynthesizerParameters>>(server, 0)
            .Payload.Parameters!;
        Assert.Equivalent(new SpeechSynthesizerParameters { Voice = "longwan_v2", SampleRate = 24000, Rate = 1.1f, Pitch = 0.9f }, parameters);

        // the raw instance is not edited in place
        Assert.Null(raw.Pitch);
    }

    [Fact]
    public async Task TextToSpeechClient_StreamWithRawAdditionalProperty_SendsItWithoutEditingTheInstanceAsync()
    {
        // Arrange
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        PlayFullFlow(server);
        var client = dashScopeClient.AsTextToSpeechClient(ModelId);
        var raw = new SpeechSynthesizerParameters { Format = "mp3", WordTimestampEnabled = true };

        // Act
        _ = await client.GetStreamingAudioAsync("hello", new TextToSpeechOptions
        {
            VoiceId = Voice,
            AdditionalProperties = new AdditionalPropertiesDictionary { { "raw", raw } }
        }).ToListAsync();

        // Assert
        var parameters = GetSentMessage<DashScopeWebSocketRequest<SpeechSynthesizerInput, SpeechSynthesizerParameters>>(server, 0)
            .Payload.Parameters!;
        Assert.Equivalent(
            new SpeechSynthesizerParameters { Voice = Voice, Format = "mp3", WordTimestampEnabled = true },
            parameters);

        // a raw instance may be handed to several requests, the voice of this one must not stick to it
        Assert.Null(raw.Voice);
    }

    [Fact]
    public async Task TextToSpeechClient_StreamDefaultFormat_OneUpdatePerAudioChunkAndReportsUsageAsync()
    {
        // Arrange
        var audio = Snapshots.MicrosoftExtensionsAi.TextToSpeechAudio;
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        // the server sends one frame of 8000 bytes and one of 1000: the first is longer than the
        // 4096 bytes the socket reads at once
        PlayFullFlow(server, frames: [audio[..8000], audio[8000..]]);
        var client = dashScopeClient.AsTextToSpeechClient(ModelId);

        // Act
        var updates = await client.GetStreamingAudioAsync("今天天气不错", new TextToSpeechOptions { VoiceId = Voice }).ToArrayAsync();

        // Assert
        var taskId = Checkers.GetSentMessage(server, 0)["header"]!["task_id"]!.GetValue<string>();
        var audioUpdates = updates[..^1];
        Assert.Equal(3, audioUpdates.Length);
        Assert.Equal(
            new[] { 4096, 3904, 1000 },
            audioUpdates.Select(u => u.Contents.OfType<DataContent>().Single().Data.Length).ToArray());
        Assert.Equal(
            audio,
            audioUpdates.SelectMany(u => u.Contents.OfType<DataContent>().Single().Data.ToArray()).ToArray());

        // without a format the service answers pcm, and the usage of the cosyvoice models is the character count
        Assert.All(
            audioUpdates,
            u =>
            {
                Assert.Equal(TextToSpeechResponseUpdateKind.AudioUpdating, u.Kind);
                Assert.Equal("audio/pcm", u.Contents.OfType<DataContent>().Single().MediaType);
                Assert.Equal(ModelId, u.ModelId);
                Assert.Equal(taskId, u.ResponseId);
                Assert.Null(u.RawRepresentation);
            });

        var close = updates[^1];
        Assert.Equal(TextToSpeechResponseUpdateKind.SessionClose, close.Kind);
        Assert.Equal(ModelId, close.ModelId);
        Assert.Equal(taskId, close.ResponseId);
        Assert.Equivalent(TaskFinished, close.RawRepresentation);
        var usage = Assert.Single(close.Contents.OfType<UsageContent>());
        Assert.Equivalent(new DashScopeWebSocketResponseUsage(34), usage.RawRepresentation);
        Assert.Equal(34, usage.Details.AdditionalCounts![nameof(DashScopeWebSocketResponseUsage.Characters)]);
        Assert.Null(usage.Details.InputTokenCount);
        Assert.Null(usage.Details.OutputTokenCount);
        Assert.Null(usage.Details.TotalTokenCount);
    }

    [Theory]
    [InlineData(new[] { 0x52, 0x49, 0x46, 0x46, 0xFF, 0xFF }, "audio/wav")] // RIFF
    [InlineData(new[] { 0x4F, 0x67, 0x67, 0x53, 0x00, 0x02 }, "audio/opus")] // OggS
    [InlineData(new[] { 0x49, 0x44, 0x33, 0x03, 0x00, 0x00 }, "audio/mpeg")] // ID3
    [InlineData(new[] { 0xFF, 0xFB, 0x90, 0x64, 0x00, 0x00 }, "audio/mpeg")] // an mp3 frame
    [InlineData(new[] { 0xEE, 0xFF, 0xEF, 0xFF, 0x00, 0x00 }, "audio/pcm")]
    public async Task TextToSpeechClient_StreamDefaultFormat_ReadsMediaTypeFromTheAudioAsync(int[] head, string mediaType)
    {
        // Arrange
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        PlayFullFlow(server, frames: [head.Select(b => (byte)b).ToArray()]);
        var client = dashScopeClient.AsTextToSpeechClient(ModelId);

        // Act
        var updates = await client.GetStreamingAudioAsync("hello", new TextToSpeechOptions { VoiceId = Voice }).ToListAsync();

        // Assert
        var content = Assert.Single(updates[0].Contents.OfType<DataContent>());
        Assert.Equal(mediaType, content.MediaType);
        Assert.Equal(head.Select(b => (byte)b).ToArray(), content.Data.ToArray());
    }

    [Fact]
    public async Task TextToSpeechClient_StreamWithTokenUsage_ReportsTokensAndCharactersAsync()
    {
        // Arrange
        var testCase = Snapshots.MicrosoftExtensionsAi.TextToSpeechTokenUsage;
        var (dashScopeClient, server) = await GetDashScopeClientAsync(testCase.RequestModel.Payload.Model!);
        PlayFullFlow(server, events: [testCase.ResponseModel]);
        var client = dashScopeClient.AsTextToSpeechClient(testCase.RequestModel.Payload.Model!);

        // Act
        var updates = await client.GetStreamingAudioAsync("hello", new TextToSpeechOptions { VoiceId = "longanhuan_v3.1" }).ToListAsync();

        // Assert
        var runTask = GetSentMessage<DashScopeWebSocketRequest<SpeechSynthesizerInput, SpeechSynthesizerParameters>>(server, 0);
        runTask.Header.TaskId = testCase.RequestModel.Header.TaskId;
        Assert.Equivalent(testCase.RequestModel, runTask);

        // no audio came, so the stream is the close update only
        var close = Assert.Single(updates);
        Assert.Equal("qwen-audio-3.1-tts-flash", close.ModelId);
        var usage = Assert.Single(close.Contents.OfType<UsageContent>());
        Assert.Equal(18, usage.Details.InputTokenCount);
        Assert.Equal(38, usage.Details.OutputTokenCount);
        Assert.Equal(56, usage.Details.TotalTokenCount);
        Assert.Equal(34, usage.Details.AdditionalCounts![nameof(DashScopeWebSocketResponseUsage.Characters)]);
    }

    [Fact]
    public async Task TextToSpeechClient_StreamWithoutUsage_ClosesWithoutUsageContentAsync()
    {
        // Arrange
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        // the task-finished event of a cancelled synthesis carries no usage
        PlayFullFlow(
            server,
            events:
            [
                new DashScopeWebSocketResponse<SpeechSynthesizerOutput>(
                    new DashScopeWebSocketResponseHeader(TaskId, "task-finished", null, null, new DashScopeWebSocketResponseHeaderAttributes(null)),
                    new DashScopeWebSocketResponsePayload<SpeechSynthesizerOutput>(new SpeechSynthesizerOutput(null), null))
            ]);
        var client = dashScopeClient.AsTextToSpeechClient(ModelId);

        // Act
        var updates = await client.GetStreamingAudioAsync("hello", new TextToSpeechOptions { VoiceId = Voice }).ToListAsync();

        // Assert
        var close = Assert.Single(updates);
        Assert.Equal(TextToSpeechResponseUpdateKind.SessionClose, close.Kind);
        Assert.Empty(close.Contents);
    }

    [Fact]
    public async Task TextToSpeechClient_GetAudio_ReturnsOneDataContentWithUsageAsync()
    {
        // Arrange
        var audio = Snapshots.MicrosoftExtensionsAi.TextToSpeechAudio;
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        PlayFullFlow(server, frames: [audio[..3000], audio[3000..]]);
        var client = dashScopeClient.AsTextToSpeechClient(ModelId);

        // Act
        var response = await client.GetAudioAsync("hello", new TextToSpeechOptions { VoiceId = Voice, AudioFormat = "wav" });

        // Assert
        var taskId = Checkers.GetSentMessage(server, 0)["header"]!["task_id"]!.GetValue<string>();
        var content = Assert.IsType<DataContent>(Assert.Single(response.Contents));
        Assert.Equivalent(audio, content.Data.ToArray());
        Assert.Equal("audio/wav", content.MediaType);
        Assert.Equal(ModelId, response.ModelId);
        Assert.Equal(taskId, response.ResponseId);
        Assert.Equivalent(TaskFinished, response.RawRepresentation);
        Assert.Equal(34, response.Usage!.AdditionalCounts![nameof(DashScopeWebSocketResponseUsage.Characters)]);
    }

    [Fact]
    public async Task TextToSpeechClient_StreamWithModelIdInOptions_UsesModelIdFromOptionsAsync()
    {
        // Arrange
        const string modelId = "cosyvoice-v3-flash";
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        PlayFullFlow(server);
        var client = dashScopeClient.AsTextToSpeechClient(ModelId);

        // Act
        var updates = await client.GetStreamingAudioAsync("hello", new TextToSpeechOptions { VoiceId = Voice, ModelId = modelId }).ToListAsync();

        // Assert
        // the session (and with it the run-task message) is bound to the model it was created with
        _ = dashScopeClient.Received(1).CreateSpeechSynthesizerSocketSessionAsync(modelId, null, Arg.Any<CancellationToken>());
        Assert.All(updates, u => Assert.Equal(modelId, u.ModelId));
    }

    [Fact]
    public async Task TextToSpeechClient_StreamWithoutModelIdInOptions_UsesModelIdFromConstructorAsync()
    {
        // Arrange
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        PlayFullFlow(server);
        var client = dashScopeClient.AsTextToSpeechClient(ModelId);

        // Act
        var updates = await client.GetStreamingAudioAsync("hello", new TextToSpeechOptions { VoiceId = Voice }).ToListAsync();

        // Assert
        _ = dashScopeClient.Received(1).CreateSpeechSynthesizerSocketSessionAsync(ModelId, null, Arg.Any<CancellationToken>());
        Assert.All(updates, u => Assert.Equal(ModelId, u.ModelId));
    }

    [Fact]
    public async Task TextToSpeechClient_StreamLongText_SendsContinueTaskPer20000CharactersAsync()
    {
        // Arrange
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        PlayFullFlow(server, textChunks: 3);
        var client = dashScopeClient.AsTextToSpeechClient(ModelId);
        // a surrogate pair sits across the 20000 characters mark: 19999 + 2 + 20000 + 500 = 40501 characters
        var text = new string('a', 19999) + "\U0001F600" + new string('b', 20000) + new string('c', 500);

        // Act
        _ = await client.GetStreamingAudioAsync(text, new TextToSpeechOptions { VoiceId = Voice }).ToListAsync();

        // Assert
        Assert.Equal(5, server.ServerReceivedMessages.Count); // run-task, 3 x continue-task, finish-task
        var chunks = new[] { 1, 2, 3 }
            .Select(i => Checkers.GetSentMessage(server, i)["payload"]!["input"]!["text"]!.GetValue<string>())
            .ToList();

        // the first message stops before the surrogate pair instead of cutting it in two
        Assert.Equal(new[] { 19999, 20000, 502 }, chunks.Select(c => c.Length).ToArray());
        Assert.Equal(text, string.Concat(chunks));
        Assert.All(chunks, c => Assert.False(char.IsLowSurrogate(c[0])));
    }

    [Fact]
    public async Task TextToSpeechClient_StreamLongTextWithSsml_SendsOneContinueTaskAsync()
    {
        // Arrange
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        PlayFullFlow(server);
        var client = dashScopeClient.AsTextToSpeechClient(ModelId);
        var text = new string('a', 25000);

        // Act
        _ = await client.GetStreamingAudioAsync(
            text,
            new TextToSpeechOptions
            {
                VoiceId = Voice,
                AdditionalProperties = new AdditionalPropertiesDictionary
                {
                    { "raw", new SpeechSynthesizerParameters { EnableSsml = true } }
                }
            }).ToListAsync();

        // Assert
        Assert.Equal(3, server.ServerReceivedMessages.Count);
        Assert.Equal(text, Checkers.GetSentMessage(server, 1)["payload"]!["input"]!["text"]!.GetValue<string>());
    }

    [Fact]
    public async Task TextToSpeechClient_StreamTaskFailed_ThrowsDashScopeExceptionAsync()
    {
        // Arrange
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        PlayFullFlow(server, frames: [Snapshots.MicrosoftExtensionsAi.TextToSpeechAudio[..3000]], events: [TaskFailed]);
        var client = dashScopeClient.AsTextToSpeechClient(ModelId);

        // Act
        var delivered = 0;
        async Task StreamAsync()
        {
            await foreach (var unused in client.GetStreamingAudioAsync("hello", new TextToSpeechOptions { VoiceId = "not-exist-voice" }))
            {
                delivered++;
            }
        }

        // Assert
        // the audio before the failure is delivered, then the failure ends the stream
        var exception = await Assert.ThrowsAsync<DashScopeException>(StreamAsync);
        Assert.Equal(1, delivered);
        Assert.Equal("InvalidParameter", exception.Error!.Code);
        Assert.Equal("[cosyvoice:]Engine return error code: 418", exception.Error.Message);
        Assert.Equal(string.Empty, exception.Error.RequestId);
    }

    [Fact]
    public async Task TextToSpeechClient_StreamConnectionClosedBeforeTaskFinished_ThrowsDashScopeExceptionAsync()
    {
        // Arrange
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        server.Playlist.Enqueue(s => s.WriteServerMessageAsync(ToJson(TaskStarted)));
        server.Playlist.Enqueue(_ => Task.CompletedTask);
        // the server goes away in the middle of the synthesis
        server.Playlist.Enqueue(
            async s =>
            {
                await s.WriteServerMessageAsync(Snapshots.MicrosoftExtensionsAi.TextToSpeechAudio[..3000]);
                await s.WriteServerCloseAsync();
            });
        var client = dashScopeClient.AsTextToSpeechClient(ModelId);

        // Act
        var stream = async () => await client.GetStreamingAudioAsync("hello", new TextToSpeechOptions { VoiceId = Voice }).ToListAsync();

        // Assert
        var exception = await Assert.ThrowsAsync<DashScopeException>(stream);
        Assert.Equal(0, exception.Status);
    }

    [Fact]
    public async Task TextToSpeechClient_StreamCancelled_CancelsAndClosesTheSessionAsync()
    {
        // Arrange
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        // the task never finishes, the client is left with an open synthesis
        server.Playlist.Enqueue(s => s.WriteServerMessageAsync(ToJson(TaskStarted)));
        server.Playlist.Enqueue(_ => Task.CompletedTask);
        server.Playlist.Enqueue(s => s.WriteServerMessageAsync(Snapshots.MicrosoftExtensionsAi.TextToSpeechAudio[..3000]));
        var client = dashScopeClient.AsTextToSpeechClient(ModelId);
        using var cancellation = new CancellationTokenSource();
        var count = 0;

        // Act
        var stream = async () =>
        {
            await foreach (var unused in client.GetStreamingAudioAsync("hello", new TextToSpeechOptions { VoiceId = Voice }, cancellation.Token))
            {
                // the first update is out, the caller has heard enough
                if (++count == 1)
                {
                    await cancellation.CancelAsync();
                }
            }
        };

        // Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(stream);
        Assert.Equal(1, count);

        // the task did not finish, so the socket is not returned to the pool but closed
        Assert.True(server.DisposeCalled);
    }

    [Fact]
    public void TextToSpeechClient_GetService_ReturnsMetadataAndClients()
    {
        // Arrange
        var baseAddress = new Uri("https://dashscope.aliyuncs.com/api/v1/");
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.BaseAddress.Returns(baseAddress);
        var client = dashScopeClient.AsTextToSpeechClient(ModelId);
        ITextToSpeechClient textToSpeechClient = client;

        // Act
        var metadata = textToSpeechClient.GetService<TextToSpeechClientMetadata>();
        var innerClient = textToSpeechClient.GetService<IDashScopeClient>();
        var self = textToSpeechClient.GetService<ITextToSpeechClient>();
        var withKey = textToSpeechClient.GetService(typeof(TextToSpeechClientMetadata), "key");

        // Assert
        Assert.Equal("dashscope", metadata?.ProviderName);
        Assert.Equal(baseAddress, metadata?.ProviderUri);
        Assert.Equal(ModelId, metadata?.DefaultModelId);
        Assert.Same(dashScopeClient, innerClient);
        Assert.Same(client, self);
        Assert.Null(withKey);
    }

    [Fact]
    public async Task TextToSpeechClient_UseOpenTelemetry_ReportsProviderAndModelInActivityAsync()
    {
        // Arrange
        var baseAddress = new Uri("https://dashscope.aliyuncs.com/api/v1/");
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        dashScopeClient.BaseAddress.Returns(baseAddress);
        PlayFullFlow(server, frames: [Snapshots.MicrosoftExtensionsAi.TextToSpeechAudio]);
        ITextToSpeechClient client = dashScopeClient
            .AsTextToSpeechClient(ModelId)
            .AsBuilder()
            .UseOpenTelemetry(sourceName: TelemetrySourceName)
            .Build();
        var activities = new List<Activity>();
        using var listener = new ActivityListener();
        listener.ShouldListenTo = source => source.Name == TelemetrySourceName;
        listener.Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded;
        listener.ActivityStarted = activities.Add;
        ActivitySource.AddActivityListener(listener);

        // Act
        _ = await client.GetStreamingAudioAsync("hello", new TextToSpeechOptions { VoiceId = Voice }).ToListAsync();

        // Assert
        var activity = Assert.Single(activities);
        Assert.Equal($"generate_content {ModelId}", activity.OperationName);
        Assert.Equal("dashscope", activity.GetTagItem("gen_ai.provider.name"));
        Assert.Equal(ModelId, activity.GetTagItem("gen_ai.request.model"));
        Assert.Equal(baseAddress.Host, activity.GetTagItem("server.address"));
        Assert.Equal(baseAddress.Port, (int)activity.GetTagItem("server.port")!);
    }

    /// <summary>
    /// A DashScope client whose speech synthesizer sessions run over a fake socket.
    /// </summary>
    private static async Task<(IDashScopeClient DashScopeClient, FakeClientWebSocket Server)> GetDashScopeClientAsync(
        string modelId = ModelId)
    {
        var (session, server) = await Sut.GetSpeechSynthesizerSessionAsync(modelId);
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient
            .CreateSpeechSynthesizerSocketSessionAsync(Arg.Any<string>(), Arg.Any<DataInspectionOptions?>(), Arg.Any<CancellationToken>())
            .Returns(session);
        return (dashScopeClient, server);
    }

    /// <summary>
    /// Scripts the answers of the fake server to a synthesis: task-started to the run-task, nothing
    /// to the continue-tasks, then the audio frames and the events to the finish-task.
    /// </summary>
    private static void PlayFullFlow(
        FakeClientWebSocket server,
        int textChunks = 1,
        byte[][]? frames = null,
        params DashScopeWebSocketResponse<SpeechSynthesizerOutput>[] events)
    {
        server.Playlist.Enqueue(s => s.WriteServerMessageAsync(ToJson(TaskStarted)));
        for (var i = 0; i < textChunks; i++)
        {
            server.Playlist.Enqueue(_ => Task.CompletedTask);
        }

        server.Playlist.Enqueue(
            async s =>
            {
                foreach (var frame in frames ?? [])
                {
                    await s.WriteServerMessageAsync(frame);
                }

                var answers = events.Length == 0 ? [TaskFinished] : events;
                foreach (var e in answers)
                {
                    await s.WriteServerMessageAsync(ToJson(e));
                }
            });
    }

    private static string ToJson(DashScopeWebSocketResponse<SpeechSynthesizerOutput> message)
        => JsonSerializer.Serialize(message, DashScopeDefaults.SerializationOptions);

    private static T GetSentMessage<T>(FakeClientWebSocket server, int index)
        => Checkers.GetSentMessage(server, index).Deserialize<T>(DashScopeDefaults.SerializationOptions)!;
}
