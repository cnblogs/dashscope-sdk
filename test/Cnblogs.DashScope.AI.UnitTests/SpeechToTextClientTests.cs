using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Tests.Shared.Utils;
using Microsoft.Extensions.AI;
using NSubstitute;

// ReSharper disable AccessToDisposedClosure
namespace Cnblogs.DashScope.AI.UnitTests;

[Collection(nameof(SpeechToTextClientCollection))]
public class SpeechToTextClientTests
{
    /// <summary>
    /// The name of the activity source the telemetry tests listen to. Each test class uses its own,
    /// so the classes running in parallel do not see each other's activities.
    /// </summary>
    private const string TelemetrySourceName = "Cnblogs.DashScope.AI.UnitTests.SpeechToTextClientTests";

    private const string ModelId = "paraformer-realtime-v2";

    /// <summary>
    /// The bytes of audio the session sends in one frame.
    /// </summary>
    private const int ChunkSize = 3200;

    // the events of a paraformer-realtime-v2 session captured from the service
    private const string RecognitionGroup = "speech-recognition";
    private static readonly string TaskStarted = Snapshots.SpeechRecognition.TaskStarted.GetMessageJson();
    private static readonly string SentenceBegin = new SocketMessageSnapshot(RecognitionGroup, "result-generated").GetMessageJson();
    private static readonly string ResultGenerated = Snapshots.SpeechRecognition.ResultGenerated.GetMessageJson();
    private static readonly string TaskFinished = Snapshots.SpeechRecognition.TaskFinished.GetMessageJson();

    [Fact]
    public void DashScopeSpeechToTextClient_NullArguments_ThrowArgumentNullException()
    {
        // Arrange
        var dashScopeClient = Substitute.For<IDashScopeClient>();

        // Act
        var noClient = () => new DashScopeSpeechToTextClient(null!, ModelId);
        var noModel = () => new DashScopeSpeechToTextClient(dashScopeClient, null!);

        // Assert
        Assert.Throws<ArgumentNullException>(noClient);
        Assert.Throws<ArgumentNullException>(noModel);
    }

    [Fact]
    public async Task GetTextAsync_NullAudio_ThrowsArgumentNullExceptionAsync()
    {
        // Arrange
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var client = dashScopeClient.AsSpeechToTextClient(ModelId);

        // Act
        var audio = () => client.GetTextAsync(null!);
        var stream = async () => await client.GetStreamingTextAsync(null!).ToListAsync();

        // Assert
        await Assert.ThrowsAsync<ArgumentNullException>(audio);
        await Assert.ThrowsAsync<ArgumentNullException>(stream);
        _ = dashScopeClient.DidNotReceive().CreateSpeechRecognitionSocketSessionAsync(
            Arg.Any<string>(), Arg.Any<DataInspectionOptions?>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetStreamingTextAsync_WithMappedOptions_SendsEquivalentRunTaskAsync()
    {
        // Arrange
        var testCase = Snapshots.MicrosoftExtensionsAi.SpeechToTextMappedOptions;
        // the session (and with it the run-task message) is bound to the model it was created with
        var (dashScopeClient, server) = await GetDashScopeClientAsync(testCase.RequestModel.Payload.Model!);
        PlayFullFlow(server, ChunkSize, ResultGenerated, TaskFinished);
        var client = dashScopeClient.AsSpeechToTextClient(testCase.RequestModel.Payload.Model!);
        var raw = new SpeechRecognitionParameters { MaxSentenceSilence = 600, PunctuationPredictionEnabled = false };
        var input = testCase.RequestModel.Payload.Input;

        // Act
        _ = await client.GetStreamingTextAsync(
            new MemoryStream(new byte[ChunkSize]),
            new SpeechToTextOptions
            {
                SpeechLanguage = "zh-CN",
                SpeechSampleRate = 8000,
                RawRepresentationFactory = _ => raw,
                AdditionalProperties = new AdditionalPropertiesDictionary { { "input", input } }
            }).ToListAsync();

        // Assert
        var runTask = GetSentMessage<DashScopeWebSocketRequest<SpeechRecognitionInput, SpeechRecognitionParameters>>(server, 0);
        runTask.Header.TaskId = testCase.RequestModel.Header.TaskId;
        Assert.Equivalent(testCase.RequestModel, runTask);

        // the audio follows in one frame, the finish-task ends it
        Assert.Equal(3, server.ServerReceivedMessages.Count);
        Assert.Equal(new byte[ChunkSize], server.ServerReceivedMessages[1].ToArray());
        Assert.Equal("finish-task", Checkers.GetSentMessage(server, 2)["header"]!["action"]!.GetValue<string>());
        Assert.All(
            new[] { 0, 2 },
            i => Assert.Equal(Checkers.GetSentMessage(server, 0)["header"]!["task_id"]!.GetValue<string>(), Checkers.GetSentMessage(server, i)["header"]!["task_id"]!.GetValue<string>()));
    }

    [Theory]
    [InlineData("zh", "zh")]
    [InlineData("en-US", "en")]
    [InlineData("pt_BR", "pt")]
    public async Task GetStreamingTextAsync_WithSpeechLanguage_SendsPrimarySubtagAsLanguageHintAsync(string language, string hint)
    {
        // Arrange
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        PlayFullFlow(server, ChunkSize, TaskFinished);
        var client = dashScopeClient.AsSpeechToTextClient(ModelId);

        // Act
        _ = await client.GetStreamingTextAsync(
            new MemoryStream(new byte[ChunkSize]),
            new SpeechToTextOptions { SpeechLanguage = language }).ToListAsync();

        // Assert
        var runTask = GetSentMessage<DashScopeWebSocketRequest<SpeechRecognitionInput, SpeechRecognitionParameters>>(server, 0);
        Assert.Equal(new List<string> { hint }, runTask.Payload.Parameters!.LanguageHints);
    }

    [Fact]
    public async Task GetStreamingTextAsync_WithoutSpeechLanguage_SendsNoLanguageHintsAsync()
    {
        // Arrange
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        PlayFullFlow(server, ChunkSize, TaskFinished);
        var client = dashScopeClient.AsSpeechToTextClient(ModelId);

        // Act
        _ = await client.GetStreamingTextAsync(new MemoryStream(new byte[ChunkSize])).ToListAsync();

        // Assert
        var parameters = GetSentMessage<DashScopeWebSocketRequest<SpeechRecognitionInput, SpeechRecognitionParameters>>(server, 0)
            .Payload.Parameters!;
        Assert.Null(parameters.LanguageHints);
        Assert.Equal("pcm", parameters.Format);
        Assert.Equal(16000, parameters.SampleRate);
    }

    [Theory]
    [InlineData("zh", "en")]
    [InlineData(null, "en")]
    public async Task GetTextAsync_WithTextLanguageNotSpoken_ThrowsNotSupportedExceptionAsync(string? speechLanguage, string textLanguage)
    {
        // Arrange
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var client = dashScopeClient.AsSpeechToTextClient(ModelId);
        var options = new SpeechToTextOptions { SpeechLanguage = speechLanguage, TextLanguage = textLanguage };

        // Act
        var text = () => client.GetTextAsync(new MemoryStream(new byte[ChunkSize]), options);
        var stream = async () => await client.GetStreamingTextAsync(new MemoryStream(new byte[ChunkSize]), options).ToListAsync();

        // Assert
        await Assert.ThrowsAsync<NotSupportedException>(text);
        await Assert.ThrowsAsync<NotSupportedException>(stream);
        _ = dashScopeClient.DidNotReceive().CreateSpeechRecognitionSocketSessionAsync(
            Arg.Any<string>(), Arg.Any<DataInspectionOptions?>(), Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData("zh", "zh")]
    [InlineData("zh", "zh-CN")]
    [InlineData(null, null)]
    public async Task GetTextAsync_WithTextLanguageSpoken_SendsRunTaskAsync(string? speechLanguage, string? textLanguage)
    {
        // Arrange
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        PlayFullFlow(server, ChunkSize, ResultGenerated, TaskFinished);
        var client = dashScopeClient.AsSpeechToTextClient(ModelId);

        // Act
        _ = await client.GetTextAsync(
            new MemoryStream(new byte[ChunkSize]),
            new SpeechToTextOptions { SpeechLanguage = speechLanguage, TextLanguage = textLanguage });

        // Assert
        Assert.Equal(3, server.ServerReceivedMessages.Count); // run-task, one audio frame, finish-task
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-8000)]
    public async Task GetStreamingTextAsync_WithSampleRateNotPositive_ThrowsArgumentOutOfRangeExceptionAsync(int sampleRate)
    {
        // Arrange
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var client = dashScopeClient.AsSpeechToTextClient(ModelId);

        // Act
        var stream = async () => await client.GetStreamingTextAsync(
            new MemoryStream(new byte[ChunkSize]),
            new SpeechToTextOptions { SpeechSampleRate = sampleRate }).ToListAsync();

        // Assert
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(stream);
        _ = dashScopeClient.DidNotReceive().CreateSpeechRecognitionSocketSessionAsync(
            Arg.Any<string>(), Arg.Any<DataInspectionOptions?>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetStreamingTextAsync_WithRawAdditionalProperty_SendsItWithoutEditingTheInstanceAsync()
    {
        // Arrange
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        PlayFullFlow(server, ChunkSize, TaskFinished);
        var client = dashScopeClient.AsSpeechToTextClient(ModelId);
        var raw = new SpeechRecognitionParameters { VocabularyId = "vocab-id", DisfluencyRemovalEnabled = true };

        // Act
        _ = await client.GetStreamingTextAsync(
            new MemoryStream(new byte[ChunkSize]),
            new SpeechToTextOptions
            {
                SpeechSampleRate = 8000,
                AdditionalProperties = new AdditionalPropertiesDictionary { { "raw", raw } }
            }).ToListAsync();

        // Assert
        var parameters = GetSentMessage<DashScopeWebSocketRequest<SpeechRecognitionInput, SpeechRecognitionParameters>>(server, 0)
            .Payload.Parameters!;
        Assert.Equivalent(
            new SpeechRecognitionParameters { VocabularyId = "vocab-id", DisfluencyRemovalEnabled = true, SampleRate = 8000 },
            parameters);

        // a raw instance may be handed to several requests, nothing of this one may stick to it
        Assert.Equal(16000, raw.SampleRate);
        Assert.Null(raw.LanguageHints);
    }

    public static TheoryData<string, string, int> AudioHeaderData => new()
    {
        { "wav", "wav", 8000 },
        { "wav-list", "wav", 44100 },
        { "mp3-id3", "mp3", 16000 },
        { "mp3-frame", "mp3", 16000 },
        { "ogg", "opus", 16000 },
        { "pcm", "pcm", 16000 }
    };

    [Theory]
    [MemberData(nameof(AudioHeaderData))]
    public async Task GetTextAsync_WithAudioHeader_SendsItsFormatAndSampleRateAsync(string kind, string format, int sampleRate)
    {
        // Arrange
        var audio = CreateAudio(kind);
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        PlayFullFlow(server, audio.Length, ResultGenerated, TaskFinished);
        var client = dashScopeClient.AsSpeechToTextClient(ModelId);

        // Act
        _ = await client.GetTextAsync(new MemoryStream(audio));

        // Assert
        var parameters = GetSentMessage<DashScopeWebSocketRequest<SpeechRecognitionInput, SpeechRecognitionParameters>>(server, 0)
            .Payload.Parameters!;
        Assert.Equal(format, parameters.Format);
        Assert.Equal(sampleRate, parameters.SampleRate);

        // the audio is sent from its first byte, the header included
        Assert.Equal(audio[..ChunkSize], server.ServerReceivedMessages[1].ToArray());
    }

    [Fact]
    public async Task GetTextAsync_WithSampleRateInOptions_KeepsItOverTheWavHeaderAsync()
    {
        // Arrange
        var audio = CreateWav(8000);
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        PlayFullFlow(server, audio.Length, ResultGenerated, TaskFinished);
        var client = dashScopeClient.AsSpeechToTextClient(ModelId);

        // Act
        _ = await client.GetTextAsync(new MemoryStream(audio), new SpeechToTextOptions { SpeechSampleRate = 16000 });

        // Assert
        var parameters = GetSentMessage<DashScopeWebSocketRequest<SpeechRecognitionInput, SpeechRecognitionParameters>>(server, 0)
            .Payload.Parameters!;
        Assert.Equal("wav", parameters.Format);
        Assert.Equal(16000, parameters.SampleRate);
    }

    [Fact]
    public async Task GetTextAsync_WithStreamNotAtItsStart_SendsTheFormatOfTheParametersAsync()
    {
        // Arrange
        var audio = new MemoryStream(CreateWav(8000)) { Position = 4 };
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        PlayFullFlow(server, (int)(audio.Length - 4), ResultGenerated, TaskFinished);
        var client = dashScopeClient.AsSpeechToTextClient(ModelId);

        // Act
        _ = await client.GetTextAsync(audio);

        // Assert
        var parameters = GetSentMessage<DashScopeWebSocketRequest<SpeechRecognitionInput, SpeechRecognitionParameters>>(server, 0)
            .Payload.Parameters!;
        Assert.Equal("pcm", parameters.Format);
        Assert.Equal(16000, parameters.SampleRate);
    }

    [Fact]
    public async Task GetTextAsync_WithStreamThatCannotRewind_SendsTheFormatOfTheParametersAsync()
    {
        // Arrange
        var audio = new NonSeekableStream(CreateWav(8000));
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        PlayFullFlow(server, (int)audio.Length, ResultGenerated, TaskFinished);
        var client = dashScopeClient.AsSpeechToTextClient(ModelId);

        // Act
        _ = await client.GetTextAsync(audio);

        // Assert
        var parameters = GetSentMessage<DashScopeWebSocketRequest<SpeechRecognitionInput, SpeechRecognitionParameters>>(server, 0)
            .Payload.Parameters!;
        Assert.Equal("pcm", parameters.Format);
        Assert.Equal(16000, parameters.SampleRate);
    }

    [Fact]
    public async Task GetStreamingTextAsync_WithIntermediateAndFinalResults_UpdatesThenClosesWithUsageAsync()
    {
        // Arrange
        var audio = new byte[ChunkSize * 2];
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        PlayFullFlow(
            server,
            audio.Length,
            SentenceBegin,
            new SocketMessageSnapshot(RecognitionGroup, "result-generated-2").GetMessageJson(),
            Snapshots.SpeechRecognition.ResultGeneratedIntermediate.GetMessageJson(),
            ResultGenerated,
            TaskFinished);
        var client = dashScopeClient.AsSpeechToTextClient(ModelId);

        // Act
        var updates = await client.GetStreamingTextAsync(new MemoryStream(audio)).ToListAsync();

        // Assert
        var taskId = Checkers.GetSentMessage(server, 0)["header"]!["task_id"]!.GetValue<string>();
        Assert.Equal(4, server.ServerReceivedMessages.Count); // run-task, two audio frames, finish-task
        Assert.Equal(audio[..ChunkSize], server.ServerReceivedMessages[1].ToArray());
        Assert.Equal(audio[ChunkSize..], server.ServerReceivedMessages[2].ToArray());
        Assert.Equal("finish-task", Checkers.GetSentMessage(server, 3)["header"]!["action"]!.GetValue<string>());

        // the event announcing the sentence carries no text, each intermediate and final result is an update
        Assert.Equal(
            new[]
            {
                SpeechToTextResponseUpdateKind.TextUpdating,
                SpeechToTextResponseUpdateKind.TextUpdating,
                SpeechToTextResponseUpdateKind.TextUpdated,
                SpeechToTextResponseUpdateKind.SessionClose
            },
            updates.Select(u => u.Kind));
        Assert.Equal(
            new[] { "博客园", "博客园成立于2004年", "博客源成立于2004年，代码改变世界。" },
            updates[..3].Select(u => u.Text));
        Assert.All(updates, u => Assert.Equal(ModelId, u.ModelId));
        Assert.All(updates, u => Assert.Equal(taskId, u.ResponseId));

        // an intermediate result has no end time yet
        Assert.Equal(TimeSpan.Zero, updates[0].StartTime);
        Assert.Null(updates[0].EndTime);
        var final = updates[2];
        Assert.Equal(TimeSpan.Zero, final.StartTime);
        Assert.Equal(TimeSpan.FromMilliseconds(3580), final.EndTime);
        Assert.Equivalent(Snapshots.SpeechRecognition.ResultGenerated.Message, final.RawRepresentation);

        // the paraformer models are billed by the audio duration, the seconds of the last usage reported
        var close = updates[3];
        Assert.Equivalent(Snapshots.SpeechRecognition.TaskFinished.Message, close.RawRepresentation);
        var usage = Assert.Single(close.Contents.OfType<UsageContent>());
        Assert.Equal(4, usage.Details.AdditionalCounts![nameof(DashScopeWebSocketResponseUsage.Duration)]);
        Assert.Null(usage.Details.InputTokenCount);
        Assert.Null(usage.Details.OutputTokenCount);
        Assert.Null(usage.Details.TotalTokenCount);
        Assert.Equivalent(new DashScopeWebSocketResponseUsage(0, 4), usage.RawRepresentation);
    }

    [Fact]
    public async Task GetStreamingTextAsync_WithTokenUsage_ReportsTokensAndDurationAsync()
    {
        // Arrange
        const string modelId = "qwen-audio-3.1-asr-flash-message";
        var (dashScopeClient, server) = await GetDashScopeClientAsync(modelId);
        // the final result of the qwen-audio-3.1 models reports tokens alongside the duration, the task-finished event no usage
        PlayFullFlow(
            server,
            ChunkSize,
            Snapshots.QwenAsrMessage.ResultGenerated.GetMessageJson(),
            Snapshots.QwenAsrMessage.TaskFinished.GetMessageJson());
        var client = dashScopeClient.AsSpeechToTextClient(modelId);

        // Act
        var updates = await client.GetStreamingTextAsync(new MemoryStream(new byte[ChunkSize])).ToListAsync();

        // Assert
        Assert.Equal(modelId, updates[0].ModelId);
        var close = updates[^1];
        Assert.Equal(SpeechToTextResponseUpdateKind.SessionClose, close.Kind);
        var usage = Assert.Single(close.Contents.OfType<UsageContent>());
        Assert.Equal(70, usage.Details.InputTokenCount);
        Assert.Equal(12, usage.Details.OutputTokenCount);
        Assert.Equal(82, usage.Details.TotalTokenCount);
        Assert.Equal(4, usage.Details.AdditionalCounts![nameof(DashScopeWebSocketResponseUsage.Duration)]);
    }

    [Fact]
    public async Task GetStreamingTextAsync_WithoutUsage_ClosesWithoutUsageContentAsync()
    {
        // Arrange
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        PlayFullFlow(
            server,
            ChunkSize,
            Snapshots.SpeechRecognition.ResultGeneratedIntermediate.GetMessageJson(),
            Snapshots.QwenAsrMessage.TaskFinished.GetMessageJson());
        var client = dashScopeClient.AsSpeechToTextClient(ModelId);

        // Act
        var updates = await client.GetStreamingTextAsync(new MemoryStream(new byte[ChunkSize])).ToListAsync();

        // Assert
        var close = Assert.Single(updates, u => u.Kind == SpeechToTextResponseUpdateKind.SessionClose);
        Assert.Empty(close.Contents);
    }

    [Fact]
    public async Task GetTextAsync_WithIntermediateAndFinalResults_ReturnsFinalSentencesWithUsageAsync()
    {
        // Arrange
        var audio = new MemoryStream(new byte[ChunkSize]);
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        PlayFullFlow(
            server,
            ChunkSize,
            SentenceBegin,
            Snapshots.SpeechRecognition.ResultGeneratedIntermediate.GetMessageJson(),
            ResultGenerated,
            TaskFinished);
        var client = dashScopeClient.AsSpeechToTextClient(ModelId);

        // Act
        var response = await client.GetTextAsync(audio);

        // Assert
        var taskId = Checkers.GetSentMessage(server, 0)["header"]!["task_id"]!.GetValue<string>();
        Assert.Equal(3, server.ServerReceivedMessages.Count); // run-task, one audio frame, finish-task
        Assert.Equal(new byte[ChunkSize], server.ServerReceivedMessages[1].ToArray());

        // the intermediate results may still be revised, only the final result makes up the text
        var content = Assert.IsType<TextContent>(Assert.Single(response.Contents));
        Assert.Equal("博客源成立于2004年，代码改变世界。", content.Text);
        Assert.Equal(TimeSpan.Zero, response.StartTime);
        Assert.Equal(TimeSpan.FromMilliseconds(3580), response.EndTime);
        Assert.Equal(ModelId, response.ModelId);
        Assert.Equal(taskId, response.ResponseId);
        Assert.Equal(4, response.Usage!.AdditionalCounts![nameof(DashScopeWebSocketResponseUsage.Duration)]);
        var messages = Assert.IsType<List<DashScopeWebSocketResponse<SpeechRecognitionOutput>>>(response.RawRepresentation);
        Assert.Equal(
            new[] { "task-started", "result-generated", "result-generated", "result-generated", "task-finished" },
            messages.Select(m => m.Header.Event));

        // the stream belongs to the caller
        Assert.True(audio.CanRead);
    }

    [Fact]
    public async Task GetTextAsync_WithoutUsage_ReturnsNoUsageAsync()
    {
        // Arrange
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        PlayFullFlow(server, ChunkSize, Snapshots.QwenAsrMessage.TaskFinished.GetMessageJson());
        var client = dashScopeClient.AsSpeechToTextClient(ModelId);

        // Act
        var response = await client.GetTextAsync(new MemoryStream(new byte[ChunkSize]));

        // Assert
        Assert.Empty(response.Contents);
        Assert.Null(response.Usage);
        Assert.Null(response.StartTime);
    }

    [Fact]
    public async Task GetStreamingTextAsync_WithModelIdInOptions_UsesModelIdFromOptionsAsync()
    {
        // Arrange
        const string modelId = "qwen-audio-3.1-asr-flash-message";
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        PlayFullFlow(server, ChunkSize, TaskFinished);
        var client = dashScopeClient.AsSpeechToTextClient(ModelId);

        // Act
        var updates = await client.GetStreamingTextAsync(
            new MemoryStream(new byte[ChunkSize]),
            new SpeechToTextOptions { ModelId = modelId }).ToListAsync();

        // Assert
        // the session (and with it the run-task message) is bound to the model it was created with
        _ = dashScopeClient.Received(1).CreateSpeechRecognitionSocketSessionAsync(modelId, null, Arg.Any<CancellationToken>());
        Assert.All(updates, u => Assert.Equal(modelId, u.ModelId));
    }

    [Fact]
    public async Task GetStreamingTextAsync_WithoutModelIdInOptions_UsesModelIdFromConstructorAsync()
    {
        // Arrange
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        PlayFullFlow(server, ChunkSize, TaskFinished);
        var client = dashScopeClient.AsSpeechToTextClient(ModelId);

        // Act
        var updates = await client.GetStreamingTextAsync(new MemoryStream(new byte[ChunkSize])).ToListAsync();

        // Assert
        _ = dashScopeClient.Received(1).CreateSpeechRecognitionSocketSessionAsync(ModelId, null, Arg.Any<CancellationToken>());
        Assert.All(updates, u => Assert.Equal(ModelId, u.ModelId));
    }

    [Fact]
    public async Task GetStreamingTextAsync_WithAudioStillFlowing_YieldsTheResultBeforeTheTaskIsFinishedAsync()
    {
        // Arrange
        var source = new PausingStream(new byte[ChunkSize * 2]);
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        // the result of the first frame comes while the source holds the rest of the audio back
        server.Playlist.Enqueue(s => s.WriteServerMessageAsync(TaskStarted));
        server.Playlist.Enqueue(s => s.WriteServerMessageAsync(ResultGenerated));
        server.Playlist.Enqueue(_ => Task.CompletedTask);
        server.Playlist.Enqueue(s => s.WriteServerMessageAsync(TaskFinished));
        var client = dashScopeClient.AsSpeechToTextClient(ModelId);

        // Act
        var updates = client.GetStreamingTextAsync(source).GetAsyncEnumerator();
        Assert.True(await updates.MoveNextAsync());
        var delivered = updates.Current;
        await WaitUtils.UntilAsync(() => source.Waiting);
        var sentWhileWaiting = server.ServerReceivedMessages.Count;
        source.Open();
        Assert.True(await updates.MoveNextAsync());
        var close = updates.Current;
        Assert.False(await updates.MoveNextAsync());
        await updates.DisposeAsync();

        // Assert
        // a live source blocks in its reads: the sentences must not wait for the audio to be over
        Assert.Equal(SpeechToTextResponseUpdateKind.TextUpdated, delivered.Kind);
        Assert.Equal("博客源成立于2004年，代码改变世界。", delivered.Text);
        Assert.Equal(2, sentWhileWaiting); // run-task and one frame, no finish-task
        Assert.Equal(SpeechToTextResponseUpdateKind.SessionClose, close.Kind);
        Assert.Equal(4, server.ServerReceivedMessages.Count); // run-task, two audio frames, finish-task
    }

    [Fact]
    public async Task GetStreamingTextAsync_WithAudioSourceFailing_ThrowsItsErrorWithoutWaitingForMessagesAsync()
    {
        // Arrange
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        // nothing follows the first frame, the task never finishes
        server.Playlist.Enqueue(s => s.WriteServerMessageAsync(TaskStarted));
        server.Playlist.Enqueue(_ => Task.CompletedTask);
        var client = dashScopeClient.AsSpeechToTextClient(ModelId);

        // Act
        var stream = async () => await client.GetStreamingTextAsync(new BrokenStream(new byte[ChunkSize * 2])).ToListAsync();

        // Assert
        var exception = await Assert.ThrowsAsync<IOException>(stream);
        Assert.Equal("The audio source went away.", exception.Message);

        // the task did not finish, so the socket is not returned to the pool but closed
        Assert.True(server.DisposeCalled);
    }

    [Fact]
    public async Task GetStreamingTextAsync_WithTaskFailed_ThrowsDashScopeExceptionAsync()
    {
        // Arrange
        var source = new PausingStream(new byte[ChunkSize * 2]);
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        server.Playlist.Enqueue(s => s.WriteServerMessageAsync(TaskStarted));
        server.Playlist.Enqueue(s => s.WriteServerMessageAsync(Snapshots.SpeechRecognitionInvalid.TaskFailed.GetMessageJson()));
        var client = dashScopeClient.AsSpeechToTextClient(ModelId);

        // Act
        var stream = async () => await client.GetStreamingTextAsync(source).ToListAsync();

        // Assert
        var exception = await Assert.ThrowsAsync<DashScopeException>(stream);
        Assert.Equal("UNSUPPORTED_FORMAT", exception.Error!.Code);
        Assert.Equal("UNSUPPORTED_FORMAT", exception.Error.Message);
        Assert.Equal(string.Empty, exception.Error.RequestId);
        Assert.True(server.DisposeCalled);
    }

    [Fact]
    public async Task GetStreamingTextAsync_WithConnectionClosedBeforeTaskFinished_ThrowsDashScopeExceptionAsync()
    {
        // Arrange
        var source = new PausingStream(new byte[ChunkSize * 2]);
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        // the server answers a result, then goes away without finishing the task
        server.Playlist.Enqueue(s => s.WriteServerMessageAsync(TaskStarted));
        server.Playlist.Enqueue(
            async s =>
            {
                await s.WriteServerMessageAsync(ResultGenerated);
                await s.WriteServerCloseAsync();
            });
        var client = dashScopeClient.AsSpeechToTextClient(ModelId);

        // Act
        var delivered = 0;
        async Task StreamAsync()
        {
            await foreach (var unused in client.GetStreamingTextAsync(source))
            {
                delivered++;
            }
        }

        // Assert
        // the result before the failure is delivered, then the failure ends the stream
        var exception = await Assert.ThrowsAsync<DashScopeException>(StreamAsync);
        Assert.Equal(1, delivered);
        Assert.Equal(0, exception.Status);
    }

    [Fact]
    public async Task GetStreamingTextAsync_WithCancellation_ThrowsAndClosesTheSessionAsync()
    {
        // Arrange
        var source = new PausingStream(new byte[ChunkSize * 2]);
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        // the result of the first frame comes, then the source holds the rest of the audio back
        server.Playlist.Enqueue(s => s.WriteServerMessageAsync(TaskStarted));
        server.Playlist.Enqueue(
            s => s.WriteServerMessageAsync(Snapshots.SpeechRecognition.ResultGeneratedIntermediate.GetMessageJson()));
        var client = dashScopeClient.AsSpeechToTextClient(ModelId);
        using var cancellation = new CancellationTokenSource();
        var updates = client.GetStreamingTextAsync(source, cancellationToken: cancellation.Token).GetAsyncEnumerator();

        // Act
        Assert.True(await updates.MoveNextAsync());
        var delivered = updates.Current;
        await WaitUtils.UntilAsync(() => source.Waiting);
        await cancellation.CancelAsync();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => updates.MoveNextAsync().AsTask());
        await updates.DisposeAsync();

        // Assert
        Assert.Equal(SpeechToTextResponseUpdateKind.TextUpdating, delivered.Kind);

        // the task did not finish, so the socket is not returned to the pool but closed
        Assert.True(source.Cancelled);
        Assert.True(server.DisposeCalled);
    }

    [Fact]
    public async Task GetStreamingTextAsync_WithCallerLeavingEarly_StopsTheAudioAndClosesTheSessionAsync()
    {
        // Arrange
        var source = new PausingStream(new byte[ChunkSize * 2]);
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        server.Playlist.Enqueue(s => s.WriteServerMessageAsync(TaskStarted));
        server.Playlist.Enqueue(
            s => s.WriteServerMessageAsync(Snapshots.SpeechRecognition.ResultGeneratedIntermediate.GetMessageJson()));
        var client = dashScopeClient.AsSpeechToTextClient(ModelId);
        var updates = client.GetStreamingTextAsync(source).GetAsyncEnumerator();
        Assert.True(await updates.MoveNextAsync());
        await WaitUtils.UntilAsync(() => source.Waiting);

        // Act
        // the caller has heard enough
        await updates.DisposeAsync();

        // Assert
        Assert.True(source.Cancelled);
        Assert.Equal(2, server.ServerReceivedMessages.Count); // run-task and one frame, no finish-task
        Assert.True(server.DisposeCalled);
    }

    [Fact]
    public void GetService_ReturnsMetadataAndClients()
    {
        // Arrange
        var baseAddress = new Uri("https://dashscope.aliyuncs.com/api/v1/");
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.BaseAddress.Returns(baseAddress);
        var client = dashScopeClient.AsSpeechToTextClient(ModelId);
        ISpeechToTextClient speechToTextClient = client;

        // Act
        var metadata = speechToTextClient.GetService<SpeechToTextClientMetadata>();
        var innerClient = speechToTextClient.GetService<IDashScopeClient>();
        var self = speechToTextClient.GetService<ISpeechToTextClient>();
        var withKey = speechToTextClient.GetService(typeof(SpeechToTextClientMetadata), "key");

        // Assert
        Assert.Equal("dashscope", metadata?.ProviderName);
        Assert.Equal(baseAddress, metadata?.ProviderUri);
        Assert.Equal(ModelId, metadata?.DefaultModelId);
        Assert.Same(dashScopeClient, innerClient);
        Assert.Same(client, self);
        Assert.Null(withKey);
    }

    [Fact]
    public async Task UseOpenTelemetry_ReportsProviderAndModelInActivityAsync()
    {
        // Arrange
        var baseAddress = new Uri("https://dashscope.aliyuncs.com/api/v1/");
        var (dashScopeClient, server) = await GetDashScopeClientAsync();
        dashScopeClient.BaseAddress.Returns(baseAddress);
        PlayFullFlow(server, ChunkSize, ResultGenerated, TaskFinished);
        ISpeechToTextClient client = dashScopeClient
            .AsSpeechToTextClient(ModelId)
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
        _ = await client.GetStreamingTextAsync(new MemoryStream(new byte[ChunkSize])).ToListAsync();

        // Assert
        var activity = Assert.Single(activities);
        Assert.Equal($"generate_content {ModelId}", activity.OperationName);
        Assert.Equal("dashscope", activity.GetTagItem("gen_ai.provider.name"));
        Assert.Equal(ModelId, activity.GetTagItem("gen_ai.request.model"));
        Assert.Equal(baseAddress.Host, activity.GetTagItem("server.address"));
        Assert.Equal(baseAddress.Port, (int)activity.GetTagItem("server.port")!);
    }

    /// <summary>
    /// A DashScope client whose speech recognition sessions run over a fake socket.
    /// </summary>
    private static async Task<(IDashScopeClient DashScopeClient, FakeClientWebSocket Server)> GetDashScopeClientAsync(
        string modelId = ModelId)
    {
        var (session, server) = await Sut.GetSpeechRecognitionSessionAsync(modelId);
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient
            .CreateSpeechRecognitionSocketSessionAsync(Arg.Any<string>(), Arg.Any<DataInspectionOptions?>(), Arg.Any<CancellationToken>())
            .Returns(session);
        return (dashScopeClient, server);
    }

    /// <summary>
    /// Scripts the answers of the fake server to a task over an audio of the given length:
    /// task-started to the run-task, nothing to the audio frames, then the events to the finish-task.
    /// </summary>
    private static void PlayFullFlow(FakeClientWebSocket server, int audioLength, params string[] events)
    {
        server.Playlist.Enqueue(s => s.WriteServerMessageAsync(TaskStarted));
        var frames = (int)Math.Ceiling(audioLength / (double)ChunkSize);
        for (var i = 0; i < frames; i++)
        {
            server.Playlist.Enqueue(_ => Task.CompletedTask);
        }

        server.Playlist.Enqueue(
            async s =>
            {
                foreach (var e in events)
                {
                    await s.WriteServerMessageAsync(e);
                }
            });
    }

    private static T GetSentMessage<T>(FakeClientWebSocket server, int index)
        => Checkers.GetSentMessage(server, index).Deserialize<T>(DashScopeDefaults.SerializationOptions)!;

    /// <summary>
    /// An audio of the given kind, long enough for one frame plus the header of its container.
    /// </summary>
    private static byte[] CreateAudio(string kind)
    {
        switch (kind)
        {
            case "wav":
                return CreateWav(8000);
            case "wav-list":
                return CreateWav(44100, withListChunk: true);
            case "mp3-id3":
                return Join([0x49, 0x44, 0x33, 0x03, 0, 0, 0, 0, 0, 0]);
            case "mp3-frame":
                return Join([0xFF, 0xFB, 0x90, 0x64]);
            case "ogg":
                return Join("OggS"u8.ToArray());
            default:
                return new byte[ChunkSize + 12];
        }
    }

    /// <summary>
    /// A pcm wav file with one frame of silence, optionally with a metadata chunk ahead of its format chunk.
    /// </summary>
    private static byte[] CreateWav(int sampleRate, bool withListChunk = false)
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true);
        writer.Write("RIFF"u8);
        writer.Write(0);
        writer.Write("WAVE"u8);
        if (withListChunk)
        {
            writer.Write("LIST"u8);
            writer.Write(10);
            writer.Write("INFOISFT"u8);
            writer.Write((short)0);
        }

        writer.Write("fmt "u8);
        writer.Write(16);
        writer.Write((short)1); // pcm
        writer.Write((short)1); // mono
        writer.Write(sampleRate);
        writer.Write(sampleRate * 2); // byte rate
        writer.Write((short)2); // block align
        writer.Write((short)16); // bits per sample
        writer.Write("data"u8);
        writer.Write(ChunkSize);
        writer.Write(new byte[ChunkSize]);
        return stream.ToArray();
    }

    private static byte[] Join(byte[] head)
    {
        var bytes = new byte[ChunkSize + 12];
        head.CopyTo(bytes, 0);
        return bytes;
    }

    /// <summary>
    /// An audio source that cannot rewind, the way a live one cannot.
    /// </summary>
    private class NonSeekableStream : Stream
    {
        private readonly byte[] _audio;
        private int _position;

        public NonSeekableStream(byte[] audio)
        {
            _audio = audio;
        }

        public override bool CanRead => true;

        public override bool CanSeek => false;

        public override bool CanWrite => false;

        public override long Length => _audio.Length;

        public override long Position
        {
            get => _position;
            set => throw new NotSupportedException();
        }

        public override void Flush()
        {
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            var read = Math.Min(count, _audio.Length - _position);
            Array.Copy(_audio, _position, buffer, offset, read);
            _position += read;
            return read;
        }

        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            var read = Math.Min(buffer.Length, _audio.Length - _position);
            _audio.AsMemory(_position, read).CopyTo(buffer);
            _position += read;
            return ValueTask.FromResult(read);
        }

        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }

    /// <summary>
    /// An audio source that delivers its first frame, then waits to be opened before the rest,
    /// the way a live source waits for the audio to come.
    /// </summary>
    private sealed class PausingStream : NonSeekableStream
    {
        private readonly TaskCompletionSource _opened = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public PausingStream(byte[] audio)
            : base(audio)
        {
        }

        public bool Waiting { get; private set; }

        public bool Cancelled { get; private set; }

        public void Open() => _opened.TrySetResult();

        public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            if (Position > 0 && Position < Length)
            {
                Waiting = true;
                try
                {
                    await _opened.Task.WaitAsync(cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    Cancelled = true;
                    throw;
                }
            }

            return await base.ReadAsync(buffer, cancellationToken);
        }
    }

    /// <summary>
    /// An audio source that goes away after its first frame.
    /// </summary>
    private sealed class BrokenStream : NonSeekableStream
    {
        public BrokenStream(byte[] audio)
            : base(audio)
        {
        }

        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            if (Position > 0)
            {
                throw new IOException("The audio source went away.");
            }

            return base.ReadAsync(buffer, cancellationToken);
        }
    }
}
