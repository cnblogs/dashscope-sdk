using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json;
using Cnblogs.DashScope.AI.Internals;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Tests.Shared.Utils;
using Microsoft.Extensions.AI;
using NSubstitute;
using NSubstitute.Extensions;

namespace Cnblogs.DashScope.AI.UnitTests;

public class ChatClientTests
{
    [Fact]
    public async Task ChatClient_TextCompletionRaw_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.TextGeneration.MessageFormat.ConversationMessageWithDocUrlsIncremental;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetTextCompletionStreamAsync(
                Arg.Any<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(AsyncEnumerable.Repeat(testCase.ResponseModel, 1));
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);

        // Act
        var response = client.GetStreamingResponseAsync(
            testCase.RequestModel.Input.Messages!.Select(m => new ChatMessage { RawRepresentation = m }),
            new ChatOptions
            {
                AdditionalProperties = new AdditionalPropertiesDictionary
                {
                    { "raw", testCase.RequestModel.Parameters }
                }
            });
        var responseText = new StringBuilder();
        await foreach (var chatResponseUpdate in response)
        {
            responseText.Append(chatResponseUpdate.Text);
        }

        // Assert
        _ = dashScopeClient.Received().GetTextCompletionStreamAsync(
            Arg.Is<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(m
                => m.IsEquivalent(testCase.RequestModel)),
            Arg.Any<CancellationToken>());
        Assert.Equal(testCase.ResponseModel.Output.Choices![0].Message.Content, responseText.ToString());
    }

    [Fact]
    public async Task ChatClient_TextCompletionWithRawRepresentation_DoesNotDuplicateMessage_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.MicrosoftExtensionsAi.SingleChatClientMessage;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var actualRequests = new List<ModelRequest<TextGenerationInput, ITextGenerationParameters>>();
        dashScopeClient.Configure()
            .GetTextCompletionAsync(
                Arg.Do<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(actualRequests.Add),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(testCase.ResponseModel));
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);
        var rawMessage = TextChatMessage.User("你好");
        var message = new ChatMessage(ChatRole.User, "你好") { RawRepresentation = rawMessage };

        // Act
        await client.GetResponseAsync([message]);

        // Assert
        var sentMessages = Assert.Single(actualRequests).Input.Messages!;
        Assert.Same(rawMessage, Assert.Single(sentMessages));
    }

    [Fact]
    public async Task ChatClient_TextCompletion_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.MicrosoftExtensionsAi.SingleChatClientMessage;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetTextCompletionAsync(
                Arg.Any<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(testCase.ResponseModel));
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);
        var content = testCase.RequestModel.Input.Messages!.First().Content;
        var parameter = testCase.RequestModel.Parameters;

        // Act
        var response = await client.GetResponseAsync(
            content,
            new ChatOptions
            {
                FrequencyPenalty = parameter?.RepetitionPenalty,
                PresencePenalty = parameter?.PresencePenalty,
                ModelId = testCase.RequestModel.Model,
                MaxOutputTokens = parameter?.MaxTokens,
                Seed = (long?)parameter?.Seed,
                Temperature = parameter?.Temperature,
                TopK = parameter?.TopK,
                TopP = parameter?.TopP,
                ToolMode = ChatToolMode.Auto
            });

        // Assert
        _ = dashScopeClient.Received().GetTextCompletionAsync(
            Arg.Is<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(m
                => m.IsEquivalent(testCase.RequestModel)),
            Arg.Any<CancellationToken>());
        Assert.Equal(testCase.ResponseModel.Output.Choices![0].Message.Content, response.Messages[0].Text);
    }

    [Fact]
    public async Task ChatClient_TextCompletionWithReasoningContent_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.TextGeneration.MessageFormat.SingleMessageReasoningEffort;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var actualRequests = new List<ModelRequest<TextGenerationInput, ITextGenerationParameters>>();
        dashScopeClient.Configure()
            .GetTextCompletionAsync(
                Arg.Do<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(actualRequests.Add),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(testCase.ResponseModel));
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);
        var content = testCase.RequestModel.Input.Messages!.First().Content;

        // Act
        var response = await client.GetResponseAsync(
            content,
            new ChatOptions
            {
                AdditionalProperties = new AdditionalPropertiesDictionary
                {
                    { "raw", testCase.RequestModel.Parameters }
                }
            });

        // Assert
        // the raw parameters go out as they are, in the message format the response is read in
        var request = Assert.Single(actualRequests);
        Assert.Equal(testCase.RequestModel.Model, request.Model);
        Assert.True(request.Input.IsEquivalent(testCase.RequestModel.Input));
        var parameters = Assert.IsType<TextGenerationParameters>(request.Parameters);
        Assert.NotSame(testCase.RequestModel.Parameters, parameters);
        Assert.Equal("message", parameters.ResultFormat);
        parameters.ResultFormat = null;
        Assert.True(parameters.IsEquivalent(testCase.RequestModel.Parameters));
        var message = testCase.ResponseModel.Output.Choices![0].Message;
        Assert.Collection(
            response.Messages[0].Contents,
            c => Assert.Equal(message.ReasoningContent, Assert.IsType<TextReasoningContent>(c).Text),
            c => Assert.Equal(message.Content, Assert.IsType<TextContent>(c).Text));
    }

    [Fact]
    public async Task ChatClient_TextCompletionWithReasoningOnlyContent_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.TextGeneration.MessageFormat.SingleMessageReasoning;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var actualRequests = new List<ModelRequest<TextGenerationInput, ITextGenerationParameters>>();
        dashScopeClient.Configure()
            .GetTextCompletionAsync(
                Arg.Do<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(actualRequests.Add),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(testCase.ResponseModel));
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);
        var content = testCase.RequestModel.Input.Messages!.First().Content;

        // Act
        var response = await client.GetResponseAsync(
            content,
            new ChatOptions
            {
                AdditionalProperties = new AdditionalPropertiesDictionary
                {
                    { "raw", testCase.RequestModel.Parameters }
                }
            });

        // Assert
        // the raw parameters go out as they are, in the message format the response is read in
        var request = Assert.Single(actualRequests);
        Assert.Equal(testCase.RequestModel.Model, request.Model);
        Assert.True(request.Input.IsEquivalent(testCase.RequestModel.Input));
        var parameters = Assert.IsType<TextGenerationParameters>(request.Parameters);
        Assert.NotSame(testCase.RequestModel.Parameters, parameters);
        Assert.Equal("message", parameters.ResultFormat);
        parameters.ResultFormat = null;
        Assert.True(parameters.IsEquivalent(testCase.RequestModel.Parameters));
        var reasoning = Assert.IsType<TextReasoningContent>(Assert.Single(response.Messages[0].Contents));
        Assert.Equal(testCase.ResponseModel.Output.Choices![0].Message.ReasoningContent, reasoning.Text);
        Assert.Equal(string.Empty, response.Messages[0].Text);
    }

    [Fact]
    public async Task ChatClient_MultimodalThinkingSummary_CiphertextRoundTripsWithTheSummaryAsync()
    {
        // Arrange
        // the real stream of the first turn and the real request of the second one: the answer of the
        // first turn goes back into the history and has to reach the service as captured
        var firstTurn = Snapshots.MultimodalGeneration.ThinkingDisplaySse;
        var secondTurn = Snapshots.MultimodalGeneration.ThinkingDisplayMultiTurnNoSse;
        var firstStream = (await firstTurn.ReadStreamFramesAsync()).ToAsyncEnumerable();
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetMultimodalGenerationStreamAsync(
                Arg.Any<ModelRequest<MultimodalInput, IMultimodalParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(firstStream);
        dashScopeClient.Configure()
            .GetMultimodalGenerationAsync(
                Arg.Any<ModelRequest<MultimodalInput, IMultimodalParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(secondTurn.ResponseModel));
        var client = dashScopeClient.AsChatClient(firstTurn.RequestModel.Model);
        var options = new ChatOptions
        {
            RawRepresentationFactory = _ => new MultimodalParameters
            {
                EnableThinking = true, ThinkingDisplay = "summarized", IncrementalOutput = false
            }
        };

        // Act
        var first = await client.GetStreamingResponseAsync(
            [new ChatMessage(ChatRole.User, "请计算 17×23。")],
            options).ToChatResponseAsync();
        // the caller keeps the whole answer in the history, the reasoning content included
        var history = new List<ChatMessage> { new(ChatRole.User, "请计算 17×23。") };
        history.AddRange(first.Messages);
        history.Add(new ChatMessage(ChatRole.User, "再加 9。"));
        var second = await client.GetResponseAsync(history, options);

        // Assert
        _ = dashScopeClient.Received().GetMultimodalGenerationStreamAsync(
            Arg.Is<ModelRequest<MultimodalInput, IMultimodalParameters>>(m => m.IsEquivalent(firstTurn.RequestModel)),
            Arg.Any<CancellationToken>());
        // the summary streamed as reasoning deltas and the ciphertext came in a frame of its own:
        // coalesced they are one reasoning content, the message is the one the non-streaming answer gives
        var expected = firstTurn.ResponseModel.Output.Choices[0].Message;
        var reasoning = Assert.IsType<TextReasoningContent>(first.Messages[0].Contents[0]);
        Assert.Equal(expected.ReasoningContent, reasoning.Text);
        Assert.Equal(expected.EncryptedContent, reasoning.ProtectedData);
        Assert.Equal(expected.Content[0].Text, first.Messages[0].Text);
        Assert.Equal(2, first.Messages[0].Contents.Count);
        // the second request is the captured one: the summary and the ciphertext go back with the assistant message
        _ = dashScopeClient.Received().GetMultimodalGenerationAsync(
            Arg.Is<ModelRequest<MultimodalInput, IMultimodalParameters>>(m => m.IsEquivalent(secondTurn.RequestModel)),
            Arg.Any<CancellationToken>());
        var secondReasoning = Assert.IsType<TextReasoningContent>(second.Messages[0].Contents[0]);
        Assert.Equal(secondTurn.ResponseModel.Output.Choices[0].Message.ReasoningContent, secondReasoning.Text);
        Assert.Equal(secondTurn.ResponseModel.Output.Choices[0].Message.EncryptedContent, secondReasoning.ProtectedData);
    }

    [Fact]
    public async Task ChatClient_TextCompletion_ReasoningOfTheHistoryIsSentBackAsync()
    {
        // Arrange
        // the second turn was captured with the reasoning of the first one in its history, the answer
        // of the first turn is that assistant message
        var secondTurn = Snapshots.TextGeneration.MessageFormat.SingleMessagePreserveThinkingIncremental;
        var firstAnswer = new ModelResponse<TextGenerationOutput, TextGenerationTokenUsage>
        {
            Output = new TextGenerationOutput
            {
                Choices =
                    [new() { FinishReason = "stop", Message = secondTurn.RequestModel.Input.Messages!.ElementAt(1) }]
            }
        };
        var secondStream = (await secondTurn.ReadStreamFramesAsync()).ToAsyncEnumerable();
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetTextCompletionStreamAsync(
                Arg.Any<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(AsyncEnumerable.Repeat(firstAnswer, 1), secondStream);
        var client = dashScopeClient.AsChatClient(secondTurn.RequestModel.Model);
        // qwen3.7-max reads the reasoning of the history only when asked to
        var options = new ChatOptions
        {
            RawRepresentationFactory = _ => new TextGenerationParameters { EnableThinking = true, PreserveThinking = true }
        };

        // Act
        var first = await client.GetStreamingResponseAsync(
            [new ChatMessage(ChatRole.User, "请问 1+1 是多少？")],
            options).ToChatResponseAsync();
        var history = new List<ChatMessage> { new(ChatRole.User, "请问 1+1 是多少？") };
        history.AddRange(first.Messages);
        history.Add(new ChatMessage(ChatRole.User, "那再加上 3 呢？"));
        var text = new StringBuilder();
        await foreach (var update in client.GetStreamingResponseAsync(history, options))
        {
            text.Append(update.Text);
        }

        // Assert
        // the reasoning of the answer is a reasoning content of the message
        var answer = secondTurn.RequestModel.Input.Messages!.ElementAt(1);
        var reasoning = Assert.IsType<TextReasoningContent>(first.Messages[0].Contents[0]);
        Assert.Equal(answer.ReasoningContent, reasoning.Text);
        Assert.Null(reasoning.ProtectedData);
        Assert.Equal(answer.Content.Text, first.Messages[0].Text);
        // and it goes back as the reasoning of the assistant message: the request is the captured one
        _ = dashScopeClient.Received().GetTextCompletionStreamAsync(
            Arg.Is<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(m => m.IsEquivalent(secondTurn.RequestModel)),
            Arg.Any<CancellationToken>());
        Assert.Equal(secondTurn.ResponseModel.Output.Choices![0].Message.Content, text.ToString());
    }

    [Theory]
    [InlineData("qwen4-max", ReasoningOutput.Summary, "summarized")]
    [InlineData("qwen4-max", ReasoningOutput.Full, null)]
    [InlineData("qwen4-max", ReasoningOutput.None, null)]
    [InlineData("qwen4-max", null, null)]
    [InlineData("qwen3.8-flash", ReasoningOutput.Summary, null)]
    [InlineData("kimi-k3.1-pro", ReasoningOutput.Summary, null)]
    [InlineData("qwen3.7-max", ReasoningOutput.Summary, null)]
    public async Task ChatClient_ReasoningOutput_IsSentAsThinkingDisplayToTheSummarizingModelsOnlyAsync(
        string model,
        ReasoningOutput? output,
        string? expected)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient(model);

        // Act
        await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "你好")],
            new ChatOptions { Reasoning = new ReasoningOptions { Output = output } });

        // Assert
        // only a summary is asked for, and only from the models that summarize: full is the default of
        // the service, none has no counterpart, and kimi-k3.1-pro refuses the parameter
        var parameters = textRequests.Select(r => (IThinkingParameter)r.Parameters!)
            .Concat(multimodalRequests.Select(r => (IThinkingParameter)r.Parameters!))
            .Single();
        Assert.Equal(expected, parameters.ThinkingDisplay);
        Assert.Null(parameters.EnableThinking);
        Assert.Null(parameters.ReasoningEffort);
    }

    [Fact]
    public async Task ChatClient_RawThinkingDisplay_WinsOverTheReasoningOutputAsync()
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out _, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient("qwen4-max");
        var raw = new MultimodalParameters { ThinkingDisplay = "full" };

        // Act
        await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "你好")],
            new ChatOptions
            {
                Reasoning = new ReasoningOptions { Output = ReasoningOutput.Summary },
                RawRepresentationFactory = _ => raw
            });

        // Assert
        // the options fill the members the raw parameters leave unset, this one is set
        var parameters = Assert.IsType<MultimodalParameters>(Assert.Single(multimodalRequests).Parameters);
        Assert.Equal("full", parameters.ThinkingDisplay);
        Assert.Null(raw.EnableThinking);
    }

    [Theory]
    [InlineData("qwen3.8-flash", ReasoningEffort.Low, "low")]
    [InlineData("qwen3.8-flash", ReasoningEffort.Medium, "medium")]
    [InlineData("qwen3.8-flash", ReasoningEffort.High, "high")]
    [InlineData("qwen3.8-flash", ReasoningEffort.ExtraHigh, "xhigh")]
    [InlineData("qwen4-max", ReasoningEffort.Medium, "medium")]
    [InlineData("qwen4-max", ReasoningEffort.ExtraHigh, "xhigh")]
    // the models that ignore the parameter and the unknown ones get the names of the efforts
    [InlineData("qwen3.7-max", ReasoningEffort.ExtraHigh, "xhigh")]
    [InlineData("qwen-plus", ReasoningEffort.Medium, "medium")]
    [InlineData("qwen9-max", ReasoningEffort.ExtraHigh, "xhigh")]
    // glm-5.3 refuses medium and xhigh, its levels are low, high and max
    [InlineData("glm-5.3", ReasoningEffort.Low, "low")]
    [InlineData("glm-5.3", ReasoningEffort.Medium, "high")]
    [InlineData("glm-5.3", ReasoningEffort.High, "high")]
    [InlineData("glm-5.3", ReasoningEffort.ExtraHigh, "max")]
    [InlineData("glm-5.2", ReasoningEffort.Medium, "high")]
    [InlineData("glm-5.2", ReasoningEffort.ExtraHigh, "max")]
    [InlineData("ZHIPU/GLM-5.3", ReasoningEffort.ExtraHigh, "max")]
    // deepseek-v4-flash-0731 reads xhigh as high, one level below its max
    [InlineData("deepseek-v4-pro-0813", ReasoningEffort.Low, "low")]
    [InlineData("deepseek-v4-pro-0813", ReasoningEffort.Medium, "high")]
    [InlineData("deepseek-v4-pro-0813", ReasoningEffort.High, "high")]
    [InlineData("deepseek-v4-pro-0813", ReasoningEffort.ExtraHigh, "max")]
    // deepseek-v4-pro has no low and reads high for it
    [InlineData("deepseek-v4-pro", ReasoningEffort.Low, "low")]
    [InlineData("deepseek-v4-pro", ReasoningEffort.ExtraHigh, "max")]
    [InlineData("deepseek-v4.1-flash", ReasoningEffort.ExtraHigh, "max")]
    // kimi-k3.1-pro has a medium level of its own and reads xhigh as its default, max
    [InlineData("kimi-k3.1-pro", ReasoningEffort.Low, "low")]
    [InlineData("kimi-k3.1-pro", ReasoningEffort.Medium, "medium")]
    [InlineData("kimi-k3.1-pro", ReasoningEffort.High, "high")]
    [InlineData("kimi-k3.1-pro", ReasoningEffort.ExtraHigh, "max")]
    [InlineData("kimi-k3", ReasoningEffort.ExtraHigh, "max")]
    [InlineData("MiniMax-M2.5", ReasoningEffort.Medium, "medium")]
    [InlineData("MiniMax-M2.5", ReasoningEffort.High, "high")]
    [InlineData("MiniMax-M2.5", ReasoningEffort.ExtraHigh, "max")]
    public async Task ChatClient_ReasoningEffort_IsSentInTheVocabularyOfTheModelAsync(
        string model,
        ReasoningEffort effort,
        string expected)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient(model);

        // Act
        await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "你好")],
            new ChatOptions { Reasoning = new ReasoningOptions { Effort = effort } });

        // Assert
        // an effort turns the thinking on and names a level the model reads
        var parameters = textRequests.Select(r => (IThinkingParameter)r.Parameters!)
            .Concat(multimodalRequests.Select(r => (IThinkingParameter)r.Parameters!))
            .Single();
        Assert.Equal(expected, parameters.ReasoningEffort);
        Assert.True(parameters.EnableThinking);
    }

    [Fact]
    public async Task ChatClient_ReasoningEffort_None_TurnsTheThinkingOffWithoutNamingALevelAsync()
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient("qwen3.8-flash");

        // Act
        await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "你好")],
            new ChatOptions { Reasoning = new ReasoningOptions { Effort = ReasoningEffort.None } });

        // Assert
        // the thinking is switched off with enable_thinking, the value none is not a level of every
        // model: deepseek-v4-pro and glm-5.3 refuse it
        var parameters = textRequests.Select(r => (IThinkingParameter)r.Parameters!)
            .Concat(multimodalRequests.Select(r => (IThinkingParameter)r.Parameters!))
            .Single();
        Assert.Null(parameters.ReasoningEffort);
        Assert.False(parameters.EnableThinking);
    }

    [Fact]
    public async Task ChatClient_ReasoningEffort_FollowsTheModelOfTheOptionsAsync()
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient("qwen3.8-flash");
        var options = new ChatOptions
        {
            ModelId = "glm-5.3",
            Reasoning = new ReasoningOptions { Effort = ReasoningEffort.ExtraHigh }
        };

        // Act
        await client.GetResponseAsync([new ChatMessage(ChatRole.User, "你好")], options);

        // Assert
        // the model of the request decides the vocabulary, not the one of the client
        var request = Assert.Single(textRequests);
        Assert.Empty(multimodalRequests);
        Assert.Equal("max", Assert.IsType<TextGenerationParameters>(request.Parameters).ReasoningEffort);
    }

    [Fact]
    public async Task ChatClient_RawReasoningEffort_WinsOverTheReasoningEffortAsync()
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out _);
        var client = dashScopeClient.AsChatClient("glm-5.3");
        var raw = new TextGenerationParameters { ReasoningEffort = "high" };

        // Act
        await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "你好")],
            new ChatOptions
            {
                Reasoning = new ReasoningOptions { Effort = ReasoningEffort.ExtraHigh },
                RawRepresentationFactory = _ => raw
            });

        // Assert
        // the raw parameters are sent as they are, the effort of the options only turns the thinking on
        var parameters = Assert.IsType<TextGenerationParameters>(Assert.Single(textRequests).Parameters);
        Assert.Equal("high", parameters.ReasoningEffort);
        Assert.True(parameters.EnableThinking);
        Assert.Null(raw.EnableThinking);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ChatClient_AssistantReasoningContents_AreSentBackAsTheReasoningOfTheMessageAsync(bool useVl)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient("qwen-plus", new DashScopeChatClientOptions(UseVl: useVl));
        const string firstCiphertext = "ciphertext-of-the-first-answer";
        const string secondCiphertext = "ciphertext-of-the-second-answer";
        var messages = new List<ChatMessage>
        {
            new(ChatRole.User, "请问 1+1 是多少？"),
            new(
                ChatRole.Assistant,
                [
                    // the reasoning streamed as several updates, the ciphertext came in one of its own
                    new TextReasoningContent("用户问的是"),
                    new TextReasoningContent(string.Empty) { ProtectedData = firstCiphertext },
                    new TextReasoningContent(" 1+1"),
                    new TextContent("1+1 等于 2。")
                ]),
            new(ChatRole.User, "那再加上 3 呢？"),
            new(
                ChatRole.Assistant,
                [
                    // the summary may be left out of the history: the ciphertext alone restores the thinking
                    new TextReasoningContent(string.Empty) { ProtectedData = secondCiphertext },
                    new TextContent("2 + 3 = 5。")
                ]),
            new(ChatRole.User, "那再加上 4 呢？")
        };

        // Act
        await client.GetResponseAsync(messages);

        // Assert
        if (useVl)
        {
            var sent = Assert.Single(multimodalRequests).Input.Messages!.ToList();
            Assert.Equal("用户问的是 1+1", sent[1].ReasoningContent);
            Assert.Equal(firstCiphertext, sent[1].EncryptedContent);
            Assert.Equal("2 + 3 = 5。", sent[3].Content[0].Text);
            Assert.Null(sent[3].ReasoningContent);
            Assert.Equal(secondCiphertext, sent[3].EncryptedContent);
        }
        else
        {
            var sent = Assert.Single(textRequests).Input.Messages!.ToList();
            Assert.Equal("用户问的是 1+1", sent[1].ReasoningContent);
            Assert.Equal(firstCiphertext, sent[1].EncryptedContent);
            Assert.Equal("2 + 3 = 5。", sent[3].Content.Text);
            Assert.Null(sent[3].ReasoningContent);
            Assert.Equal(secondCiphertext, sent[3].EncryptedContent);
        }
    }

    [Fact]
    public async Task ChatClient_MultimodalStream_CiphertextWithoutSummary_IsTheProtectedDataOfAReasoningContentAsync()
    {
        // Arrange
        // the summary may be missing or incomplete while the ciphertext is there: it still has to be
        // carried, in the reasoning content of its frame
        const string ciphertext = "ciphertext";
        var frames = new List<ModelResponse<MultimodalOutput, MultimodalTokenUsage>>
        {
            MultimodalStreamFrame(MultimodalMessage.Assistant([], encryptedContent: ciphertext)),
            MultimodalStreamFrame(
                MultimodalMessage.Assistant([MultimodalMessageContent.TextContent("391")], reasoningContent: string.Empty)),
            MultimodalStreamFrame(MultimodalMessage.Assistant([]), finishReason: "stop")
        };
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetMultimodalGenerationStreamAsync(
                Arg.Any<ModelRequest<MultimodalInput, IMultimodalParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(frames.ToAsyncEnumerable());
        var client = dashScopeClient.AsChatClient("qwen4-max");

        // Act
        var updates = await client.GetStreamingResponseAsync([new ChatMessage(ChatRole.User, "请计算 17×23。")]).ToListAsync();

        // Assert
        var reasoning = Assert.IsType<TextReasoningContent>(Assert.Single(updates[0].Contents));
        Assert.Equal(string.Empty, reasoning.Text);
        Assert.Equal(ciphertext, reasoning.ProtectedData);
        Assert.IsType<TextContent>(Assert.Single(updates[1].Contents));
        Assert.Empty(updates[2].Contents);
    }

    private static ModelResponse<MultimodalOutput, MultimodalTokenUsage> MultimodalStreamFrame(
        MultimodalMessage message,
        string finishReason = "null")
        => new()
        {
            Output = new MultimodalOutput([new(finishReason, message)]),
            RequestId = "request-id"
        };

    [Fact]
    public async Task ChatClient_TextCompletionStream_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.MicrosoftExtensionsAi.SingleMessageChatClientIncremental;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var returnThis = new[] { testCase.ResponseModel }.ToAsyncEnumerable();
        dashScopeClient
            .Configure()
            .GetTextCompletionStreamAsync(
                Arg.Any<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(returnThis);
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);
        var content = testCase.RequestModel.Input.Messages!.First().Content;
        var parameter = testCase.RequestModel.Parameters;

        // Act
        var response = client.GetStreamingResponseAsync(
            content,
            new ChatOptions
            {
                FrequencyPenalty = parameter?.RepetitionPenalty,
                PresencePenalty = parameter?.PresencePenalty,
                ModelId = testCase.RequestModel.Model,
                MaxOutputTokens = parameter?.MaxTokens,
                Seed = (long?)parameter?.Seed,
                Temperature = parameter?.Temperature,
                TopK = parameter?.TopK,
                TopP = parameter?.TopP,
                StopSequences = new List<string> { "你好" },
                ToolMode = ChatToolMode.Auto
            });
        var text = new StringBuilder();
        await foreach (var update in response)
        {
            text.Append(update.Text);
        }

        // Assert
        _ = dashScopeClient.Received().GetTextCompletionStreamAsync(
            Arg.Is<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(m
                => m.IsEquivalent(testCase.RequestModel)),
            Arg.Any<CancellationToken>());
        Assert.Equal(testCase.ResponseModel.Output.Choices![0].Message.Content, text.ToString());
    }

    [Fact]
    public async Task ChatClient_ImageRecognition_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.MultimodalGeneration.VlChatClientNoSse;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetMultimodalGenerationAsync(
                Arg.Any<ModelRequest<MultimodalInput, IMultimodalParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(testCase.ResponseModel));
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);
        var contents = testCase.RequestModel.Input.Messages!.Last().Content;
        var messages = new List<ChatMessage>
        {
            new(
                ChatRole.User,
                new List<AIContent>
                {
                    new DataContent(contents[0].Image!, "image/png"), new TextContent(contents[1].Text)
                }),
        };
        var parameter = testCase.RequestModel.Parameters;

        // Act
        var response = await client.GetResponseAsync(
            messages,
            new ChatOptions
            {
                FrequencyPenalty = parameter?.RepetitionPenalty,
                PresencePenalty = parameter?.PresencePenalty,
                ModelId = testCase.RequestModel.Model,
                MaxOutputTokens = parameter?.MaxCompletionTokens,
                Seed = (long?)parameter?.Seed,
                Temperature = parameter?.Temperature,
                TopK = parameter?.TopK,
                TopP = parameter?.TopP,
            });

        // Assert
        await dashScopeClient.Received().GetMultimodalGenerationAsync(
            Arg.Is<ModelRequest<MultimodalInput, IMultimodalParameters>>(m => m.IsEquivalent(testCase.RequestModel)),
            Arg.Any<CancellationToken>());
        Assert.Equal(testCase.ResponseModel.Output.Choices[0].Message.Content[0].Text, response.Messages[0].Text);
    }

    [Fact]
    public async Task ChatClient_MultimodalGenerationWithRawRepresentation_PassesRawMessages_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.MultimodalGeneration.VlChatClientNoSse;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var actualRequests = new List<ModelRequest<MultimodalInput, IMultimodalParameters>>();
        dashScopeClient.Configure()
            .GetMultimodalGenerationAsync(
                Arg.Do<ModelRequest<MultimodalInput, IMultimodalParameters>>(actualRequests.Add),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(testCase.ResponseModel));
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);
        var rawMessages = new List<MultimodalMessage>
        {
            MultimodalMessage.System([MultimodalMessageContent.TextContent("You are a helpful assistant.")]),
            MultimodalMessage.User([MultimodalMessageContent.TextContent("这个图片是哪里，请用简短的语言回答")])
        };
        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, "You are a helpful assistant.") { RawRepresentation = rawMessages[0] },
            new(ChatRole.User, "这个图片是哪里，请用简短的语言回答") { RawRepresentation = rawMessages[1] }
        };

        // Act
        await client.GetResponseAsync(messages);

        // Assert
        var sentMessages = Assert.Single(actualRequests).Input.Messages!;
        Assert.Collection(
            sentMessages,
            m => Assert.Same(rawMessages[0], m),
            m => Assert.Same(rawMessages[1], m));
    }

    [Fact]
    public async Task ChatClient_ImageRecognitionStream_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.MultimodalGeneration.VlChatClientSse;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetMultimodalGenerationStreamAsync(
                Arg.Any<ModelRequest<MultimodalInput, IMultimodalParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(new[] { testCase.ResponseModel }.ToAsyncEnumerable());
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);
        var contents = testCase.RequestModel.Input.Messages!.Last().Content;
        var messages = new List<ChatMessage>
        {
            new(
                ChatRole.User,
                new List<AIContent>
                {
                    new DataContent(contents[0].Image!, "image/png"), new TextContent(contents[1].Text)
                })
        };
        var parameter = testCase.RequestModel.Parameters;

        // Act
        var response = client.GetStreamingResponseAsync(
            messages,
            new ChatOptions
            {
                FrequencyPenalty = parameter?.RepetitionPenalty,
                PresencePenalty = parameter?.PresencePenalty,
                ModelId = testCase.RequestModel.Model,
                MaxOutputTokens = parameter?.MaxCompletionTokens,
                Seed = (long?)parameter?.Seed,
                Temperature = parameter?.Temperature,
                TopK = parameter?.TopK,
                TopP = parameter?.TopP,
            });
        var text = new StringBuilder();
        await foreach (var update in response)
        {
            text.Append(update.Text);
        }

        // Assert
        _ = dashScopeClient.Received().GetMultimodalGenerationStreamAsync(
            Arg.Is<ModelRequest<MultimodalInput, IMultimodalParameters>>(m => m.IsEquivalent(testCase.RequestModel)),
            Arg.Any<CancellationToken>());
        Assert.Equal(testCase.ResponseModel.Output.Choices.First().Message.Content[0].Text, text.ToString());
    }

    [Fact]
    public async Task ChatClient_AudioBytes_MapsToAudioDataUri_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.MultimodalGeneration.OmniAudioInputSse;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var actualRequests = new List<ModelRequest<MultimodalInput, IMultimodalParameters>>();
        dashScopeClient.Configure()
            .GetMultimodalGenerationAsync(
                Arg.Do<ModelRequest<MultimodalInput, IMultimodalParameters>>(actualRequests.Add),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(testCase.ResponseModel));
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);
        var audio = new byte[] { 1, 2, 3, 4, 5 };
        var text = testCase.RequestModel.Input.Messages!.Last().Content[1].Text;
        var messages = new List<ChatMessage>
        {
            new(
                ChatRole.User,
                new List<AIContent> { new DataContent(audio, "audio/wav"), new TextContent(text!) }),
        };

        // Act
        var response = await client.GetResponseAsync(messages);

        // Assert
        var request = Assert.Single(actualRequests);
        // the local file travels as a data uri
        Assert.Equal("data:audio/wav;base64,AQIDBAU=", request.Input.Messages!.Last().Content[0].Audio);
        Assert.Equivalent(
            new ModelRequest<MultimodalInput, IMultimodalParameters>
            {
                Model = testCase.RequestModel.Model,
                Input = new MultimodalInput
                {
                    Messages = new List<MultimodalMessage>
                    {
                        MultimodalMessage.User(
                        [
                            MultimodalMessageContent.AudioContent(audio, "audio/wav"),
                            MultimodalMessageContent.TextContent(text!)
                        ])
                    }
                },
                // a complete request does not ask for the incremental output
                Parameters = new MultimodalParameters()
            },
            request);
        Assert.Equal(testCase.ResponseModel.Output.Choices[0].Message.Content[0].Text, response.Messages[0].Text);
    }

    [Fact]
    public async Task ChatClient_AudioUrl_MapsToAudioContent_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.MultimodalGeneration.OmniMixedInputNoSse;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetMultimodalGenerationAsync(
                Arg.Any<ModelRequest<MultimodalInput, IMultimodalParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(testCase.ResponseModel));
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);
        var contents = testCase.RequestModel.Input.Messages!.Last().Content;
        var messages = new List<ChatMessage>
        {
            new(
                ChatRole.User,
                new List<AIContent>
                {
                    // the media types follow the extensions of the urls
                    new UriContent(new Uri(contents[0].Image!)),
                    new UriContent(new Uri(contents[1].Audio!)),
                    new TextContent(contents[2].Text!)
                }),
        };

        // Act
        var response = await client.GetResponseAsync(messages);

        // Assert
        await dashScopeClient.Received().GetMultimodalGenerationAsync(
            Arg.Is<ModelRequest<MultimodalInput, IMultimodalParameters>>(m => m.IsEquivalent(testCase.RequestModel)),
            Arg.Any<CancellationToken>());
        Assert.Equal(testCase.ResponseModel.Output.Choices[0].Message.Content[0].Text, response.Messages[0].Text);
    }

    [Theory]
    [InlineData("data:audio/wav;base64,AQIDBAU=", null, "data:audio/wav;base64,AQIDBAU=")]
    [InlineData("data:audio/mpeg;base64,AQIDBAU=", null, "data:audio/mpeg;base64,AQIDBAU=")]
    // the data uri of the Bailian documentation carries no media type, the caller supplies it
    [InlineData("data:;base64,AQIDBAU=", "audio/mpeg", "data:audio/mpeg;base64,AQIDBAU=")]
    public async Task ChatClient_AudioDataUri_MapsToAudioContent_SuccessAsync(
        string dataUri,
        string? mediaType,
        string expectedAudio)
    {
        // Arrange
        var testCase = Snapshots.MultimodalGeneration.OmniAudioInputSse;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var actualRequests = new List<ModelRequest<MultimodalInput, IMultimodalParameters>>();
        dashScopeClient.Configure()
            .GetMultimodalGenerationAsync(
                Arg.Do<ModelRequest<MultimodalInput, IMultimodalParameters>>(actualRequests.Add),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(testCase.ResponseModel));
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);
        var text = testCase.RequestModel.Input.Messages!.Last().Content[1].Text;
        var messages = new List<ChatMessage>
        {
            new(
                ChatRole.User,
                new List<AIContent> { new DataContent(dataUri, mediaType), new TextContent(text!) }),
        };

        // Act
        var response = await client.GetResponseAsync(messages);

        // Assert
        var request = Assert.Single(actualRequests);
        // the data uri travels as it is, or with the media type the caller supplied
        Assert.Equal(expectedAudio, request.Input.Messages!.Last().Content[0].Audio);
        Assert.Equivalent(
            new ModelRequest<MultimodalInput, IMultimodalParameters>
            {
                Model = testCase.RequestModel.Model,
                Input = new MultimodalInput
                {
                    Messages = new List<MultimodalMessage>
                    {
                        MultimodalMessage.User(
                        [
                            MultimodalMessageContent.AudioContent(expectedAudio),
                            MultimodalMessageContent.TextContent(text!)
                        ])
                    }
                },
                // a complete request does not ask for the incremental output
                Parameters = new MultimodalParameters()
            },
            request);
        Assert.Equal(testCase.ResponseModel.Output.Choices[0].Message.Content[0].Text, response.Messages[0].Text);
    }

    [Fact]
    public async Task ChatClient_MultimodalStream_OpeningFrameWithoutRequestId_KeepTheResponseIdAsync()
    {
        // Arrange
        var testCase = Snapshots.MultimodalGeneration.OmniSearchSse;
        // the gateway opens the web search stream of qwen3.8-omni-flash with a default frame, the
        // output without the envelope of a response: no request id, no content
        var openingFrame = new ModelResponse<MultimodalOutput, MultimodalTokenUsage>
        {
            Output = new MultimodalOutput([new MultimodalChoice("null", MultimodalMessage.Assistant([]))])
        };
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetMultimodalGenerationStreamAsync(
                Arg.Any<ModelRequest<MultimodalInput, IMultimodalParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(new[] { openingFrame, testCase.ResponseModel }.ToAsyncEnumerable());
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);
        var options = new ChatOptions
        {
            AdditionalProperties =
                new AdditionalPropertiesDictionary { ["raw"] = testCase.RequestModel.Parameters! }
        };

        // Act
        var updates = await client.GetStreamingResponseAsync(
            [new ChatMessage(ChatRole.User, testCase.RequestModel.Input.Messages!.Last().Content[0].Text!)],
            options).ToListAsync();

        // Assert
        // the default frame only announces the assistant, it does not leave an empty response id behind
        Assert.Equal(2, updates.Count);
        Assert.Equal(ChatRole.Assistant, updates[0].Role);
        Assert.Empty(updates[0].Contents);
        Assert.Null(updates[0].ResponseId);
        Assert.Equal(testCase.ResponseModel.RequestId, updates[1].ResponseId);
        Assert.Equal(ChatFinishReason.Stop, updates[1].FinishReason);
        Assert.Equal(testCase.ResponseModel.Output.Choices[0].Message.Content[0].Text, updates[1].Text);
    }

    [Fact]
    public async Task ChatClient_TextCompletionStreamWithToolCalls_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.MicrosoftExtensionsAi.ToolCallFirstRound;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var returnThis = testCase.Response.ToAsyncEnumerable();
        dashScopeClient
            .Configure()
            .GetTextCompletionStreamAsync(
                Arg.Any<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(returnThis);
        var client = dashScopeClient.AsChatClient(testCase.Request.Model);
        var content = testCase.Request.Input.Messages!.First().Content;
        var parameter = testCase.Request.Parameters;
        var weatherReporter = Substitute.For<IWeatherReporter>();
        weatherReporter.GetWeather(Arg.Any<string>()).Returns("大部多云");

        // Act
        var tool = AIFunctionFactory
            .Create(
                ([Description("要获取天气的省市名称，例如浙江省杭州市")] string location) => weatherReporter.GetWeather(location),
                "GetWeather");
        var response = client.GetStreamingResponseAsync(
            content,
            new ChatOptions
            {
                FrequencyPenalty = parameter?.RepetitionPenalty,
                PresencePenalty = parameter?.PresencePenalty,
                ModelId = testCase.Request.Model,
                MaxOutputTokens = parameter?.MaxCompletionTokens,
                Seed = (long?)parameter?.Seed,
                Temperature = parameter?.Temperature,
                TopK = parameter?.TopK,
                TopP = parameter?.TopP,
                ToolMode = ChatToolMode.Auto,
                Tools = new List<AITool> { tool },
                AllowMultipleToolCalls = parameter?.ParallelToolCalls
            });
        var functionContents = await response
            .SelectMany(c => c.Contents)
            .Where(x => x is FunctionCallContent)
            .Select(x => (FunctionCallContent)x)
            .ToListAsync();

        // Assert
        _ = dashScopeClient.Received().GetTextCompletionStreamAsync(
            Arg.Is<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(m
                => m.IsEquivalent(testCase.Request)),
            Arg.Any<CancellationToken>());
        Assert.Equal(2, functionContents.Count);
        Assert.Collection(
            functionContents,
            f => Assert.Equal("call_29a870e7106f45deb8add3", f.CallId),
            f => Assert.Equal("call_026e44bb31a74266949a20", f.CallId));
        weatherReporter.DidNotReceive().GetWeather(Arg.Any<string>());
    }

    [Fact]
    public async Task ChatClient_TextCompletionWithToolChoiceNone_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.MicrosoftExtensionsAi.SingleChatClientMessageWithToolChoiceNone;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetTextCompletionAsync(
                Arg.Any<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(testCase.ResponseModel));
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);
        var content = testCase.RequestModel.Input.Messages!.First().Content;
        var weatherReporter = Substitute.For<IWeatherReporter>();
        weatherReporter.GetWeather(Arg.Any<string>()).Returns("大部多云");
        var tool = AIFunctionFactory
            .Create(
                ([Description("要获取天气的省市名称，例如浙江省杭州市")] string location) => weatherReporter.GetWeather(location),
                "GetWeather");

        // Act
        var response = await client.GetResponseAsync(
            content,
            new ChatOptions
            {
                ModelId = testCase.RequestModel.Model,
                ToolMode = ChatToolMode.None,
                Tools = new List<AITool> { tool }
            });

        // Assert
        _ = dashScopeClient.Received().GetTextCompletionAsync(
            Arg.Is<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(m
                => m.IsEquivalent(testCase.RequestModel)),
            Arg.Any<CancellationToken>());
        Assert.Equal(testCase.ResponseModel.Output.Choices![0].Message.Content, response.Messages[0].Text);
        weatherReporter.DidNotReceive().GetWeather(Arg.Any<string>());
    }

    [Fact]
    public async Task ChatClient_TextCompletionWithDeclarationOnlyTool_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.MicrosoftExtensionsAi.SingleChatClientMessageWithToolChoiceNone;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetTextCompletionAsync(
                Arg.Any<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(testCase.ResponseModel));
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);
        var content = testCase.RequestModel.Input.Messages!.First().Content;
        var tool = AIFunctionFactory.CreateDeclaration(
            "GetWeather",
            string.Empty,
            Snapshots.GetCurrentWeatherParametersSchema);

        // Act
        var response = await client.GetResponseAsync(
            content,
            new ChatOptions
            {
                ModelId = testCase.RequestModel.Model,
                ToolMode = ChatToolMode.None,
                Tools = new List<AITool> { tool }
            });

        // Assert
        _ = dashScopeClient.Received().GetTextCompletionAsync(
            Arg.Is<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(m
                => m.IsEquivalent(testCase.RequestModel)),
            Arg.Any<CancellationToken>());
        Assert.Equal(testCase.ResponseModel.Output.Choices![0].Message.Content, response.Messages[0].Text);
    }

    [Fact]
    public async Task ChatClient_TextCompletionStreamWithToolMessages_SuccessAsync()
    {
        // Arrange
        var firstRound = Snapshots.MicrosoftExtensionsAi.ToolCallFirstRound;
        var secondRound = Snapshots.MicrosoftExtensionsAi.ToolCallSecondRound;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var firstReply = firstRound.Response.ToAsyncEnumerable();
        var secondReply = secondRound.Response.ToAsyncEnumerable();
        dashScopeClient
            .Configure()
            .GetTextCompletionStreamAsync(
                Arg.Any<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(firstReply, secondReply);
        var client = dashScopeClient.AsChatClient(firstRound.Request.Model).AsBuilder().UseFunctionInvocation().Build();
        var content = firstRound.Request.Input.Messages!.First().Content;
        var parameter = firstRound.Request.Parameters;
        var weatherReporter = Substitute.For<IWeatherReporter>();
        weatherReporter.GetWeather(Arg.Any<string>()).Returns("大部多云");

        // Act
        var tool = AIFunctionFactory
            .Create(
                ([Description("要获取天气的省市名称，例如浙江省杭州市")] string location) => weatherReporter.GetWeather(location),
                "GetWeather");
        var response = client.GetStreamingResponseAsync(
            content,
            new ChatOptions
            {
                FrequencyPenalty = parameter?.RepetitionPenalty,
                PresencePenalty = parameter?.PresencePenalty,
                ModelId = firstRound.Request.Model,
                MaxOutputTokens = parameter?.MaxCompletionTokens,
                Seed = (long?)parameter?.Seed,
                Temperature = parameter?.Temperature,
                TopK = parameter?.TopK,
                TopP = parameter?.TopP,
                ToolMode = ChatToolMode.Auto,
                Tools = new List<AITool> { tool },
                AllowMultipleToolCalls = parameter?.ParallelToolCalls
            });
        var text = new StringBuilder();
        var functionContents = new List<FunctionCallContent>();
        await foreach (var update in response)
        {
            foreach (var updateContent in update.Contents)
            {
                if (updateContent is FunctionCallContent f)
                {
                    functionContents.Add(f);
                }
            }

            text.Append(update.Text);
        }

        // Assert
        _ = dashScopeClient.Received().GetTextCompletionStreamAsync(
            Arg.Is<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(m
                => m.IsEquivalent(firstRound.Request)),
            Arg.Any<CancellationToken>());
        Assert.Collection(
            functionContents,
            f => Assert.Equal("call_29a870e7106f45deb8add3", f.CallId),
            f => Assert.Equal("call_026e44bb31a74266949a20", f.CallId));
        weatherReporter.Received().GetWeather(Arg.Is("浙江省杭州市"));
        weatherReporter.Received().GetWeather(Arg.Is("上海市"));
        // the chat client sends the arguments of the calls back with the defaults of Microsoft.Extensions.AI
        _ = dashScopeClient.Received()
            .GetTextCompletionStreamAsync(
                Arg.Is<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(m
                    => m.IsEquivalent(WithSentArguments(secondRound.Request))),
                Arg.Any<CancellationToken>());
        Assert.Equal(secondRound.Response[0].Output.Choices?.First().Message.Content.Text, text.ToString());
    }

    [Fact]
    public async Task ChatClient_MultimodalStreamWithToolCalls_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.MicrosoftExtensionsAi.MultimodalToolCallFirstRound;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var returnThis = testCase.Response.ToAsyncEnumerable();
        dashScopeClient
            .Configure()
            .GetMultimodalGenerationStreamAsync(
                Arg.Any<ModelRequest<MultimodalInput, IMultimodalParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(returnThis);
        var client = dashScopeClient.AsChatClient(testCase.Request.Model);
        var content = testCase.Request.Input.Messages!.First().Content[0].Text!;
        var parameter = testCase.Request.Parameters;
        var weatherReporter = Substitute.For<IWeatherReporter>();
        weatherReporter.GetWeather(Arg.Any<string>()).Returns("大部多云");

        // Act
        var tool = AIFunctionFactory
            .Create(
                ([Description("要获取天气的省市名称，例如浙江省杭州市")] string location) => weatherReporter.GetWeather(location),
                "GetWeather");
        var response = client.GetStreamingResponseAsync(
            content,
            new ChatOptions
            {
                FrequencyPenalty = parameter?.RepetitionPenalty,
                PresencePenalty = parameter?.PresencePenalty,
                ModelId = testCase.Request.Model,
                MaxOutputTokens = parameter?.MaxCompletionTokens,
                Seed = (long?)parameter?.Seed,
                Temperature = parameter?.Temperature,
                TopK = parameter?.TopK,
                TopP = parameter?.TopP,
                ToolMode = ChatToolMode.Auto,
                Tools = new List<AITool> { tool },
                AllowMultipleToolCalls = parameter?.ParallelToolCalls
            });
        var functionContents = await response
            .SelectMany(c => c.Contents)
            .Where(x => x is FunctionCallContent)
            .Select(x => (FunctionCallContent)x)
            .ToListAsync();

        // Assert
        _ = dashScopeClient.Received().GetMultimodalGenerationStreamAsync(
            Arg.Is<ModelRequest<MultimodalInput, IMultimodalParameters>>(m
                => m.IsEquivalent(testCase.Request)),
            Arg.Any<CancellationToken>());
        Assert.Equal(2, functionContents.Count);
        Assert.Collection(
            functionContents,
            f => Assert.Equal("call_aa99ad078f294a3d81da41d7", f.CallId),
            f => Assert.Equal("call_aa8b6311567847e197e6ca7f", f.CallId));
        weatherReporter.DidNotReceive().GetWeather(Arg.Any<string>());
    }

    [Fact]
    public async Task ChatClient_MultimodalStreamWithToolMessages_SuccessAsync()
    {
        // Arrange
        var firstRound = Snapshots.MicrosoftExtensionsAi.MultimodalToolCallFirstRound;
        var secondRound = Snapshots.MicrosoftExtensionsAi.MultimodalToolCallSecondRound;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var firstReply = firstRound.Response.ToAsyncEnumerable();
        var secondReply = secondRound.Response.ToAsyncEnumerable();
        dashScopeClient
            .Configure()
            .GetMultimodalGenerationStreamAsync(
                Arg.Any<ModelRequest<MultimodalInput, IMultimodalParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(firstReply, secondReply);
        var client = dashScopeClient.AsChatClient(firstRound.Request.Model).AsBuilder().UseFunctionInvocation().Build();
        var content = firstRound.Request.Input.Messages!.First().Content[0].Text!;
        var parameter = firstRound.Request.Parameters;
        var weatherReporter = Substitute.For<IWeatherReporter>();
        weatherReporter.GetWeather(Arg.Any<string>()).Returns("大部多云");
        var finalText = secondRound.Response
            .Select(c => c.Output.Choices[0].Message.Content.FirstOrDefault()?.Text)
            .Aggregate(new StringBuilder(), (sb, text) => sb.Append(text))
            .ToString();
        var finalReasoning = secondRound.Response
            .Select(c => c.Output.Choices[0].Message.ReasoningContent)
            .Aggregate(new StringBuilder(), (sb, text) => sb.Append(text))
            .ToString();

        // Act
        var tool = AIFunctionFactory
            .Create(
                ([Description("要获取天气的省市名称，例如浙江省杭州市")] string location) => weatherReporter.GetWeather(location),
                "GetWeather");
        var response = client.GetStreamingResponseAsync(
            content,
            new ChatOptions
            {
                FrequencyPenalty = parameter?.RepetitionPenalty,
                PresencePenalty = parameter?.PresencePenalty,
                ModelId = firstRound.Request.Model,
                MaxOutputTokens = parameter?.MaxCompletionTokens,
                Seed = (long?)parameter?.Seed,
                Temperature = parameter?.Temperature,
                TopK = parameter?.TopK,
                TopP = parameter?.TopP,
                ToolMode = ChatToolMode.Auto,
                Tools = new List<AITool> { tool },
                AllowMultipleToolCalls = parameter?.ParallelToolCalls
            });
        var functionContents = new List<FunctionCallContent>();
        var text = new StringBuilder();
        var reasoning = new StringBuilder();
        var isSecondRound = false;
        await foreach (var update in response)
        {
            foreach (var updateContent in update.Contents)
            {
                switch (updateContent)
                {
                    case FunctionCallContent f:
                        functionContents.Add(f);
                        isSecondRound = true;
                        break;
                    case TextReasoningContent r:
                        if (isSecondRound)
                        {
                            reasoning.Append(r.Text);
                        }

                        break;
                    case TextContent t:
                        if (isSecondRound)
                        {
                            text.Append(t.Text);
                        }

                        break;
                }
            }
        }

        // Assert
        _ = dashScopeClient.Received().GetMultimodalGenerationStreamAsync(
            Arg.Is<ModelRequest<MultimodalInput, IMultimodalParameters>>(m
                => m.IsEquivalent(firstRound.Request)),
            Arg.Any<CancellationToken>());
        Assert.Equal(2, functionContents.Count);
        Assert.Collection(
            functionContents,
            f => Assert.Equal("call_aa99ad078f294a3d81da41d7", f.CallId),
            f => Assert.Equal("call_aa8b6311567847e197e6ca7f", f.CallId));
        // the chat client sends the arguments of the calls back with the defaults of Microsoft.Extensions.AI
        _ = dashScopeClient.Received().GetMultimodalGenerationStreamAsync(
            Arg.Is<ModelRequest<MultimodalInput, IMultimodalParameters>>(m
                => m.IsEquivalent(WithSentArguments(secondRound.Request))),
            Arg.Any<CancellationToken>());
        Assert.Equal(finalText, text.ToString());
        Assert.Equal(finalReasoning, reasoning.ToString());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ChatClient_HostedWebSearchTool_TurnsTheWebSearchOnAsync(bool useVl)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient("qwen-plus", new DashScopeChatClientOptions(UseVl: useVl));

        // Act
        await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "杭州西湖最近有什么新闻？")],
            new ChatOptions { Tools = [new HostedWebSearchTool()] });

        // Assert
        // the search results are asked for as well, the citations of the response are made of them;
        // the tool itself has no counterpart in the tools of the parameters
        if (useVl)
        {
            Assert.Equivalent(
                new MultimodalParameters
                {
                    EnableSearch = true, SearchOptions = new SearchOptions { EnableSource = true }
                },
                Assert.Single(multimodalRequests).Parameters);
        }
        else
        {
            Assert.Equivalent(
                new TextGenerationParameters
                {
                    ResultFormat = "message",
                    EnableSearch = true,
                    SearchOptions = new SearchOptions { EnableSource = true }
                },
                Assert.Single(textRequests).Parameters);
        }
    }

    [Fact]
    public async Task ChatClient_HostedWebSearchToolWithFunctionTools_SendsTheFunctionsAndTurnsTheWebSearchOnAsync()
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out _);
        var client = dashScopeClient.AsChatClient("qwen-plus");

        // Act
        await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "杭州西湖最近有什么新闻？")],
            new ChatOptions
            {
                Tools =
                [
                    AIFunctionFactory.CreateDeclaration(
                        "GetWeather",
                        string.Empty,
                        Snapshots.GetCurrentWeatherParametersSchema),
                    new HostedWebSearchTool()
                ]
            });

        // Assert
        var parameters = Assert.Single(textRequests).Parameters!;
        Assert.True(parameters.EnableSearch);
        Assert.NotNull(parameters.SearchOptions);
        Assert.Equivalent(
            new[]
            {
                new ToolDefinition(
                    "function",
                    new FunctionDefinition(
                        "GetWeather",
                        string.Empty,
                        Snapshots.GetCurrentWeatherParametersSchema))
            },
            parameters.Tools);
    }

    [Theory]
    [InlineData(false, null, true)]
    [InlineData(false, false, false)]
    [InlineData(true, null, true)]
    [InlineData(true, false, false)]
    public async Task ChatClient_HostedWebSearchToolWithSearchOptions_RefinesTheSearchAsync(
        bool useVl,
        bool? enableSource,
        bool expectedEnableSource)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient("qwen-plus", new DashScopeChatClientOptions(UseVl: useVl));
        var searchOptions = new SearchOptions
        {
            SearchStrategy = SearchStrategies.Max,
            ForcedSearch = true,
            EnableCitation = true,
            EnableSource = enableSource
        };

        // Act
        await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "杭州西湖最近有什么新闻？")],
            new ChatOptions { Tools = [WebSearchTool(searchOptions)] });

        // Assert
        // the options are sent as they are, but the search results are asked for unless turned off
        var parameters = useVl
            ? (IWebSearchParameter)Assert.Single(multimodalRequests).Parameters!
            : Assert.Single(textRequests).Parameters!;
        Assert.True(parameters.EnableSearch);
        Assert.Same(searchOptions, parameters.SearchOptions);
        Assert.Equal(SearchStrategies.Max, searchOptions.SearchStrategy);
        Assert.True(searchOptions.ForcedSearch);
        Assert.True(searchOptions.EnableCitation);
        Assert.Equal(expectedEnableSource, searchOptions.EnableSource);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ChatClient_HostedWebSearchToolWithRawParameters_IsMappedOntoTheUnsetMembersAsync(bool useVl)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient("qwen-plus", new DashScopeChatClientOptions(UseVl: useVl));
        var searchOptions = new SearchOptions { ForcedSearch = true };
        IWebSearchParameter raw = useVl
            ? new MultimodalParameters { Temperature = 0.5f }
            : new TextGenerationParameters { Temperature = 0.5f };

        // Act
        await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "杭州西湖最近有什么新闻？")],
            new ChatOptions
            {
                Tools = [WebSearchTool(searchOptions)],
                RawRepresentationFactory = _ => raw
            });

        // Assert
        // the raw parameters are the base of the request: their temperature stays
        var parameters = useVl
            ? (IWebSearchParameter)Assert.Single(multimodalRequests).Parameters!
            : Assert.Single(textRequests).Parameters!;
        Assert.Equal(0.5f, ((IProbabilityParameter)parameters).Temperature);
        // the web search tool fills the members they leave unset, the sources are asked for in
        // the search options of the tool
        Assert.True(parameters.EnableSearch);
        Assert.Same(searchOptions, parameters.SearchOptions);
        Assert.True(searchOptions.EnableSource);
        // the raw instance itself is left alone
        Assert.Null(raw.EnableSearch);
        Assert.Null(raw.SearchOptions);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ChatClient_HostedWebSearchToolWithRawSearchOptions_SendsTheRawOnesAsync(bool useVl)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient("qwen-plus", new DashScopeChatClientOptions(UseVl: useVl));
        var rawSearchOptions = new SearchOptions { SearchStrategy = SearchStrategies.Max };
        IWebSearchParameter raw = useVl
            ? new MultimodalParameters { SearchOptions = rawSearchOptions }
            : new TextGenerationParameters { SearchOptions = rawSearchOptions };

        // Act
        await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "杭州西湖最近有什么新闻？")],
            new ChatOptions
            {
                Tools = [WebSearchTool(new SearchOptions { ForcedSearch = true })],
                RawRepresentationFactory = _ => raw
            });

        // Assert
        // the search is turned on, the search options the raw parameters name are sent as they are
        var parameters = useVl
            ? (IWebSearchParameter)Assert.Single(multimodalRequests).Parameters!
            : Assert.Single(textRequests).Parameters!;
        Assert.True(parameters.EnableSearch);
        // in a copy: no source is asked for in them, and the tool does not refine them
        Assert.NotSame(rawSearchOptions, parameters.SearchOptions);
        Assert.Equivalent(rawSearchOptions, parameters.SearchOptions);
        Assert.Null(parameters.SearchOptions!.EnableSource);
        Assert.Null(parameters.SearchOptions.ForcedSearch);
        Assert.Null(raw.EnableSearch);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ChatClient_HostedCodeInterpreterTool_TurnsTheCodeInterpreterOnAsync(bool useVl)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient("qwen-plus", new DashScopeChatClientOptions(UseVl: useVl));

        // Act
        await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "123的21次方是多少？")],
            new ChatOptions { Tools = [new HostedCodeInterpreterTool()] });

        // Assert
        // the tool is a marker only: it has no counterpart in the tools of the parameters
        if (useVl)
        {
            Assert.Equivalent(
                new MultimodalParameters { EnableCodeInterpreter = true },
                Assert.Single(multimodalRequests).Parameters);
        }
        else
        {
            Assert.Equivalent(
                new TextGenerationParameters { ResultFormat = "message", EnableCodeInterpreter = true },
                Assert.Single(textRequests).Parameters);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ChatClient_HostedCodeInterpreterToolWithRawParameters_IsMappedOntoTheUnsetMembersAsync(
        bool useVl)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient("qwen-plus", new DashScopeChatClientOptions(UseVl: useVl));
        ICodeInterpreterParameter raw = useVl
            ? new MultimodalParameters { EnableCodeInterpreter = false }
            : new TextGenerationParameters { EnableCodeInterpreter = false, ResultFormat = "message" };

        // Act
        await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "123的21次方是多少？")],
            new ChatOptions
            {
                Tools = [new HostedCodeInterpreterTool()],
                RawRepresentationFactory = _ => raw
            });

        // Assert
        // the member the raw parameters set is sent as it is
        var parameters = useVl
            ? (ICodeInterpreterParameter)Assert.Single(multimodalRequests).Parameters!
            : Assert.Single(textRequests).Parameters!;
        Assert.False(parameters.EnableCodeInterpreter);
        Assert.False(raw.EnableCodeInterpreter);
    }

    [Fact]
    public async Task ChatClient_CodeInterpreterReply_IsCodeInterpreterToolCallContentsAsync()
    {
        // Arrange
        // the service reports the calls of the code interpreter in the tool info of the output, one
        // entry per call, the execution result is part of the answer only; an entry without code
        // carries no call
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetTextCompletionAsync(
                Arg.Any<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(TextReplyWithToolInfo(
                "123 的 21 次方计算结果为 77269364466549865653073473388030061522211723。",
                [CodeInterpreterCall("print(123**21)"), CodeInterpreterCall(string.Empty), CodeInterpreterCall("123**21")]));
        var client = dashScopeClient.AsChatClient("qwen-plus");

        // Act
        var response = await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "123的21次方是多少？")],
            new ChatOptions { Tools = [new HostedCodeInterpreterTool()] });

        // Assert
        var calls = response.Messages[0].Contents.OfType<CodeInterpreterToolCallContent>().ToList();
        Assert.Equal(2, calls.Count);
        Assert.Equal("request-id:0", calls[0].CallId);
        var code = Assert.IsType<DataContent>(Assert.Single(calls[0].Inputs!));
        Assert.Equal("text/x-python", code.MediaType);
        Assert.Equal("print(123**21)", Encoding.UTF8.GetString(code.Data.ToArray()));
        Assert.Equal("request-id:2", calls[1].CallId);
        Assert.Equal("123**21", Encoding.UTF8.GetString(Assert.IsType<DataContent>(Assert.Single(calls[1].Inputs!)).Data.ToArray()));
    }

    [Fact]
    public async Task ChatClient_CodeInterpreterStream_EveryCallOnceAsync()
    {
        // Arrange
        // every chunk repeats the tool info reported before it and a call about to be reported
        // carries no code yet: the calls come back once each, when their code first shows up
        var frames = new List<ModelResponse<TextGenerationOutput, TextGenerationTokenUsage>>
        {
            TextStreamChunkWithToolInfo([CodeInterpreterCall("print(123**21)")]),
            TextStreamChunkWithToolInfo([CodeInterpreterCall("print(123**21)"), CodeInterpreterCall(string.Empty)]),
            TextStreamChunkWithToolInfo(
                [CodeInterpreterCall("print(123**21)"), CodeInterpreterCall("123**21")]),
            TextStreamChunkWithToolInfo(
                [
                    CodeInterpreterCall("print(123**21)"),
                    CodeInterpreterCall("123**21"),
                    CodeInterpreterCall("print(123**21)")
                ],
                "stop")
        };
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetTextCompletionStreamAsync(
                Arg.Any<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(frames.ToAsyncEnumerable());
        var client = dashScopeClient.AsChatClient("qwen-plus");

        // Act
        var updates = await client.GetStreamingResponseAsync(
            [new ChatMessage(ChatRole.User, "123的21次方是多少？")],
            new ChatOptions { Tools = [new HostedCodeInterpreterTool()] }).ToListAsync();

        // Assert
        var calls = updates.SelectMany(u => u.Contents.OfType<CodeInterpreterToolCallContent>()).ToList();
        Assert.Equal(3, calls.Count);
        Assert.All(calls, c => Assert.StartsWith("request-id:", c.CallId));
        Assert.Equal(
            ["print(123**21)", "123**21", "print(123**21)"],
            calls.Select(c => Encoding.UTF8.GetString(
                Assert.IsType<DataContent>(Assert.Single(c.Inputs!)).Data.ToArray())));
        // the chunk the call first shows up on is the one carrying it
        Assert.Single(updates[0].Contents.OfType<CodeInterpreterToolCallContent>());
        Assert.Empty(updates[1].Contents.OfType<CodeInterpreterToolCallContent>());
        Assert.Single(updates[2].Contents.OfType<CodeInterpreterToolCallContent>());
        Assert.Single(updates[3].Contents.OfType<CodeInterpreterToolCallContent>());
    }

    [Fact]
    public async Task ChatClient_MultimodalCodeInterpreterReply_IsCodeInterpreterToolCallContentsAsync()
    {
        // Arrange
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetMultimodalGenerationAsync(
                Arg.Any<ModelRequest<MultimodalInput, IMultimodalParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(MultimodalReplyWithToolInfo([CodeInterpreterCall("print(123**21)")]));
        var client = dashScopeClient.AsChatClient("qwen3.8-flash");

        // Act
        var response = await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "123的21次方是多少？")],
            new ChatOptions { Tools = [new HostedCodeInterpreterTool()] });

        // Assert
        var call = Assert.Single(response.Messages[0].Contents.OfType<CodeInterpreterToolCallContent>());
        Assert.Equal("request-id:0", call.CallId);
        Assert.Equal(
            "print(123**21)",
            Encoding.UTF8.GetString(Assert.IsType<DataContent>(Assert.Single(call.Inputs!)).Data.ToArray()));
    }

    public static TheoryData<AITool> UnsupportedTools => new()
    {
        new HostedMcpServerTool("mcp", new Uri("https://mcp.example.com")),
        new HostedFileSearchTool(),
        new HostedToolSearchTool(),
        new HostedImageGenerationTool()
    };

    [Theory]
    [MemberData(nameof(UnsupportedTools))]
    public async Task ChatClient_UnsupportedHostedTool_ThrowsAsync(AITool tool)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out _, out _);
        var client = dashScopeClient.AsChatClient("qwen-plus");

        // Act
        var exception = await Assert.ThrowsAsync<NotSupportedException>(() => client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "test")],
            new ChatOptions { Tools = [tool] }));

        // Assert
        Assert.Contains(tool.GetType().Name, exception.Message);
    }

    [Fact]
    public async Task ChatClient_RawParametersFromFactory_KeepTheSetMembersAsync()
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out _);
        var client = dashScopeClient.AsChatClient("qwen-plus");
        var raw = new TextGenerationParameters
        {
            Temperature = 0.5f,
            TopP = 0.5f,
            TopK = 50,
            RepetitionPenalty = 1.5f,
            PresencePenalty = 1.5f,
            MaxTokens = 100,
            Seed = 42,
            Stop = "hello",
            ResponseFormat = DashScopeResponseFormat.Text,
            EnableThinking = false,
            ThinkingBudget = 1024,
            Tools = [new ToolDefinition("function", new FunctionDefinition("RawTool", string.Empty, new { }))]
        };
        var options = new ChatOptions
        {
            Temperature = 0.1f,
            TopP = 0.1f,
            TopK = 10,
            FrequencyPenalty = 1.1f,
            PresencePenalty = 1.1f,
            MaxOutputTokens = 2000,
            Seed = 7,
            StopSequences = ["world"],
            Reasoning = new ReasoningOptions { Effort = ReasoningEffort.High },
            ResponseFormat = ChatResponseFormat.Json,
            Tools =
            [
                AIFunctionFactory.CreateDeclaration("GetWeather", string.Empty, Snapshots.GetCurrentWeatherParametersSchema)
            ],
            ToolMode = ChatToolMode.Auto,
            AllowMultipleToolCalls = true,
            RawRepresentationFactory = _ => raw
        };

        // Act
        await client.GetResponseAsync([new ChatMessage(ChatRole.User, "你好")], options);

        // Assert
        // the members the raw parameters set are sent as they are, the options fill the rest
        var parameters = Assert.IsType<TextGenerationParameters>(Assert.Single(textRequests).Parameters);
        Assert.Equal(0.5f, parameters.Temperature);
        Assert.Equal(0.5f, parameters.TopP);
        Assert.Equal(50, parameters.TopK);
        Assert.Equal(1.5f, parameters.RepetitionPenalty);
        Assert.Equal(1.5f, parameters.PresencePenalty);
        Assert.Equal(100, parameters.MaxTokens);
        Assert.Null(parameters.MaxCompletionTokens);
        Assert.Equal(42ul, parameters.Seed);
        Assert.Equal("hello", parameters.Stop!.StopString);
        Assert.Equal(DashScopeResponseFormat.Text, parameters.ResponseFormat);
        Assert.False(parameters.EnableThinking);
        Assert.Equal(1024, parameters.ThinkingBudget);
        Assert.Equal("RawTool", Assert.Single(parameters.Tools!).Function!.Name);
        // the effort, the tool choice and the parallel calls come from the options
        Assert.Equal("high", parameters.ReasoningEffort);
        Assert.Equal(ToolChoice.AutoChoice, parameters.ToolChoice);
        Assert.True(parameters.ParallelToolCalls);
    }

    [Fact]
    public async Task ChatClient_EmptyRawParametersFromFactory_LeaveEveryMemberToTheOptionsAsync()
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out _);
        var client = dashScopeClient.AsChatClient("qwen-plus");
        var messages = new List<ChatMessage> { new(ChatRole.User, "你好") };

        // Act
        await client.GetResponseAsync(messages, MappedOptions());
        var withRaw = MappedOptions();
        withRaw.RawRepresentationFactory = _ => new TextGenerationParameters();
        await client.GetResponseAsync(messages, withRaw);

        // Assert
        // an empty raw leaves every member to the options: the request is the one without it
        Assert.Equal(2, textRequests.Count);
        Assert.NotSame(textRequests[0].Parameters, textRequests[1].Parameters);
        Assert.Equivalent(textRequests[0].Parameters, textRequests[1].Parameters);

        static ChatOptions MappedOptions() => new()
        {
            Temperature = 0.7f,
            MaxOutputTokens = 100,
            Tools =
            [
                AIFunctionFactory.CreateDeclaration("GetWeather", string.Empty, Snapshots.GetCurrentWeatherParametersSchema)
            ],
            ToolMode = ChatToolMode.Auto
        };
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ChatClient_RawParametersFromFactory_AreCopiedWithEveryMemberAsync(bool useVl)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient("qwen-long", new DashScopeChatClientOptions(UseVl: useVl));
        var raw = useVl ? SampleOf(typeof(MultimodalParameters)) : SampleOf(typeof(TextGenerationParameters));
        // the format the response is read in
        if (raw is TextGenerationParameters text)
        {
            text.ResultFormat = "message";
        }

        // Act
        await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "你好")],
            new ChatOptions { RawRepresentationFactory = _ => raw });

        // Assert
        // the request carries the json form of the raw parameters: a member that does not survive
        // the copy (a converter that cannot read back what it writes) shows up here
        object? parameters = useVl ? multimodalRequests[0].Parameters : textRequests[0].Parameters;
        Assert.NotSame(raw, parameters);
        Assert.Equal(
            JsonSerializer.Serialize(raw, DashScopeDefaults.SerializationOptions),
            JsonSerializer.Serialize(parameters, DashScopeDefaults.SerializationOptions));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ChatClient_RawTextParametersFromFactory_AreSentAsACopyAsync(bool streaming)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out _);
        var client = dashScopeClient.AsChatClient("qwen-plus");
        // the message format and the incremental output of a stream used to be written onto it
        var raw = new TextGenerationParameters { Temperature = 0.5f, ResultFormat = "text" };
        var options = new ChatOptions { RawRepresentationFactory = _ => raw };
        var messages = new List<ChatMessage> { new(ChatRole.User, "你好") };

        // Act
        if (streaming)
        {
            await client.GetStreamingResponseAsync(messages, options).ToListAsync();
            await client.GetStreamingResponseAsync(messages, options).ToListAsync();
        }
        else
        {
            await client.GetResponseAsync(messages, options);
            await client.GetResponseAsync(messages, options);
        }

        // Assert
        // every request carries a copy, the settings of the request never reach the raw instance
        Assert.Equal(2, textRequests.Count);
        Assert.All(textRequests, r => Assert.NotSame(raw, r.Parameters));
        Assert.Equal("text", raw.ResultFormat);
        Assert.Null(raw.IncrementalOutput);
        Assert.All(
            textRequests,
            r =>
            {
                var parameters = Assert.IsType<TextGenerationParameters>(r.Parameters);
                Assert.Equal("message", parameters.ResultFormat);
                // the stream turns the incremental output on in the copy
                Assert.Equal(streaming ? true : null, parameters.IncrementalOutput);
                Assert.Equal(0.5f, parameters.Temperature);
            });
    }

    [Fact]
    public async Task ChatClient_RawMultimodalParametersFromFactory_AreSentAsACopyAsync()
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out _, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient("qwen-plus", new DashScopeChatClientOptions(UseVl: true));
        var raw = new MultimodalParameters { Temperature = 0.5f };
        var options = new ChatOptions { RawRepresentationFactory = _ => raw };
        var messages = new List<ChatMessage> { new(ChatRole.User, "你好") };

        // Act
        await client.GetResponseAsync(messages, options);
        await client.GetStreamingResponseAsync(messages, options).ToListAsync();

        // Assert
        // every request carries a copy, the incremental output of the stream stays out of the raw instance
        Assert.Equal(2, multimodalRequests.Count);
        Assert.All(multimodalRequests, r => Assert.NotSame(raw, r.Parameters));
        Assert.All(multimodalRequests, r => Assert.Equal(0.5f, r.Parameters!.Temperature));
        Assert.Null(raw.IncrementalOutput);
        Assert.Null(Assert.IsType<MultimodalParameters>(multimodalRequests[0].Parameters).IncrementalOutput);
        Assert.True(Assert.IsType<MultimodalParameters>(multimodalRequests[1].Parameters).IncrementalOutput);
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("text", false)]
    [InlineData(null, true)]
    [InlineData("text", true)]
    public async Task ChatClient_RawTextParametersWithoutMessageFormat_AreReadAsMessagesAsync(
        string? resultFormat,
        bool streaming)
    {
        // Arrange
        var reply = Snapshots.MicrosoftExtensionsAi.SingleChatClientMessage.ResponseModel;
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out _);
        var client = dashScopeClient.AsChatClient("qwen-plus");
        var raw = new TextGenerationParameters { ResultFormat = resultFormat };
        var options = new ChatOptions
        {
            // either way the raw parameters come in
            AdditionalProperties = new AdditionalPropertiesDictionary { ["raw"] = raw },
            RawRepresentationFactory = _ => raw
        };
        var messages = new List<ChatMessage> { new(ChatRole.User, "你好") };

        // Act
        // the response is parsed in the message format, whatever the raw parameters name: a
        // missing or text format used to read nothing back
        string text;
        if (streaming)
        {
            var builder = new StringBuilder();
            await foreach (var update in client.GetStreamingResponseAsync(messages, options))
            {
                builder.Append(update.Text);
            }

            text = builder.ToString();
        }
        else
        {
            text = (await client.GetResponseAsync(messages, options)).Text;
        }

        // Assert
        Assert.Equal(reply.Output.Choices![0].Message.Content, text);
        var parameters = Assert.IsType<TextGenerationParameters>(Assert.Single(textRequests).Parameters);
        Assert.Equal("message", parameters.ResultFormat);
        Assert.Equal(resultFormat, raw.ResultFormat);
    }

    [Fact]
    public async Task ChatClient_RawParametersFromFactory_WinOverTheRawEntryAsync()
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out _);
        var client = dashScopeClient.AsChatClient("qwen-plus");
        var options = new ChatOptions
        {
            AdditionalProperties = new AdditionalPropertiesDictionary
            {
                ["raw"] = new TextGenerationParameters { Temperature = 0.1f }
            },
            RawRepresentationFactory = _ => new TextGenerationParameters { Temperature = 0.5f }
        };

        // Act
        await client.GetResponseAsync([new ChatMessage(ChatRole.User, "你好")], options);

        // Assert
        var parameters = Assert.IsType<TextGenerationParameters>(Assert.Single(textRequests).Parameters);
        Assert.Equal(0.5f, parameters.Temperature);
    }

    [Fact]
    public async Task ChatClient_RawParametersOfAnotherType_AreLeftOutAsync()
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out _);
        var client = dashScopeClient.AsChatClient("qwen-plus");
        var options = new ChatOptions
        {
            Temperature = 0.9f,
            // the parameters of the multimodal generation endpoint do not fit the text generation endpoint
            RawRepresentationFactory = _ => new MultimodalParameters { Temperature = 0.1f },
            AdditionalProperties = new AdditionalPropertiesDictionary
            {
                ["raw"] = new MultimodalParameters { TopP = 0.1f }
            }
        };

        // Act
        await client.GetResponseAsync([new ChatMessage(ChatRole.User, "你好")], options);

        // Assert
        // neither names text generation parameters, the options are mapped onto a new instance
        var parameters = Assert.IsType<TextGenerationParameters>(Assert.Single(textRequests).Parameters);
        Assert.Equal(0.9f, parameters.Temperature);
        Assert.Null(parameters.TopP);
    }

    [Theory]
    [InlineData("qwen3.7-plus")]
    [InlineData("qwen-plus")]
    public async Task ChatClient_RawMaxTokens_AreNotJoinedByTheMaxOutputTokensOfTheOptionsAsync(string model)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out _);
        // qwen3.7-plus reads max_completion_tokens, qwen-plus reads max_tokens only
        var client = dashScopeClient.AsChatClient(model, new DashScopeChatClientOptions(UseVl: false));
        var raw = new TextGenerationParameters { MaxTokens = 100 };

        // Act
        await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "你好")],
            new ChatOptions { MaxOutputTokens = 2000, RawRepresentationFactory = _ => raw });

        // Assert
        // the limit the raw parameters name is the one that counts, the option adds no other form
        var limit = (IMaxTokenParameter)Assert.Single(textRequests).Parameters!;
        Assert.Equal(100, limit.MaxTokens);
        Assert.Null(limit.MaxCompletionTokens);
    }

    [Fact]
    public async Task ChatClient_RawMaxCompletionTokens_AreNotJoinedByTheMaxOutputTokensOfTheOptionsAsync()
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out _);
        // the option is mapped to max_tokens on qwen-plus
        var client = dashScopeClient.AsChatClient("qwen-plus");
        var raw = new TextGenerationParameters { MaxCompletionTokens = 100 };

        // Act
        await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "你好")],
            new ChatOptions { MaxOutputTokens = 2000, RawRepresentationFactory = _ => raw });

        // Assert
        var limit = (IMaxTokenParameter)Assert.Single(textRequests).Parameters!;
        Assert.Equal(100, limit.MaxCompletionTokens);
        Assert.Null(limit.MaxTokens);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ChatClient_ToolsWithoutFunctions_SendNoToolsAsync(bool useVl)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient("qwen-plus", new DashScopeChatClientOptions(UseVl: useVl));

        // Act
        await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "杭州西湖最近有什么新闻？")],
            new ChatOptions { Tools = [] });

        // Assert
        var parameters = useVl
            ? (IFunctionCallParameter)Assert.Single(multimodalRequests).Parameters!
            : Assert.Single(textRequests).Parameters!;
        Assert.Null(parameters.Tools);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ChatClient_WebSearchResults_AreCitedOnTheTextContentAsync(bool useVl)
    {
        // Arrange
        var options = new ChatOptions { Tools = [new HostedWebSearchTool()] };

        // Act
        var response = await CompleteWithWebSearchAsync(useVl, options, Answer, SearchInfo());

        // Assert
        // the citations sit on the text content, and there are no regions without the citation markers
        var textContent = Assert.Single(response.Messages[0].Contents.OfType<TextContent>());
        Assert.Equal(Answer, textContent.Text);
        var citations = Citations(textContent);
        AssertSearchResultCitations(citations);
        Assert.All(citations, c => Assert.Null(c.AnnotatedRegions));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ChatClient_WebSearchResultsWithCitationMarkers_CiteTheMarkersAsync(bool useVl)
    {
        // Arrange
        var options = new ChatOptions { Tools = [WebSearchTool(new SearchOptions { EnableCitation = true })] };

        // Act
        var response = await CompleteWithWebSearchAsync(useVl, options, AnswerWithMarkers, SearchInfo());

        // Assert
        // the markers of the answer, of either style, are the regions of their citation; "[无]" and
        // the number of no search result are no markers
        var citations = Citations(Assert.Single(response.Messages[0].Contents.OfType<TextContent>()));
        AssertSearchResultCitations(citations);
        AssertMarkerRegions(citations[0], AnswerWithMarkers, "[1]", "[ref_1]");
        AssertMarkerRegions(citations[1], AnswerWithMarkers, "[2]");
    }

    [Fact]
    public async Task ChatClient_MarkersInTheAnswerWithoutCitationTurnedOn_CiteNoRegionsAsync()
    {
        // Arrange
        var options = new ChatOptions { Tools = [new HostedWebSearchTool()] };

        // Act
        var response = await CompleteWithWebSearchAsync(false, options, AnswerWithMarkers, SearchInfo());

        // Assert
        // only an answer asked to carry the markers is read for them, "[1]" may be plain text otherwise
        var citations = Citations(Assert.Single(response.Messages[0].Contents.OfType<TextContent>()));
        AssertSearchResultCitations(citations);
        Assert.All(citations, c => Assert.Null(c.AnnotatedRegions));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ChatClient_WebSearchResultsWithoutText_AreCitedOnADedicatedTextContentAsync(bool useVl)
    {
        // Arrange
        var options = new ChatOptions { Tools = [new HostedWebSearchTool()] };
        var toolCalls = new List<ToolCall>
        {
            new("call_1", "function", 0, new FunctionCall("GetWeather", "{\"location\": \"杭州\"}"))
        };

        // Act
        var response = await CompleteWithWebSearchAsync(useVl, options, null, SearchInfo(), toolCalls);

        // Assert
        // a tool call only answer has no text to hang the citations on
        Assert.Equal(string.Empty, response.Messages[0].Text);
        Assert.Single(response.Messages[0].Contents.OfType<FunctionCallContent>());
        var citationContent = Assert.Single(response.Messages[0].Contents.OfType<TextContent>());
        Assert.Equal(string.Empty, citationContent.Text);
        AssertSearchResultCitations(Citations(citationContent));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ChatClient_WebSearchResultsStream_AreCitedOnceWithTheFirstUpdateAsync(bool useVl)
    {
        // Arrange
        // the service repeats the search results on every chunk
        var options = new ChatOptions { Tools = [new HostedWebSearchTool()] };

        // Act
        var updates = await StreamWithWebSearchAsync(
            useVl,
            options,
            ("摩根大通将", SearchInfo(), null),
            ("目标价上调至245美元。\n港股", SearchInfo(), null),
            ("报185.1港元。", SearchInfo(), null));

        // Assert
        Assert.Equal(3, updates.Count);
        var text = new StringBuilder();
        foreach (var update in updates)
        {
            text.Append(update.Text);
        }

        Assert.Equal(Answer, text.ToString());

        // the citations come with the first update only, onto its text
        var firstText = Assert.Single(updates[0].Contents.OfType<TextContent>());
        var citations = Citations(firstText);
        AssertSearchResultCitations(citations);
        Assert.All(citations, c => Assert.Null(c.AnnotatedRegions));
        Assert.All(updates.Skip(1), u => Assert.Empty(Citations(u.Contents)));
        Assert.Equal(2, Citations(updates.ToChatResponse().Messages[0].Contents).Count);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ChatClient_WebSearchResultsStreamWithoutTextYet_AreCitedOnADedicatedTextContentAsync(bool useVl)
    {
        // Arrange
        // the first chunk carries the search results but no text yet: prepend_search_result is on,
        // or a thinking model is still reasoning (multimodal endpoint)
        var options = new ChatOptions { Tools = [new HostedWebSearchTool()] };

        // Act
        var updates = await StreamWithWebSearchAsync(
            useVl,
            options,
            (null, SearchInfo(), "先想想"),
            ("摩根大通将", null, null),
            ("目标价上调。", null, null));

        // Assert
        var citationContent = Assert.Single(updates[0].Contents.OfType<TextContent>());
        Assert.Equal(string.Empty, citationContent.Text);
        Assert.Equal(string.Empty, updates[0].Text);
        AssertSearchResultCitations(Citations(citationContent));
        Assert.All(updates.Skip(1), u => Assert.Empty(Citations(u.Contents)));
        Assert.Equal("摩根大通将目标价上调。", updates.ToChatResponse().Messages[0].Text);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ChatClient_WebSearchResultsStreamWithCitationMarkers_AreCitedAfterTheAnswerAsync(bool useVl)
    {
        // Arrange
        var options = new ChatOptions { Tools = [WebSearchTool(new SearchOptions { EnableCitation = true })] };

        // Act
        // a marker may be split across chunks
        var updates = await StreamWithWebSearchAsync(
            useVl,
            options,
            ("摩根大通将目标价上调至245美元[", SearchInfo(), null),
            ("1]，为外资机构中的最高预测[ref_", SearchInfo(), null),
            ("1]。\n港股报185.1港元[2]，回落[无]，arr[3]不是引用。", SearchInfo(), null));

        // Assert
        Assert.Equal(4, updates.Count);
        Assert.All(updates[..^1], u => Assert.Empty(Citations(u.Contents)));

        // the citations follow the text, their regions index into the complete answer
        var answer = new StringBuilder();
        foreach (var update in updates[..^1])
        {
            answer.Append(update.Text);
        }

        Assert.Equal(AnswerWithMarkers, answer.ToString());
        var citationUpdate = updates[^1];
        Assert.Equal(string.Empty, citationUpdate.Text);
        var citationContent = Assert.Single(citationUpdate.Contents.OfType<TextContent>());
        var citations = Citations(citationContent);
        AssertSearchResultCitations(citations);
        AssertMarkerRegions(citations[0], answer.ToString(), "[1]", "[ref_1]");
        AssertMarkerRegions(citations[1], answer.ToString(), "[2]");
    }

    [Fact]
    public async Task ChatClient_TextCompletion_ToolCallWithTruncatedArguments_ReturnsFunctionCallWithExceptionAsync()
    {
        // Arrange
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetTextCompletionAsync(
                Arg.Any<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(
                Task.FromResult(
                    TextReplyWithToolCalls(
                        new ToolCall(
                            "call_truncated",
                            "function",
                            0,
                            new FunctionCall("GetWeather", "{\"location\": \"浙江省")))));
        var client = dashScopeClient.AsChatClient("qwen-plus");

        // Act
        var response = await client.GetResponseAsync([new ChatMessage(ChatRole.User, "杭州上海现在的天气如何？")]);

        // Assert
        var functionCall = Assert.Single(response.Messages[0].Contents.OfType<FunctionCallContent>());
        AssertUnparsableArguments(functionCall, "call_truncated", "GetWeather");
    }

    [Fact]
    public async Task ChatClient_TextCompletion_ToolCallWithEmptyArguments_ReturnsFunctionCallWithoutArgumentsAsync()
    {
        // Arrange
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetTextCompletionAsync(
                Arg.Any<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(
                Task.FromResult(
                    TextReplyWithToolCalls(
                        new ToolCall("call_no_arguments", "function", 0, new FunctionCall("GetTime", null)))));
        var client = dashScopeClient.AsChatClient("qwen-plus");

        // Act
        var response = await client.GetResponseAsync([new ChatMessage(ChatRole.User, "现在几点了？")]);

        // Assert
        var functionCall = Assert.Single(response.Messages[0].Contents.OfType<FunctionCallContent>());
        Assert.Equal("call_no_arguments", functionCall.CallId);
        Assert.Equal("GetTime", functionCall.Name);
        Assert.Null(functionCall.Arguments);
        Assert.Null(functionCall.Exception);
    }

    [Fact]
    public async Task
        ChatClient_MultimodalCompletion_ToolCallWithTruncatedArguments_ReturnsFunctionCallWithExceptionAsync()
    {
        // Arrange
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetMultimodalGenerationAsync(
                Arg.Any<ModelRequest<MultimodalInput, IMultimodalParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(
                Task.FromResult(
                    MultimodalReplyWithToolCalls(
                        new ToolCall(
                            "call_truncated",
                            "function",
                            0,
                            new FunctionCall("GetWeather", "{\"location\": \"浙江省")))));
        var client = dashScopeClient.AsChatClient("qwen-plus", true);

        // Act
        var response = await client.GetResponseAsync([new ChatMessage(ChatRole.User, "杭州上海现在的天气如何？")]);

        // Assert
        var functionCall = Assert.Single(response.Messages[0].Contents.OfType<FunctionCallContent>());
        AssertUnparsableArguments(functionCall, "call_truncated", "GetWeather");
    }

    [Fact]
    public async Task
        ChatClient_TextCompletionStream_ToolCallWithTruncatedArguments_ReturnsFunctionCallWithExceptionAsync()
    {
        // Arrange
        // the model ran out of tokens in the middle of the arguments, the stream ends without the closing quote and brace
        var chunks = new[]
        {
            TextStreamChunk(
                TextChatMessage.Assistant(
                    string.Empty,
                    toolCalls:
                    [
                        new ToolCall(
                            "call_truncated",
                            "function",
                            0,
                            new FunctionCall("GetWeather", "{\"location\": \""))
                    ])),
            TextStreamChunk(
                TextChatMessage.Assistant(
                    string.Empty,
                    toolCalls: [new ToolCall(string.Empty, "function", 0, new FunctionCall { Arguments = "浙江省" })]),
                "length"),
        };
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetTextCompletionStreamAsync(
                Arg.Any<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(chunks.ToAsyncEnumerable());
        var client = dashScopeClient.AsChatClient("qwen-plus");

        // Act
        var updates = await client
            .GetStreamingResponseAsync([new ChatMessage(ChatRole.User, "杭州上海现在的天气如何？")])
            .ToListAsync();

        // Assert
        var functionCall = Assert.Single(updates.SelectMany(u => u.Contents).OfType<FunctionCallContent>());
        AssertUnparsableArguments(functionCall, "call_truncated", "GetWeather");
    }

    [Fact]
    public async Task
        ChatClient_TextCompletionStream_ToolCallWithEmptyArguments_ReturnsFunctionCallWithoutArgumentsAsync()
    {
        // Arrange
        var chunks = new[]
        {
            TextStreamChunk(
                TextChatMessage.Assistant(
                    string.Empty,
                    toolCalls: [new ToolCall("call_no_arguments", "function", 0, new FunctionCall("GetTime", null))]),
                "tool_calls"),
        };
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetTextCompletionStreamAsync(
                Arg.Any<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(chunks.ToAsyncEnumerable());
        var client = dashScopeClient.AsChatClient("qwen-plus");

        // Act
        var updates = await client
            .GetStreamingResponseAsync([new ChatMessage(ChatRole.User, "现在几点了？")])
            .ToListAsync();

        // Assert
        var functionCall = Assert.Single(updates.SelectMany(u => u.Contents).OfType<FunctionCallContent>());
        Assert.Equal("call_no_arguments", functionCall.CallId);
        Assert.Equal("GetTime", functionCall.Name);
        Assert.Null(functionCall.Arguments);
        Assert.Null(functionCall.Exception);
    }

    [Fact]
    public async Task ChatClient_TextCompletionStream_WholeToolCallsWithoutIndex_KeepsCallsApartAsync()
    {
        // Arrange
        // the model streams whole calls instead of chunks: every call comes with its id and complete
        // arguments but no index, so they all land on the index 0
        var chunks = new[]
        {
            TextStreamChunk(
                TextChatMessage.Assistant(
                    string.Empty,
                    toolCalls:
                    [
                        new ToolCall(
                            "call_hangzhou",
                            "function",
                            0,
                            new FunctionCall("GetWeather", "{\"location\":\"浙江省杭州市\"}"))
                    ])),
            TextStreamChunk(
                TextChatMessage.Assistant(
                    string.Empty,
                    toolCalls:
                    [
                        new ToolCall(
                            "call_shanghai",
                            "function",
                            0,
                            new FunctionCall("GetWeather", "{\"location\":\"上海市\"}"))
                    ]),
                "tool_calls"),
        };
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetTextCompletionStreamAsync(
                Arg.Any<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(chunks.ToAsyncEnumerable());
        var client = dashScopeClient.AsChatClient("qwen-plus");

        // Act
        var functionCalls = await client
            .GetStreamingResponseAsync([new ChatMessage(ChatRole.User, "杭州上海现在的天气如何？")])
            .SelectMany(u => u.Contents)
            .OfType<FunctionCallContent>()
            .ToListAsync();

        // Assert
        Assert.Collection(
            functionCalls,
            f =>
            {
                Assert.Equal("call_hangzhou", f.CallId);
                Assert.Null(f.Exception);
                Assert.Equal("浙江省杭州市", f.Arguments!["location"]!.ToString());
            },
            f =>
            {
                Assert.Equal("call_shanghai", f.CallId);
                Assert.Null(f.Exception);
                Assert.Equal("上海市", f.Arguments!["location"]!.ToString());
            });
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ChatClient_ToolCalls_SerializedWithMicrosoftExtensionsAiDefaultsAsync(bool useVl)
    {
        // Arrange
        var textRequests = new List<ModelRequest<TextGenerationInput, ITextGenerationParameters>>();
        var multimodalRequests = new List<ModelRequest<MultimodalInput, IMultimodalParameters>>();
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetTextCompletionAsync(
                Arg.Do<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(textRequests.Add),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(Snapshots.MicrosoftExtensionsAi.SingleChatClientMessage.ResponseModel));
        dashScopeClient.Configure()
            .GetMultimodalGenerationAsync(
                Arg.Do<ModelRequest<MultimodalInput, IMultimodalParameters>>(multimodalRequests.Add),
                Arg.Any<CancellationToken>())
            .Returns(
                Task.FromResult(Snapshots.MicrosoftExtensionsAi.MultimodalMessageWithFullTokenUsage.ResponseModel));
        var client = dashScopeClient.AsChatClient("qwen-plus", new DashScopeChatClientOptions(UseVl: useVl));
        var arguments = new Dictionary<string, object?> { ["location"] = "浙江省杭州市" };
        var result = new
        {
            city = "浙江省杭州市",
            temperature = 18,
            day = DayOfWeek.Monday
        };
        var messages = new List<ChatMessage>
        {
            new()
            {
                Role = ChatRole.Assistant, Contents = { new FunctionCallContent("call_1", "GetWeather", arguments) }
            },
            new() { Role = ChatRole.Tool, Contents = { new FunctionResultContent("call_1", result) } },
        };

        // Act
        await client.GetResponseAsync(messages);

        // Assert
        string sentArguments;
        string sentResult;
        if (useVl)
        {
            var sentMessages = Assert.Single(multimodalRequests).Input.Messages!.ToList();
            sentArguments = sentMessages[0].ToolCalls![0].Function.Arguments!;
            sentResult = sentMessages[1].Content[0].Text!;
        }
        else
        {
            var sentMessages = Assert.Single(textRequests).Input.Messages!.ToList();
            sentArguments = sentMessages[0].ToolCalls![0].Function.Arguments!;
            sentResult = sentMessages[1].Content.Text;
        }

        // the defaults of Microsoft.Extensions.AI, which the OpenAI provider serializes with as well:
        // indented, non-ASCII text kept as it is, enums by name
        Assert.Equal(JsonSerializer.Serialize(arguments, AIJsonUtilities.DefaultOptions), sentArguments);
        Assert.Equal(JsonSerializer.Serialize(result, AIJsonUtilities.DefaultOptions), sentResult);
        Assert.Contains('\n', sentArguments);
        Assert.Contains("浙江省杭州市", sentArguments);
        Assert.Contains("\"day\": \"Monday\"", sentResult);
    }

    [Fact]
    public async Task
        ChatClient_TextCompletionWithJsonSchemaResponseFormat_OutsideWhitelist_FallsBackToJsonObjectAsync()
    {
        // Arrange
        var testCase = Snapshots.MicrosoftExtensionsAi.SingleChatClientMessage;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var actualRequests = new List<ModelRequest<TextGenerationInput, ITextGenerationParameters>>();
        dashScopeClient.Configure()
            .GetTextCompletionAsync(
                Arg.Do<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(actualRequests.Add),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(testCase.ResponseModel));
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);
        var schema = JsonDocument.Parse("{\"type\":\"object\"}").RootElement;

        // Act
        await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, testCase.RequestModel.Input.Messages!.First().Content)],
            new ChatOptions { ResponseFormat = ChatResponseFormat.ForJsonSchema(schema, "calculation") });

        // Assert
        var parameters = Assert.Single(actualRequests).Parameters;
        Assert.NotNull(parameters);
        Assert.Equal(DashScopeResponseFormat.JsonObject, parameters.ResponseFormat);
    }

    [Fact]
    public async Task ChatClient_TextCompletionWithJsonSchemaResponseFormatAndUseJsonSchema_MapsToJsonObjectAsync()
    {
        // Arrange
        var testCase = Snapshots.MicrosoftExtensionsAi.SingleChatClientMessage;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var actualRequests = new List<ModelRequest<TextGenerationInput, ITextGenerationParameters>>();
        dashScopeClient.Configure()
            .GetTextCompletionAsync(
                Arg.Do<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(actualRequests.Add),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(testCase.ResponseModel));
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);
        var schema = JsonDocument.Parse("{\"type\":\"object\"}").RootElement;

        // Act
        await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, testCase.RequestModel.Input.Messages!.First().Content)],
            new ChatOptions
            {
                ResponseFormat = ChatResponseFormat.ForJsonSchema(schema, "calculation"),
                AdditionalProperties = new AdditionalPropertiesDictionary { ["useJsonSchema"] = "true" }
            });

        // Assert
        var parameters = Assert.Single(actualRequests).Parameters;
        Assert.NotNull(parameters);
        Assert.Equal(
            DashScopeResponseFormat.JsonSchema(new DashScopeJsonSchema("calculation", schema)),
            parameters.ResponseFormat);
    }

    [Fact]
    public async Task
        ChatClient_MultimodalCompletionWithJsonSchemaResponseFormat_InsideWhitelist_MapsToJsonSchemaAsync()
    {
        // Arrange
        var testCase = Snapshots.MultimodalGeneration.JsonSchemaNoSse;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var actualRequests = new List<ModelRequest<MultimodalInput, IMultimodalParameters>>();
        dashScopeClient.Configure()
            .GetMultimodalGenerationAsync(
                Arg.Do<ModelRequest<MultimodalInput, IMultimodalParameters>>(actualRequests.Add),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(testCase.ResponseModel));
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);
        var schema = JsonDocument.Parse("{\"type\":\"object\"}").RootElement;

        // Act
        await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "请问 1+1 是多少？")],
            new ChatOptions { ResponseFormat = ChatResponseFormat.ForJsonSchema(schema, "calculation") });

        // Assert
        var parameters = Assert.Single(actualRequests).Parameters;
        Assert.NotNull(parameters);
        Assert.Equal(
            DashScopeResponseFormat.JsonSchema(new DashScopeJsonSchema("calculation", schema)),
            parameters.ResponseFormat);
    }

    [Fact]
    public async Task
        ChatClient_MultimodalCompletionWithJsonSchemaResponseFormatAndDisabledUseJsonSchema_MapsToJsonObjectAsync()
    {
        // Arrange
        var testCase = Snapshots.MultimodalGeneration.JsonSchemaNoSse;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var actualRequests = new List<ModelRequest<MultimodalInput, IMultimodalParameters>>();
        dashScopeClient.Configure()
            .GetMultimodalGenerationAsync(
                Arg.Do<ModelRequest<MultimodalInput, IMultimodalParameters>>(actualRequests.Add),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(testCase.ResponseModel));
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);
        var schema = JsonDocument.Parse("{\"type\":\"object\"}").RootElement;

        // Act
        await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "请问 1+1 是多少？")],
            new ChatOptions
            {
                ResponseFormat = ChatResponseFormat.ForJsonSchema(schema, "calculation"),
                AdditionalProperties = new AdditionalPropertiesDictionary { ["useJsonSchema"] = "false" }
            });

        // Assert
        var parameters = Assert.Single(actualRequests).Parameters;
        Assert.NotNull(parameters);
        Assert.Equal(DashScopeResponseFormat.JsonObject, parameters.ResponseFormat);
    }

    [Fact]
    public async Task ChatClient_TextCompletion_Usage_MapsAllTokenDetailsAsync()
    {
        // Arrange
        var testCase = Snapshots.MicrosoftExtensionsAi.TextMessageWithFullTokenUsage;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetTextCompletionAsync(
                Arg.Any<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(testCase.ResponseModel));
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);

        // Act
        var response = await client.GetResponseAsync(
            testCase.RequestModel.Input.Messages!.Select(m => new ChatMessage { RawRepresentation = m }),
            new ChatOptions
            {
                AdditionalProperties =
                    new AdditionalPropertiesDictionary { { "raw", testCase.RequestModel.Parameters } }
            });

        // Assert
        _ = dashScopeClient.Received().GetTextCompletionAsync(
            Arg.Is<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(m
                => m.IsEquivalent(testCase.RequestModel)),
            Arg.Any<CancellationToken>());
        var expected = testCase.ResponseModel.Usage!;
        var usage = response.Usage;
        Assert.NotNull(usage);
        Assert.Equal(expected.InputTokens, usage.InputTokenCount);
        Assert.Equal(expected.OutputTokens, usage.OutputTokenCount);
        Assert.Equal(expected.TotalTokens, usage.TotalTokenCount);
        Assert.Equal(expected.PromptTokensDetails!.CachedTokens, usage.CachedInputTokenCount);
        Assert.Equal(expected.OutputTokensDetails!.ReasoningTokens, usage.ReasoningTokenCount);
        Assert.Equal(
            (long)expected.OutputTokensDetails.TextTokens!,
            usage.AdditionalCounts!["OutputTokensDetails.TextTokens"]);
        Assert.Equal(expected.Plugins!.Search!.Count, usage.AdditionalCounts!["Plugins.Search.Count"]);
    }

    [Fact]
    public async Task ChatClient_MultimodalCompletion_Usage_MapsAllTokenDetailsAsync()
    {
        // Arrange
        var testCase = Snapshots.MicrosoftExtensionsAi.MultimodalMessageWithFullTokenUsage;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetMultimodalGenerationAsync(
                Arg.Any<ModelRequest<MultimodalInput, IMultimodalParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(testCase.ResponseModel));
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);

        // Act
        var response = await client.GetResponseAsync(
            testCase.RequestModel.Input.Messages!.Select(m => new ChatMessage { RawRepresentation = m }),
            new ChatOptions
            {
                AdditionalProperties = new AdditionalPropertiesDictionary
                {
                    { "raw", testCase.RequestModel.Parameters }, { "useVl", "true" }
                }
            });

        // Assert
        _ = dashScopeClient.Received().GetMultimodalGenerationAsync(
            Arg.Is<ModelRequest<MultimodalInput, IMultimodalParameters>>(m
                => m.IsEquivalent(testCase.RequestModel)),
            Arg.Any<CancellationToken>());
        var expected = testCase.ResponseModel.Usage!;
        var usage = response.Usage;
        Assert.NotNull(usage);
        Assert.Equal(expected.InputTokens, usage.InputTokenCount);
        Assert.Equal(expected.OutputTokens, usage.OutputTokenCount);
        Assert.Equal(expected.TotalTokens, usage.TotalTokenCount);
        Assert.Equal(expected.PromptTokensDetails!.CachedTokens, usage.CachedInputTokenCount);
        Assert.Equal(expected.OutputTokensDetails!.ReasoningTokens, usage.ReasoningTokenCount);
        Assert.Equal(
            (long)expected.InputTokensDetails!.ImageTokens!,
            usage.AdditionalCounts!["InputTokensDetails.ImageTokens"]);
        Assert.Equal(
            (long)expected.InputTokensDetails.TextTokens!,
            usage.AdditionalCounts!["InputTokensDetails.TextTokens"]);
        Assert.Equal(
            (long)expected.OutputTokensDetails.TextTokens!,
            usage.AdditionalCounts!["OutputTokensDetails.TextTokens"]);
    }

    [Fact]
    public async Task ChatClient_TextCompletionStream_Usage_OnlyReportedOnFinalChunkAsync()
    {
        // Arrange
        var testCase = Snapshots.MicrosoftExtensionsAi.TextMessageIncrementalWithCumulativeUsage;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetTextCompletionStreamAsync(
                Arg.Any<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(testCase.Response.ToAsyncEnumerable());
        var client = dashScopeClient.AsChatClient(testCase.Request.Model);

        // Act
        var updates = await client.GetStreamingResponseAsync(
            testCase.Request.Input.Messages!.Select(m => new ChatMessage { RawRepresentation = m }),
            new ChatOptions
            {
                AdditionalProperties = new AdditionalPropertiesDictionary { { "raw", testCase.Request.Parameters } }
            }).ToListAsync();

        // Assert - DashScope reports cumulative usage per chunk, only the final chunk carries it.
        var usageContents = updates.SelectMany(u => u.Contents.OfType<UsageContent>()).ToList();
        var expected = testCase.Response.Last().Usage!;
        var usage = Assert.Single(usageContents).Details;
        Assert.Equal(expected.InputTokens, usage.InputTokenCount);
        Assert.Equal(expected.OutputTokens, usage.OutputTokenCount);
        Assert.Equal(expected.TotalTokens, usage.TotalTokenCount);
        Assert.Equal(expected.PromptTokensDetails!.CachedTokens, usage.CachedInputTokenCount);
        Assert.Equal(expected.OutputTokensDetails!.ReasoningTokens, usage.ReasoningTokenCount);
    }

    [Fact]
    public async Task ChatClient_MultimodalCompletionStream_Usage_OnlyReportedOnFinalChunkAsync()
    {
        // Arrange
        var testCase = Snapshots.MicrosoftExtensionsAi.MultimodalMessageIncrementalWithCumulativeUsage;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetMultimodalGenerationStreamAsync(
                Arg.Any<ModelRequest<MultimodalInput, IMultimodalParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(testCase.Response.ToAsyncEnumerable());
        var client = dashScopeClient.AsChatClient(testCase.Request.Model);

        // Act
        var updates = await client.GetStreamingResponseAsync(
            testCase.Request.Input.Messages!.Select(m => new ChatMessage { RawRepresentation = m }),
            new ChatOptions
            {
                AdditionalProperties = new AdditionalPropertiesDictionary
                {
                    { "raw", testCase.Request.Parameters }, { "useVl", "true" }
                }
            }).ToListAsync();

        // Assert
        var usageContents = updates.SelectMany(u => u.Contents.OfType<UsageContent>()).ToList();
        var expected = testCase.Response.Last().Usage!;
        var usage = Assert.Single(usageContents).Details;
        Assert.Equal(expected.InputTokens, usage.InputTokenCount);
        Assert.Equal(expected.OutputTokens, usage.OutputTokenCount);
        Assert.Equal(expected.TotalTokens, usage.TotalTokenCount);
        Assert.Equal(expected.OutputTokensDetails!.ReasoningTokens, usage.ReasoningTokenCount);
        Assert.NotNull(updates[0].MessageId);
    }

    [Fact]
    public async Task ChatClient_TextCompletionWithInstructions_PrependsSystemMessageAsync()
    {
        // Arrange
        var testCase = Snapshots.MicrosoftExtensionsAi.TextMessageWithInstructions;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetTextCompletionAsync(
                Arg.Any<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(testCase.ResponseModel));
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);

        // Act
        await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "hello")],
            new ChatOptions { Instructions = "你是一个专业翻译助手" });

        // Assert
        _ = dashScopeClient.Received().GetTextCompletionAsync(
            Arg.Is<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(m
                => m.IsEquivalent(testCase.RequestModel)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ChatClient_MultimodalCompletionWithInstructions_PrependsSystemMessageAsync()
    {
        // Arrange
        var testCase = Snapshots.MicrosoftExtensionsAi.MultimodalMessageWithInstructions;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetMultimodalGenerationAsync(
                Arg.Any<ModelRequest<MultimodalInput, IMultimodalParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(testCase.ResponseModel));
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);

        // Act
        await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "hello")],
            new ChatOptions { Instructions = "你是一个专业翻译助手" });

        // Assert
        _ = dashScopeClient.Received().GetMultimodalGenerationAsync(
            Arg.Is<ModelRequest<MultimodalInput, IMultimodalParameters>>(m
                => m.IsEquivalent(testCase.RequestModel)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ChatClient_TextCompletionWithBlankInstructions_NoSystemMessageAsync()
    {
        // Arrange
        var testCase = Snapshots.MicrosoftExtensionsAi.TextMessageWithInstructions;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var actualRequests = new List<ModelRequest<TextGenerationInput, ITextGenerationParameters>>();
        dashScopeClient.Configure()
            .GetTextCompletionAsync(
                Arg.Do<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(actualRequests.Add),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(testCase.ResponseModel));
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);

        // Act
        await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "hello")],
            new ChatOptions { Instructions = "  " });

        // Assert
        var messages = Assert.Single(actualRequests).Input.Messages!;
        var message = Assert.Single(messages);
        Assert.Equal("user", message.Role);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task ChatClient_DeveloperRoleMessage_IsSentAsSystemMessageAsync(bool useVl, bool streaming)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient("qwen-plus", new DashScopeChatClientOptions(UseVl: useVl));
        var messages = new List<ChatMessage>
        {
            new(new ChatRole("developer"), "你是一个专业翻译助手"),
            new(ChatRole.User, "hello")
        };

        // Act
        // the DashScope API knows no developer role, the message goes out as a system message
        Func<Task> act = streaming ? StreamAsync : () => client.GetResponseAsync(messages);
        await act();

        // Assert
        if (useVl)
        {
            var sent = Assert.Single(multimodalRequests).Input.Messages!.ToList();
            Assert.Equal(new[] { "system", "user" }, sent.Select(m => m.Role).ToList());
            Assert.Equal("你是一个专业翻译助手", Assert.Single(sent[0].Content).Text);
            Assert.Empty(textRequests);
        }
        else
        {
            var sent = Assert.Single(textRequests).Input.Messages!.ToList();
            Assert.Equal(new[] { "system", "user" }, sent.Select(m => m.Role).ToList());
            Assert.Equal("你是一个专业翻译助手", sent[0].Content.Text);
            Assert.Empty(multimodalRequests);
        }

        async Task StreamAsync()
        {
            await client.GetStreamingResponseAsync(messages).ToListAsync();
        }
    }

    [Fact]
    public async Task ChatClient_PdfInDeveloperMessageOnMultimodalEndpoint_ThrowsAsync()
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient("qwen3.8-flash");
        var messages = new List<ChatMessage>
        {
            new(
                new ChatRole("developer"),
                new List<AIContent>
                {
                    new DataContent("document"u8.ToArray(), "application/pdf"), new TextContent("总结这个文件")
                })
        };

        // Act
        var exception =
            await Assert.ThrowsAsync<NotSupportedException>(() => client.GetResponseAsync(messages));

        // Assert
        // a developer message is a system message to the service, which reads a PDF from a user message only
        Assert.Contains("user message", exception.Message);
        Assert.Empty(textRequests);
        Assert.Empty(multimodalRequests);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task ChatClient_UnsupportedRole_ThrowsAsync(bool useVl, bool streaming)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient("qwen-plus", new DashScopeChatClientOptions(UseVl: useVl));
        var messages = new List<ChatMessage> { new(new ChatRole("function"), "好的"), new(ChatRole.User, "hello") };

        // Act
        Func<Task> act = streaming ? StreamAsync : () => client.GetResponseAsync(messages);
        var exception = await Assert.ThrowsAsync<NotSupportedException>(act);

        // Assert
        Assert.Contains("function", exception.Message);
        Assert.Empty(textRequests);
        Assert.Empty(multimodalRequests);

        async Task StreamAsync()
        {
            await client.GetStreamingResponseAsync(messages).ToListAsync();
        }
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task ChatClient_AuthorName_IsDroppedAsync(bool useVl, bool streaming)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient("qwen-plus", new DashScopeChatClientOptions(UseVl: useVl));
        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, "你是一个专业翻译助手") { AuthorName = "translator" },
            new(ChatRole.User, "你好") { AuthorName = "张三" },
            new(ChatRole.Assistant, "Hello") { AuthorName = "Alice" },
            new(ChatRole.User, "早上好")
        };

        // Act
        Func<Task> act = streaming ? StreamAsync : () => client.GetResponseAsync(messages);
        await act();

        // Assert
        // the DashScope API has no name for a message, the author names are left out; they used to
        // go out as the tool call id on the text generation endpoint
        string[] texts = ["你是一个专业翻译助手", "你好", "Hello", "早上好"];
        if (useVl)
        {
            var sent = Assert.Single(multimodalRequests).Input.Messages!.ToList();
            Assert.Equal(new[] { "system", "user", "assistant", "user" }, sent.Select(m => m.Role).ToList());
            Assert.Equal(texts, sent.Select(m => Assert.Single(m.Content).Text).ToList());
            Assert.All(sent, m => Assert.Null(m.ToolCallId));
            Assert.Empty(textRequests);
        }
        else
        {
            var sent = Assert.Single(textRequests).Input.Messages!.ToList();
            Assert.Equal(new[] { "system", "user", "assistant", "user" }, sent.Select(m => m.Role).ToList());
            Assert.Equal(texts, sent.Select(m => m.Content.Text).ToList());
            Assert.All(sent, m => Assert.Null(m.ToolCallId));
            Assert.Empty(multimodalRequests);
        }

        async Task StreamAsync()
        {
            await client.GetStreamingResponseAsync(messages).ToListAsync();
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ChatClient_RoleInUpperCase_IsSentInLowerCaseAsync(bool useVl)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient("qwen-plus", new DashScopeChatClientOptions(UseVl: useVl));
        var messages = new List<ChatMessage>
        {
            new(new ChatRole("System"), "你是一个专业翻译助手"),
            new(new ChatRole("USER"), "hello"),
            new(new ChatRole("Assistant"), "hi"),
            new(new ChatRole("Tool"), new List<AIContent> { new FunctionResultContent("call_1", "ok") }),
            new(new ChatRole("User"), "hello")
        };

        // Act
        await client.GetResponseAsync(messages);

        // Assert
        // the service matches the role case sensitively
        string[] expected = ["system", "user", "assistant", "tool", "user"];
        if (useVl)
        {
            Assert.Equal(expected, Assert.Single(multimodalRequests).Input.Messages!.Select(m => m.Role).ToList());
            Assert.Empty(textRequests);
        }
        else
        {
            Assert.Equal(expected, Assert.Single(textRequests).Input.Messages!.Select(m => m.Role).ToList());
            Assert.Empty(multimodalRequests);
        }
    }

    [Theory]
    [InlineData("qwen3.5-plus")]
    [InlineData("qwen3.6-flash")]
    [InlineData("qwen3.7-plus")]
    [InlineData("qwen3.7-flash")]
    [InlineData("qwen3.7-max-2026-06-08")]
    [InlineData("qwen3.8-2.4t-a95b")]
    [InlineData("qwen3.8-max")]
    [InlineData("qwen3.8-omni-flash")]
    [InlineData("qwen4-max")]
    [InlineData("qwen3-vl-plus")]
    [InlineData("gui-plus")]
    [InlineData("deepseek-v4.1-flash")]
    [InlineData("kimi-k2.6")]
    [InlineData("kimi-k3")]
    [InlineData("qwen-audio-turbo")]
    [InlineData("qwen-audio-turbo-latest")]
    public async Task ChatClient_MultimodalWhitelistedModel_CallsMultimodalEndpointAsync(string model)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient(model);

        // Act
        await client.GetResponseAsync("hello");
        await client.GetStreamingResponseAsync("hello").ToListAsync();

        // Assert
        Assert.Empty(textRequests);
        Assert.Equal(2, multimodalRequests.Count);
        Assert.All(multimodalRequests, r => Assert.Equal(model, r.Model));
    }

    [Theory]
    [InlineData("qwen3.7-max")]
    [InlineData("qwen3.7-max-2026-05-20")]
    [InlineData("qwen-plus")]
    [InlineData("qwen-max")]
    [InlineData("qwen-doc-turbo")]
    [InlineData("deepseek-v4-pro")]
    [InlineData("glm-5.3")]
    [InlineData("ZHIPU/GLM-5.3")]
    [InlineData("xiaomi/mimo-v2.6-pro-ultraspeed")]
    public async Task ChatClient_TextOnlyModel_CallsTextGenerationEndpointAsync(string model)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient(model);

        // Act
        await client.GetResponseAsync("hello");
        await client.GetStreamingResponseAsync("hello").ToListAsync();

        // Assert
        Assert.Equal(2, textRequests.Count);
        Assert.Empty(multimodalRequests);
        Assert.All(textRequests, r => Assert.Equal(model, r.Model));
    }

    [Theory]
    [InlineData("qwen-max", "qwen3.7-plus", true)]
    [InlineData("qwen3.7-plus", "qwen-max", false)]
    public async Task ChatClient_ModelIdInOptions_RoutesByTheModelOfTheRequestAsync(
        string clientModel,
        string requestModel,
        bool multimodal)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient(clientModel);

        // Act
        await client.GetResponseAsync("hello", new ChatOptions { ModelId = requestModel });

        // Assert
        Assert.Equal(multimodal ? 0 : 1, textRequests.Count);
        Assert.Equal(multimodal ? 1 : 0, multimodalRequests.Count);
    }

    [Theory]
    [InlineData("qwen-max", true, null, true)]
    [InlineData("qwen3.7-plus", false, null, false)]
    [InlineData("qwen-max", null, "true", true)]
    [InlineData("qwen3.7-plus", null, "false", false)]
    [InlineData("qwen-max", true, "false", false)]
    public async Task ChatClient_UseVl_OverridesMultimodalWhitelistAsync(
        string model,
        bool? useVl,
        string? useVlProperty,
        bool multimodal)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        // null leaves the endpoint to the whitelist, the argument is left out then
        var client = useVl.HasValue
            ? dashScopeClient.AsChatClient(model, useVl.Value)
            : dashScopeClient.AsChatClient(model);
        var options = new ChatOptions();
        if (useVlProperty != null)
        {
            options.AdditionalProperties = new AdditionalPropertiesDictionary { ["useVl"] = useVlProperty };
        }

        // Act
        await client.GetResponseAsync("hello", options);

        // Assert
        Assert.Equal(multimodal ? 0 : 1, textRequests.Count);
        Assert.Equal(multimodal ? 1 : 0, multimodalRequests.Count);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ChatClient_NullOptions_DecidesTheEndpointByTheModelAsync(bool useConstructor)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);

        // the null literal goes to the options overload, it is no longer ambiguous with useVl
        IChatClient CreateClient(string model)
            => useConstructor
                ? new DashScopeChatClient(dashScopeClient, model)
                : dashScopeClient.AsChatClient(model);

        // Act
        await CreateClient("qwen3.8-max").GetResponseAsync("hello");
        await CreateClient("qwen3.7-max").GetResponseAsync("hello");

        // Assert
        // the defaults: the endpoint follows the whitelist and no model is looked up
        Assert.Single(textRequests);
        Assert.Single(multimodalRequests);
        _ = dashScopeClient.DidNotReceive().ListModelsAsync(Arg.Any<string?>(), Arg.Any<string?>(), Arg.Any<string?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<int?>(), Arg.Any<string?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<int?>(), Arg.Any<int?>(), Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData("qwen3.7-max")]
    [InlineData("deepseek-v4-pro")]
    [InlineData("glm-5.3")]
    [InlineData("tongyi-xiaomi-analysis-pro")]
    [InlineData("qwen3.7-plus")]
    [InlineData("kimi-k2.6")]
    public async Task ChatClient_WhitelistedModel_MapsMaxOutputTokensToMaxCompletionTokensAsync(string model)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient(model);
        var options = new ChatOptions { MaxOutputTokens = 1500 };

        // Act
        await client.GetResponseAsync("hello", options);
        await client.GetStreamingResponseAsync("hello", options).ToListAsync();

        // Assert
        var limits = textRequests.Select(r => (IMaxTokenParameter?)r.Parameters)
            .Concat(multimodalRequests.Select(r => (IMaxTokenParameter?)r.Parameters)).ToList();
        Assert.Equal(2, limits.Count);
        Assert.All(
            limits,
            limit =>
            {
                Assert.Equal(1500, limit!.MaxCompletionTokens);
                Assert.Null(limit.MaxTokens);
            });
    }

    [Theory]
    [InlineData("qwen-max")]
    [InlineData("qwen-plus")]
    [InlineData("qwen3-vl-plus")]
    [InlineData("gui-plus")]
    [InlineData("ZHIPU/GLM-5.3")]
    [InlineData("xiaomi/mimo-v2.6-pro-ultraspeed")]
    public async Task ChatClient_ModelOutsideWhitelist_MapsMaxOutputTokensToMaxTokensAsync(string model)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient(model);
        var options = new ChatOptions { MaxOutputTokens = 1500 };

        // Act
        await client.GetResponseAsync("hello", options);
        await client.GetStreamingResponseAsync("hello", options).ToListAsync();

        // Assert
        var limits = textRequests.Select(r => (IMaxTokenParameter?)r.Parameters)
            .Concat(multimodalRequests.Select(r => (IMaxTokenParameter?)r.Parameters)).ToList();
        Assert.Equal(2, limits.Count);
        Assert.All(
            limits,
            limit =>
            {
                Assert.Equal(1500, limit!.MaxTokens);
                Assert.Null(limit.MaxCompletionTokens);
            });
    }

    [Theory]
    [InlineData("qwen-max", "true")]
    [InlineData("qwen3.7-plus", "false")]
    public async Task ChatClient_UseMaxCompletionTokens_OverridesWhitelistAsync(
        string model,
        string useMaxCompletionTokens)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient(model);
        var options = new ChatOptions
        {
            MaxOutputTokens = 1500,
            AdditionalProperties =
                new AdditionalPropertiesDictionary { ["useMaxCompletionTokens"] = useMaxCompletionTokens }
        };

        // Act
        await client.GetResponseAsync("hello", options);

        // Assert
        var limit = Assert.Single(
            textRequests.Select(r => (IMaxTokenParameter?)r.Parameters)
                .Concat(multimodalRequests.Select(r => (IMaxTokenParameter?)r.Parameters)));
        Assert.Equal(useMaxCompletionTokens == "true" ? 1500 : null, limit!.MaxCompletionTokens);
        Assert.Equal(useMaxCompletionTokens == "true" ? null : 1500, limit.MaxTokens);
    }

    [Theory]
    [InlineData("qwen3.7-plus", new[] { "TG" }, "aliyun-bailian", false)]
    [InlineData("qwen9-plus", new[] { "TG", "VU" }, "aliyun-bailian", true)]
    [InlineData("qwen9-omni", new[] { "Multimodal-Omni" }, "aliyun-bailian", true)]
    [InlineData("xiaomi/mimo-v2.6-pro-ultraspeed", new[] { "TG", "VU" }, "xiaomi", false)]
    public async Task ChatClient_AutoSyncModelList_LookedUpModel_OverridesWhitelistAsync(
        string model,
        string[] capabilities,
        string inferenceProvider,
        bool multimodal)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        // qwen3.7-plus is a multimodal model for the whitelist and a text model for the list, the
        // other models are unknown to the whitelist
        ConfigureModelList(dashScopeClient, CreateModel(model, capabilities, inferenceProvider));
        var client = CreateAutoSyncClient(dashScopeClient, model);

        // Act
        await client.GetResponseAsync("hello");
        await client.GetStreamingResponseAsync("hello").ToListAsync();

        // Assert
        Assert.Equal(multimodal ? 0 : 2, textRequests.Count);
        Assert.Equal(multimodal ? 2 : 0, multimodalRequests.Count);
        // the model is looked up once, then it comes from the cache
        _ = dashScopeClient.Received(1).ListModelsAsync(Arg.Any<string?>(), Arg.Is<string?>(m => m == model), Arg.Any<string?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<int?>(), Arg.Any<string?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<int?>(), Arg.Any<int?>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ChatClient_AutoSyncModelList_ModelNotListed_FallsBackToWhitelistAsync()
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        // qwen3.7-max is a text model for the whitelist, the page holds another (multimodal) model only
        ConfigureModelList(dashScopeClient, CreateModel("qwen4-max", ["TG", "VU"]));
        var client = CreateAutoSyncClient(dashScopeClient, "qwen3.7-max");

        // Act
        await client.GetResponseAsync("hello");

        // Assert
        Assert.Single(textRequests);
        Assert.Empty(multimodalRequests);
    }

    [Fact]
    public async Task ChatClient_AutoSyncModelList_LookupFails_FallsBackToWhitelistAsync()
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        dashScopeClient.Configure()
            .ListModelsAsync(Arg.Any<string?>(), Arg.Any<string?>(), Arg.Any<string?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<int?>(), Arg.Any<string?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<int?>(), Arg.Any<int?>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<DashScopeModelList>(new HttpRequestException("the model list is down")));
        var client = CreateAutoSyncClient(dashScopeClient, "qwen3.7-plus");

        // Act
        var response = await client.GetResponseAsync("hello");

        // Assert
        // the failed lookup costs nothing but the fallback: the request goes on
        Assert.NotNull(response);
        Assert.Empty(textRequests);
        Assert.Single(multimodalRequests);
    }

    [Fact]
    public async Task ChatClient_AutoSyncModelList_Off_NeverLooksUpAsync()
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out _, out _);
        var client = dashScopeClient.AsChatClient("qwen3.7-plus", new DashScopeChatClientOptions());

        // Act
        await client.GetResponseAsync("hello");

        // Assert
        _ = dashScopeClient.DidNotReceive().ListModelsAsync(Arg.Any<string?>(), Arg.Any<string?>(), Arg.Any<string?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<int?>(), Arg.Any<string?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<int?>(), Arg.Any<int?>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ChatClient_AutoSyncModelList_EachModelIsLookedUpOnceAsync()
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        // the service answers every lookup with the same page, the model of the request is picked out of it
        ConfigureModelList(
            dashScopeClient,
            CreateModel("qwen3.7-plus", ["TG"]),
            CreateModel("qwen9-omni", ["Multimodal-Omni"]));
        var client = CreateAutoSyncClient(dashScopeClient, "qwen3.7-plus");

        // Act
        await client.GetResponseAsync("hello");
        await client.GetResponseAsync("hello");
        await client.GetResponseAsync("hello", new ChatOptions { ModelId = "qwen9-omni" });
        await client.GetResponseAsync("hello", new ChatOptions { ModelId = "qwen9-omni" });

        // Assert
        Assert.Equal(2, textRequests.Count);
        Assert.Equal(2, multimodalRequests.Count);
        _ = dashScopeClient.Received(1).ListModelsAsync(Arg.Any<string?>(), Arg.Is<string?>(m => m == "qwen3.7-plus"), Arg.Any<string?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<int?>(), Arg.Any<string?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<int?>(), Arg.Any<int?>(), Arg.Any<CancellationToken>());
        _ = dashScopeClient.Received(1).ListModelsAsync(Arg.Any<string?>(), Arg.Is<string?>(m => m == "qwen9-omni"), Arg.Any<string?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<int?>(), Arg.Any<string?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<int?>(), Arg.Any<int?>(), Arg.Any<CancellationToken>());
        _ = dashScopeClient.Received(2).ListModelsAsync(Arg.Any<string?>(), Arg.Any<string?>(), Arg.Any<string?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<int?>(), Arg.Any<string?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<int?>(), Arg.Any<int?>(), Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(true, null, true)]
    [InlineData(false, null, false)]
    [InlineData(null, "true", true)]
    [InlineData(null, "false", false)]
    [InlineData(true, "false", false)]
    [InlineData(false, "true", true)]
    public async Task ChatClient_AutoSyncModelList_UseVl_OverridesTheModelListAsync(
        bool? useVl,
        string? useVlProperty,
        bool multimodal)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        // the list says qwen3.7-plus is a text model, the whitelist and the overrides decide otherwise here
        ConfigureModelList(dashScopeClient, CreateModel("qwen3.7-plus", ["TG"]));
        var client = CreateAutoSyncClient(
            dashScopeClient,
            "qwen3.7-plus",
            new DashScopeChatClientOptions(useVl, AutoSyncModelList: true));
        var options = new ChatOptions();
        if (useVlProperty != null)
        {
            options.AdditionalProperties = new AdditionalPropertiesDictionary { ["useVl"] = useVlProperty };
        }

        // Act
        await client.GetResponseAsync("hello", options);

        // Assert
        Assert.Equal(multimodal ? 0 : 1, textRequests.Count);
        Assert.Equal(multimodal ? 1 : 0, multimodalRequests.Count);
        // the endpoint is already decided, no model is looked up
        _ = dashScopeClient.DidNotReceive().ListModelsAsync(Arg.Any<string?>(), Arg.Any<string?>(), Arg.Any<string?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<int?>(), Arg.Any<string?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<int?>(), Arg.Any<int?>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ChatClient_AutoSyncModelList_CorrectedModel_CallsMultimodalEndpointWithoutLookupAsync()
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        // the service lists the model with the text capability only, the multimodal endpoint serves it
        ConfigureModelList(dashScopeClient, CreateModel("qwen3.8-2.4t-a95b", ["TG"]));
        var client = CreateAutoSyncClient(dashScopeClient, "qwen3.8-2.4t-a95b");

        // Act
        await client.GetResponseAsync("hello");

        // Assert
        Assert.Empty(textRequests);
        Assert.Single(multimodalRequests);
        _ = dashScopeClient.DidNotReceive().ListModelsAsync(Arg.Any<string?>(), Arg.Any<string?>(), Arg.Any<string?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<int?>(), Arg.Any<string?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<int?>(), Arg.Any<int?>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ChatClient_AutoSyncModelList_LookupsAreSharedByTheChatClientsOfTheProcessAsync()
    {
        // Arrange
        var first = CreateEndpointRecordingClient(out _, out var firstMultimodalRequests);
        ConfigureModelList(first, CreateModel("process-shared-model", ["Multimodal-Omni"]));
        // the second client knows nothing about the model, a lookup of its own would find nothing
        var second = CreateEndpointRecordingClient(out _, out var secondMultimodalRequests);

        // Act
        await first.AsChatClient("process-shared-model", new DashScopeChatClientOptions(AutoSyncModelList: true))
            .GetResponseAsync("hello");
        await second.AsChatClient("process-shared-model", new DashScopeChatClientOptions(AutoSyncModelList: true))
            .GetResponseAsync("hello");

        // Assert
        // both requests take the endpoint of the first lookup
        Assert.Single(firstMultimodalRequests);
        Assert.Single(secondMultimodalRequests);
        _ = first.Received(1).ListModelsAsync(Arg.Any<string?>(), Arg.Any<string?>(), Arg.Any<string?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<int?>(), Arg.Any<string?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<int?>(), Arg.Any<int?>(), Arg.Any<CancellationToken>());
        _ = second.DidNotReceive().ListModelsAsync(Arg.Any<string?>(), Arg.Any<string?>(), Arg.Any<string?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<int?>(), Arg.Any<string?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<int?>(), Arg.Any<int?>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ChatClient_HostedFileContent_BecomesAFileMessageBeforeTheMessageStreamAsync()
    {
        // Arrange
        // a real capture: one system message holding both file ids, then the question
        var testCase = Snapshots.TextGeneration.MessageFormat.ConversationMessageWithFilesIncremental;
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);
        var messages = new List<ChatMessage>
        {
            new(
                ChatRole.User,
                new List<AIContent>
                {
                    new HostedFileContent("file-fe-WTTG89tIUTd4ByqP3K48R3bn"),
                    new HostedFileContent("file-fe-l92iyRvJm9vHCCfonLckf1o2"),
                    new TextContent("这两个文件是相同的吗？")
                })
        };

        // Act
        var response = client.GetStreamingResponseAsync(
            messages,
            new ChatOptions
            {
                AdditionalProperties =
                    new AdditionalPropertiesDictionary { { "raw", testCase.RequestModel.Parameters } }
            });
        var text = new StringBuilder();
        await foreach (var update in response)
        {
            text.Append(update.Text);
        }

        // Assert
        _ = dashScopeClient.Received(1).GetTextCompletionStreamAsync(
            Arg.Is<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(m
                => m.IsEquivalent(testCase.RequestModel)),
            Arg.Any<CancellationToken>());
        Assert.Empty(multimodalRequests);
        Assert.Single(textRequests);
        Assert.Equal(
            Snapshots.MicrosoftExtensionsAi.SingleChatClientMessage.ResponseModel.Output.Choices![0].Message.Content,
            text.ToString());
    }

    [Fact]
    public async Task ChatClient_HostedFileContent_BecomesAFileMessageBeforeTheMessageAsync()
    {
        // Arrange
        var testCase = Snapshots.MicrosoftExtensionsAi.TextMessageWithHostedFile;
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);

        // Act
        await client.GetResponseAsync(
            new List<ChatMessage>
            {
                new(
                    ChatRole.User,
                    new List<AIContent> { new HostedFileContent(HostedFileId), new TextContent("这篇文章讲了什么？") })
            });

        // Assert
        _ = dashScopeClient.Received(1).GetTextCompletionAsync(
            Arg.Is<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(m
                => m.IsEquivalent(testCase.RequestModel)),
            Arg.Any<CancellationToken>());
        Assert.Empty(multimodalRequests);
        Assert.Single(textRequests);
    }

    [Fact]
    public async Task ChatClient_HostedFileContentInSystemMessage_BecomesAFileMessageBeforeItAsync()
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out _);
        var client = dashScopeClient.AsChatClient("qwen-long");

        // Act
        await client.GetResponseAsync(
        [
            new ChatMessage(
                ChatRole.System,
                new List<AIContent>
                {
                    new TextContent("You are a helpful assistant."), new HostedFileContent(HostedFileId)
                }),
            new ChatMessage(ChatRole.User, "这篇文章讲了什么？")
        ]);

        // Assert
        Assert.Equivalent(
            new ModelRequest<TextGenerationInput, ITextGenerationParameters>
            {
                Model = "qwen-long",
                Input = new TextGenerationInput
                {
                    Messages = new List<TextChatMessage>
                    {
                        TextChatMessage.File(HostedFileId),
                        TextChatMessage.System("You are a helpful assistant."),
                        TextChatMessage.User("这篇文章讲了什么？")
                    }
                },
                Parameters = new TextGenerationParameters { ResultFormat = "message" }
            },
            Assert.Single(textRequests));
    }

    [Theory]
    [InlineData("qwen-long")]
    [InlineData("qwen3.8-flash")]
    public async Task ChatClient_HostedFileContentInAssistantMessage_IsDroppedAsync(string model)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient(model);

        // Act
        await client.GetResponseAsync(
        [
            new ChatMessage(
                ChatRole.Assistant,
                new List<AIContent> { new HostedFileContent(HostedFileId), new TextContent("已上传") }),
            new ChatMessage(ChatRole.User, "继续")
        ]);

        // Assert
        // the file is referenced by the message that introduced it, an assistant message has no file part
        if (model.StartsWith("qwen3.8"))
        {
            var sent = Assert.Single(multimodalRequests).Input.Messages!.ToList();
            Assert.Equal("已上传", Assert.Single(sent.First().Content).Text);
            Assert.Equal("继续", Assert.Single(sent.Last().Content).Text);
            Assert.Empty(textRequests);
        }
        else
        {
            var sent = Assert.Single(textRequests).Input.Messages!.ToList();
            Assert.Equal("已上传", sent.First().Content.Text);
            Assert.Equal("继续", sent.Last().Content.Text);
            Assert.Empty(multimodalRequests);
        }
    }

    [Theory]
    [InlineData("qwen3.8-flash", null, false)]
    [InlineData("qwen3.8-flash", null, true)]
    [InlineData("qwen-long", true, false)]
    public async Task ChatClient_HostedFileContentOnMultimodalEndpoint_ThrowsAsync(
        string model,
        bool? useVl,
        bool streaming)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient(model, new DashScopeChatClientOptions(UseVl: useVl));
        var messages = new List<ChatMessage>
        {
            new(
                ChatRole.User,
                new List<AIContent> { new HostedFileContent(HostedFileId), new TextContent("总结这个文件") })
        };

        // Act
        // the multimodal generation endpoint accepts the message and ignores the file
        Func<Task> act = streaming
            ? () => StreamAsync()
            : () => client.GetResponseAsync(messages);
        var exception = await Assert.ThrowsAsync<NotSupportedException>(act);

        // Assert
        Assert.Contains("HostedFileContent", exception.Message);
        Assert.Empty(textRequests);
        Assert.Empty(multimodalRequests);

        async Task StreamAsync()
        {
            await client.GetStreamingResponseAsync(messages).ToListAsync();
        }
    }

    [Theory]
    // the text generation endpoint reads no document inline, neither a PDF nor any other one
    [InlineData("qwen-plus", false, "application/pdf", false, false)]
    [InlineData("qwen-plus", true, "application/pdf", true, false)]
    [InlineData(
        "qwen-plus",
        false,
        "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        false,
        false)]
    // the multimodal generation endpoint reads a PDF only, and from a user message only
    [InlineData(
        "qwen3.8-flash",
        false,
        "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        true,
        false)]
    [InlineData("qwen3.8-flash", true, "text/plain", false, false)]
    [InlineData("qwen3.8-flash", false, "application/pdf", false, true)]
    public async Task ChatClient_InlineDocument_ThrowsAsync(
        string model,
        bool streaming,
        string mediaType,
        bool byUrl,
        bool inSystemMessage)
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient(model);
        AIContent document = byUrl
            ? new UriContent(new Uri("https://example.com/doc"), mediaType)
            : new DataContent("document"u8.ToArray(), mediaType);
        var role = inSystemMessage ? ChatRole.System : ChatRole.User;
        var messages = new List<ChatMessage> { new(role, new List<AIContent> { document, new TextContent("总结这个文件") }) };

        // Act
        Func<Task> act = streaming
            ? () => StreamAsync()
            : () => client.GetResponseAsync(messages);
        var exception = await Assert.ThrowsAsync<NotSupportedException>(act);

        // Assert
        Assert.Contains(inSystemMessage ? "user message" : mediaType, exception.Message);
        Assert.Empty(textRequests);
        Assert.Empty(multimodalRequests);

        async Task StreamAsync()
        {
            await client.GetStreamingResponseAsync(messages).ToListAsync();
        }
    }

    [Fact]
    public async Task ChatClient_PdfBytes_BecomeAFileDataContentStreamAsync()
    {
        // Arrange
        // a real capture: the bytes of the pdf travel as a data uri with their name
        var testCase = Snapshots.MultimodalGeneration.PdfBase64Sse;
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out _);
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);
        var pdf = await File.ReadAllBytesAsync(
            Path.Combine("RawHttpData", "multimodal-generation-pdf-base64-sse.input.pdf"));
        var messages = new List<ChatMessage>
        {
            new(
                ChatRole.User,
                new List<AIContent>
                {
                    new DataContent(pdf, "application/pdf") { Name = "report.pdf" },
                    new TextContent(testCase.RequestModel.Input.Messages!.First().Content[1].Text)
                })
        };

        // Act
        await client.GetStreamingResponseAsync(messages, WithRawParameters(testCase.RequestModel.Parameters!))
            .ToListAsync();

        // Assert
        _ = dashScopeClient.Received(1).GetMultimodalGenerationStreamAsync(
            Arg.Is<ModelRequest<MultimodalInput, IMultimodalParameters>>(m => m.IsEquivalent(testCase.RequestModel)),
            Arg.Any<CancellationToken>());
        Assert.Empty(textRequests);
    }

    [Fact]
    public async Task ChatClient_PdfUrl_BecomesAFileUrlContentAsync()
    {
        // Arrange
        // a real capture: the public url of the pdf travels as file_url
        var testCase = Snapshots.MultimodalGeneration.PdfUrlSse;
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out _);
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);
        var contents = testCase.RequestModel.Input.Messages!.First().Content;
        var messages = new List<ChatMessage>
        {
            new(
                ChatRole.User,
                new List<AIContent>
                {
                    new UriContent(new Uri(contents[0].FileUrl!), "application/pdf"),
                    new TextContent(contents[1].Text)
                })
        };

        // Act
        await client.GetResponseAsync(messages, WithRawParameters(testCase.RequestModel.Parameters!));

        // Assert
        _ = dashScopeClient.Received(1).GetMultimodalGenerationAsync(
            Arg.Is<ModelRequest<MultimodalInput, IMultimodalParameters>>(m => m.IsEquivalent(testCase.RequestModel)),
            Arg.Any<CancellationToken>());
        Assert.Empty(textRequests);
    }

    [Fact]
    public async Task ChatClient_PdfWithoutName_IsSentAsDocumentPdfAsync()
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out _, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient("qwen3.8-flash");

        // Act
        await client.GetResponseAsync(
            new List<ChatMessage>
            {
                new(
                    ChatRole.User,
                    new List<AIContent>
                    {
                        new DataContent("%PDF-1.4 document"u8.ToArray(), "application/pdf"),
                        new TextContent("总结这个文件")
                    })
            });

        // Assert
        // the documentation requires a name with the data of a document
        var content = Assert.Single(Assert.Single(multimodalRequests).Input.Messages!).Content;
        Assert.StartsWith("data:application/pdf;base64,", content[0].FileData);
        Assert.Equal("document.pdf", content[0].Filename);
    }

    [Fact]
    public async Task ChatClient_PdfInAssistantMessage_IsDroppedAsync()
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out _, out var multimodalRequests);
        var client = dashScopeClient.AsChatClient("qwen3.8-flash");

        // Act
        await client.GetResponseAsync(
            new List<ChatMessage>
            {
                new(
                    ChatRole.Assistant,
                    new List<AIContent>
                    {
                        new DataContent("%PDF-1.4 document"u8.ToArray(), "application/pdf"), new TextContent("已上传")
                    }),
                new(ChatRole.User, "继续")
            });

        // Assert
        // the service reads a document from a user message only
        var messages = Assert.Single(multimodalRequests).Input.Messages!.ToList();
        Assert.Equal("已上传", Assert.Single(messages[0].Content).Text);
        Assert.Equal("继续", Assert.Single(messages[1].Content).Text);
    }

    [Fact]
    public async Task ChatClient_PdfUsage_ReportsTheParsedPagesAsync()
    {
        // Arrange
        var testCase = Snapshots.MultimodalGeneration.PdfUrlSse;
        var dashScopeClient = CreateEndpointRecordingClient(out _, out _);
        var client = dashScopeClient.AsChatClient(testCase.RequestModel.Model);
        // the response of the recording client is replaced by the one of the capture
        dashScopeClient.Configure()
            .GetMultimodalGenerationAsync(
                Arg.Any<ModelRequest<MultimodalInput, IMultimodalParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(testCase.ResponseModel));

        // Act
        var response = await client.GetResponseAsync("总结这个文档");

        // Assert
        // the usage of the capture: the pdf page parser read 10 pages
        Assert.Equal(10L, response.Usage!.AdditionalCounts!["Plugins.PdfPageParser.Count"]);
    }

    /// <summary>
    /// Options that send the parameters of a capture as they are.
    /// </summary>
    private static ChatOptions WithRawParameters(IMultimodalParameters parameters)
        => new() { AdditionalProperties = new AdditionalPropertiesDictionary { { "raw", parameters } } };

    [Fact]
    public async Task ChatClient_InlineDocumentInRawMessage_IsNotValidatedAsync()
    {
        // Arrange
        var dashScopeClient = CreateEndpointRecordingClient(out var textRequests, out _);
        var client = dashScopeClient.AsChatClient("qwen-long");
        var raw = TextChatMessage.User("总结这个文件");
        var message = new ChatMessage(
            ChatRole.User,
            new List<AIContent> { new DataContent("%PDF-1.4 document"u8.ToArray(), "application/pdf") })
        {
            RawRepresentation = raw
        };

        // Act
        await client.GetResponseAsync([message]);

        // Assert
        // a message with a raw representation is sent as it is
        Assert.Same(raw, Assert.Single(Assert.Single(textRequests).Input.Messages!));
    }

    [Fact]
    public void ChatClient_GetService_ReturnsMetadataAndClients()
    {
        // Arrange
        var baseAddress = new Uri("https://dashscope.aliyuncs.com/api/v1/");
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.BaseAddress.Returns(baseAddress);
        var client = dashScopeClient.AsChatClient("qwen-plus");
        IChatClient chatClient = client;

        // Act
        var metadata = chatClient.GetService<ChatClientMetadata>();
        var innerClient = chatClient.GetService<IDashScopeClient>();
        var self = chatClient.GetService<IChatClient>();
        var withKey = chatClient.GetService(typeof(ChatClientMetadata), "key");

        // Assert
        Assert.Equal("dashscope", metadata?.ProviderName);
        Assert.Equal(baseAddress, metadata?.ProviderUri);
        Assert.Equal("qwen-plus", metadata?.DefaultModelId);
        Assert.Same(dashScopeClient, innerClient);
        Assert.Same(client, self);
        Assert.Null(withKey);
    }

    [Fact]
    public async Task ChatClient_UseOpenTelemetry_ReportsProviderInActivityAsync()
    {
        // Arrange
        var testCase = Snapshots.MicrosoftExtensionsAi.SingleChatClientMessage;
        var baseAddress = new Uri("https://dashscope.aliyuncs.com/api/v1/");
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.BaseAddress.Returns(baseAddress);
        dashScopeClient.Configure()
            .GetTextCompletionAsync(
                Arg.Any<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(testCase.ResponseModel));
        IChatClient client = dashScopeClient
            .AsChatClient(testCase.RequestModel.Model)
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
        await client.GetResponseAsync("请问 1+1 是多少？");

        // Assert
        var activity = Assert.Single(activities);
        Assert.Equal($"chat {testCase.RequestModel.Model}", activity.OperationName);
        Assert.Equal("dashscope", activity.GetTagItem("gen_ai.provider.name"));
        Assert.Equal(testCase.RequestModel.Model, activity.GetTagItem("gen_ai.request.model"));
        Assert.Equal(baseAddress.Host, activity.GetTagItem("server.address"));
        Assert.Equal(baseAddress.Port, (int)activity.GetTagItem("server.port")!);
    }

    /// <summary>
    /// Creates a client that answers on both endpoints and records the request each of them receives.
    /// </summary>
    private static IDashScopeClient CreateEndpointRecordingClient(
        out List<ModelRequest<TextGenerationInput, ITextGenerationParameters>> textRequests,
        out List<ModelRequest<MultimodalInput, IMultimodalParameters>> multimodalRequests)
    {
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var textReply = Snapshots.MicrosoftExtensionsAi.SingleChatClientMessage.ResponseModel;
        var multimodalReply = Snapshots.MicrosoftExtensionsAi.MultimodalMessageWithFullTokenUsage.ResponseModel;
        textRequests = [];
        multimodalRequests = [];
        dashScopeClient.Configure()
            .GetTextCompletionAsync(
                Arg.Do<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(textRequests.Add),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(textReply));
        dashScopeClient.Configure()
            .GetTextCompletionStreamAsync(
                Arg.Do<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(textRequests.Add),
                Arg.Any<CancellationToken>())
            .Returns(AsyncEnumerable.Repeat(textReply, 1));
        dashScopeClient.Configure()
            .GetMultimodalGenerationAsync(
                Arg.Do<ModelRequest<MultimodalInput, IMultimodalParameters>>(multimodalRequests.Add),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(multimodalReply));
        dashScopeClient.Configure()
            .GetMultimodalGenerationStreamAsync(
                Arg.Do<ModelRequest<MultimodalInput, IMultimodalParameters>>(multimodalRequests.Add),
                Arg.Any<CancellationToken>())
            .Returns(AsyncEnumerable.Repeat(multimodalReply, 1));
        return dashScopeClient;
    }

    /// <summary>
    /// Makes the client answer the model list requests with the models.
    /// </summary>
    private static void ConfigureModelList(IDashScopeClient dashScopeClient, params DashScopeModel[] models)
        => dashScopeClient.Configure()
            .ListModelsAsync(Arg.Any<string?>(), Arg.Any<string?>(), Arg.Any<string?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<int?>(), Arg.Any<string?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<IReadOnlyList<string>?>(), Arg.Any<int?>(), Arg.Any<int?>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(CreateModelList(models)));

    /// <summary>
    /// A page of the model list holding the models.
    /// </summary>
    private static DashScopeModelList CreateModelList(params DashScopeModel[] models)
        => new("model-list-request", new DashScopeModelPage(models.Length, 1, 20, models.ToList()));

    /// <summary>
    /// A chat client with the model list on and a model cache of its own, so that the lookups of
    /// a test do not leak into the cache of the other tests.
    /// </summary>
    private static DashScopeChatClient CreateAutoSyncClient(
        IDashScopeClient dashScopeClient,
        string model,
        DashScopeChatClientOptions? options = null)
        => new(
            dashScopeClient,
            model,
            options ?? new DashScopeChatClientOptions(AutoSyncModelList: true),
            new DashScopeModelCache(new FakeTimeProvider()));

    /// <summary>
    /// A model of the model list, only the members the endpoint picking reads are filled in.
    /// </summary>
    private static DashScopeModel CreateModel(
        string model,
        string[] capabilities,
        string inferenceProvider = "aliyun-bailian")
        => new(
            model,
            model,
            string.Empty,
            "qwen",
            capabilities.ToList(),
            inferenceProvider,
            [],
            [],
            null,
            new DashScopeModelInferenceMetadata(["Text"], ["Text"], null),
            new DashScopeModelInfo(null, null, null, null, null, null),
            null,
            null);

    private static ModelResponse<TextGenerationOutput, TextGenerationTokenUsage> TextReplyWithToolCalls(
        params ToolCall[] toolCalls)
        => new()
        {
            Output = new TextGenerationOutput
            {
                Choices =
                [
                    new()
                    {
                        FinishReason = "tool_calls",
                        Message = TextChatMessage.Assistant(string.Empty, toolCalls: toolCalls.ToList())
                    }
                ]
            }
        };

    private static ModelResponse<MultimodalOutput, MultimodalTokenUsage> MultimodalReplyWithToolCalls(
        params ToolCall[] toolCalls)
        => new()
        {
            Output = new MultimodalOutput(
            [
                new MultimodalChoice("tool_calls", MultimodalMessage.Assistant([], toolCalls: toolCalls.ToList()))
            ])
        };

    /// <summary>
    /// The name of the activity source the telemetry tests listen to. Each test class uses its own,
    /// so the classes running in parallel do not see each other's activities.
    /// </summary>
    private const string TelemetrySourceName = "Cnblogs.DashScope.AI.UnitTests.ChatClientTests";

    private const string HostedFileId = "file-fe-5d5eb068893f4b5e8551ada4";
    private const string Answer = "摩根大通将目标价上调至245美元。\n港股报185.1港元。";

    /// <summary>
    /// An answer carrying the citation markers of both styles, and brackets that are no markers.
    /// </summary>
    private const string AnswerWithMarkers =
        "摩根大通将目标价上调至245美元[1]，为外资机构中的最高预测[ref_1]。\n港股报185.1港元[2]，回落[无]，arr[3]不是引用。";

    /// <summary>
    /// Web search results shaped like the ones the service reports: some have no title, and a url
    /// is not always an absolute one. The number of a citation marker in the answer is the index of
    /// the search result.
    /// </summary>
    private static readonly List<DashScopeWebSearchResult> SearchResults =
    [
        new("雪球", "https://xueqiu.com/favicon.ico", 1, "各大券商不断调高阿里预期股价", "https://xueqiu.com/1692213155/355441155"),
        new("新浪网", string.Empty, 2, null!, "finance.sina.com.cn/roll/2026-11-13")
    ];

    /// <summary>
    /// The search results the way every chunk of a stream reports them: a copy of its own.
    /// </summary>
    private static DashScopeWebSearchInfo SearchInfo() => new(SearchResults.Select(r => r with { }).ToList(), null);

    /// <summary>
    /// The web search tool, carrying the search options in its additional properties when given.
    /// </summary>
    private static HostedWebSearchTool WebSearchTool(SearchOptions? searchOptions = null)
        => searchOptions is null
            ? new HostedWebSearchTool()
            : new HostedWebSearchTool(
                new Dictionary<string, object?> { [nameof(IWebSearchParameter.SearchOptions)] = searchOptions });

    private static List<CitationAnnotation> Citations(AIContent content) => Citations([content]);

    private static List<CitationAnnotation> Citations(IEnumerable<AIContent> contents)
        => contents.SelectMany(c => c.Annotations ?? []).OfType<CitationAnnotation>().ToList();

    private static void AssertSearchResultCitations(IReadOnlyList<CitationAnnotation> citations)
    {
        Assert.Equal(2, citations.Count);
        Assert.Collection(
            citations,
            c =>
            {
                Assert.Equal(SearchResults[0].Title, c.Title);
                Assert.Equal(new Uri(SearchResults[0].Url), c.Url);
                Assert.Equal(SearchResults[0], c.RawRepresentation);
            },
            c =>
            {
                Assert.Null(c.Title);
                Assert.Null(c.Url);
                Assert.Equal(SearchResults[1], c.RawRepresentation);
            });
    }

    /// <summary>
    /// Asserts that the regions of the citation are exactly the markers of the text.
    /// </summary>
    private static void AssertMarkerRegions(CitationAnnotation citation, string text, params string[] markers)
    {
        var regions = citation.AnnotatedRegions!.OfType<TextSpanAnnotatedRegion>().ToList();
        Assert.Equal(markers.Length, regions.Count);
        for (var i = 0; i < markers.Length; i++)
        {
            var (start, end) = (regions[i].StartIndex!.Value, regions[i].EndIndex!.Value);
            Assert.Equal(markers[i], text.Substring(start, end - start));
        }
    }

    private static async Task<ChatResponse> CompleteWithWebSearchAsync(
        bool useVl,
        ChatOptions options,
        string? text,
        DashScopeWebSearchInfo? searchInfo,
        List<ToolCall>? toolCalls = null)
    {
        var dashScopeClient = CreateWebSearchClient(
            [TextReplyWithSearchResults(text ?? string.Empty, searchInfo, toolCalls)],
            [MultimodalReplyWithSearchResults(text, searchInfo, toolCalls)]);
        var client = dashScopeClient.AsChatClient("qwen-plus", new DashScopeChatClientOptions(UseVl: useVl));
        return await client.GetResponseAsync([new ChatMessage(ChatRole.User, "杭州西湖最近有什么新闻？")], options);
    }

    /// <summary>
    /// Streams the chunks of an answer from the text or the multimodal endpoint. A chunk without text
    /// yet is an empty content on the text endpoint (as with prepend_search_result) and no content at
    /// all on the multimodal one (a thinking model still reasoning).
    /// </summary>
    private static async Task<List<ChatResponseUpdate>> StreamWithWebSearchAsync(
        bool useVl,
        ChatOptions options,
        params (string? Text, DashScopeWebSearchInfo? SearchInfo, string? Reasoning)[] chunks)
    {
        var last = chunks.Length - 1;
        var dashScopeClient = CreateWebSearchClient(
            chunks
                .Select((c, i) => TextStreamChunk(c.Text ?? string.Empty, c.SearchInfo, i == last ? "stop" : "null"))
                .ToList(),
            chunks
                .Select((c, i) => MultimodalStreamChunk(c.Text, c.SearchInfo, c.Reasoning, i == last ? "stop" : "null"))
                .ToList());
        var client = dashScopeClient.AsChatClient("qwen-plus", new DashScopeChatClientOptions(UseVl: useVl));
        return await client
            .GetStreamingResponseAsync([new ChatMessage(ChatRole.User, "杭州西湖最近有什么新闻？")], options)
            .ToListAsync();
    }

    /// <summary>
    /// Makes both endpoints answer with the chunks: the first one as the complete response, all of
    /// them as the stream.
    /// </summary>
    private static IDashScopeClient CreateWebSearchClient(
        List<ModelResponse<TextGenerationOutput, TextGenerationTokenUsage>> textChunks,
        List<ModelResponse<MultimodalOutput, MultimodalTokenUsage>> multimodalChunks)
    {
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .GetTextCompletionAsync(
                Arg.Any<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(textChunks[0]));
        dashScopeClient.Configure()
            .GetTextCompletionStreamAsync(
                Arg.Any<ModelRequest<TextGenerationInput, ITextGenerationParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(textChunks.ToAsyncEnumerable());
        dashScopeClient.Configure()
            .GetMultimodalGenerationAsync(
                Arg.Any<ModelRequest<MultimodalInput, IMultimodalParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(multimodalChunks[0]));
        dashScopeClient.Configure()
            .GetMultimodalGenerationStreamAsync(
                Arg.Any<ModelRequest<MultimodalInput, IMultimodalParameters>>(),
                Arg.Any<CancellationToken>())
            .Returns(multimodalChunks.ToAsyncEnumerable());
        return dashScopeClient;
    }

    private static ModelResponse<TextGenerationOutput, TextGenerationTokenUsage> TextReplyWithSearchResults(
        string text,
        DashScopeWebSearchInfo? searchInfo,
        List<ToolCall>? toolCalls = null)
        => new()
        {
            Output = new TextGenerationOutput
            {
                Choices =
                [
                    new()
                    {
                        FinishReason = "stop",
                        Message = TextChatMessage.Assistant(text, toolCalls: toolCalls)
                    }
                ],
                SearchInfo = searchInfo
            }
        };

    private static ModelResponse<MultimodalOutput, MultimodalTokenUsage> MultimodalReplyWithSearchResults(
        string? text,
        DashScopeWebSearchInfo? searchInfo,
        List<ToolCall>? toolCalls = null)
        => new()
        {
            Output = new MultimodalOutput(
                [
                    new MultimodalChoice(
                        "stop",
                        MultimodalMessage.Assistant(
                            text is null ? [] : [MultimodalMessageContent.TextContent(text)],
                            toolCalls: toolCalls))
                ],
                searchInfo)
        };

    private static ModelResponse<TextGenerationOutput, TextGenerationTokenUsage> TextStreamChunk(
        string text,
        DashScopeWebSearchInfo? searchInfo,
        string finishReason)
        => new()
        {
            Output = new TextGenerationOutput
            {
                Choices = [new() { FinishReason = finishReason, Message = TextChatMessage.Assistant(text) }],
                SearchInfo = searchInfo
            }
        };

    private static ModelResponse<MultimodalOutput, MultimodalTokenUsage> MultimodalStreamChunk(
        string? text,
        DashScopeWebSearchInfo? searchInfo,
        string? reasoningContent,
        string finishReason)
        => new()
        {
            Output = new MultimodalOutput(
                [
                    new MultimodalChoice(
                        finishReason,
                        MultimodalMessage.Assistant(
                            text is null ? [] : [MultimodalMessageContent.TextContent(text)],
                            reasoningContent))
                ],
                searchInfo)
        };

    private static ModelResponse<TextGenerationOutput, TextGenerationTokenUsage> TextStreamChunk(
        TextChatMessage message,
        string finishReason = "null")
        => new()
        {
            Output = new TextGenerationOutput
            {
                Choices = [new() { FinishReason = finishReason, Message = message }]
            }
        };

    private static ModelResponse<TextGenerationOutput, TextGenerationTokenUsage> TextReplyWithToolInfo(
        string text,
        List<ToolInfoOutput>? toolInfo)
        => new()
        {
            Output = new TextGenerationOutput
            {
                Choices = [new() { FinishReason = "stop", Message = TextChatMessage.Assistant(text) }],
                ToolInfo = toolInfo
            },
            RequestId = "request-id"
        };

    private static ModelResponse<TextGenerationOutput, TextGenerationTokenUsage> TextStreamChunkWithToolInfo(
        List<ToolInfoOutput>? toolInfo,
        string finishReason = "null")
        => new()
        {
            Output = new TextGenerationOutput
            {
                Choices = [new() { FinishReason = finishReason, Message = TextChatMessage.Assistant(string.Empty) }],
                ToolInfo = toolInfo
            },
            RequestId = "request-id"
        };

    private static ModelResponse<MultimodalOutput, MultimodalTokenUsage> MultimodalReplyWithToolInfo(
        List<ToolInfoOutput>? toolInfo)
        => new()
        {
            Output = new MultimodalOutput(
                [new MultimodalChoice("stop", MultimodalMessage.Assistant([]))],
                ToolInfo: toolInfo),
            RequestId = "request-id"
        };

    private static ToolInfoOutput CodeInterpreterCall(string code)
        => new()
        {
            Type = "code_interpreter",
            CodeInterpreter = new ToolInfoCodeInterpreterOutput { Code = code }
        };

    /// <summary>
    /// Asserts that arguments the model failed to produce as valid json come back on the function
    /// call instead of failing the whole response.
    /// </summary>
    [SuppressMessage(
        "ReSharper",
        "ParameterOnlyUsedForPreconditionCheck.Local",
        Justification = "For unit test's Assertion")]
    private static void AssertUnparsableArguments(FunctionCallContent functionCall, string callId, string name)
    {
        Assert.Equal(callId, functionCall.CallId);
        Assert.Equal(name, functionCall.Name);
        Assert.Null(functionCall.Arguments);
        var exception = Assert.IsType<InvalidOperationException>(functionCall.Exception);
        Assert.IsType<JsonException>(exception.InnerException);
    }

    /// <summary>
    /// A copy of the request with the arguments of the tool calls serialized the way the chat client
    /// sends them back: with the defaults of Microsoft.Extensions.AI, indented. The snapshots keep
    /// them as the model produced them.
    /// </summary>
    private static ModelRequest<TextGenerationInput, ITextGenerationParameters> WithSentArguments(
        ModelRequest<TextGenerationInput, ITextGenerationParameters> request)
        => new()
        {
            Model = request.Model,
            Parameters = request.Parameters,
            Input = new TextGenerationInput
            {
                Messages = request.Input.Messages!
                    .Select(m => m.ToolCalls is null
                        ? m
                        : new TextChatMessage(
                            m.Role,
                            m.Content,
                            m.ToolCallId,
                            m.Partial,
                            m.ReasoningContent,
                            m.ToolCalls.Select(WithSentArguments).ToList()))
                    .ToList()
            }
        };

    /// <summary>
    /// A copy of the request with the arguments of the tool calls serialized the way the chat client
    /// sends them back: with the defaults of Microsoft.Extensions.AI, indented. The snapshots keep
    /// them as the model produced them.
    /// </summary>
    private static ModelRequest<MultimodalInput, IMultimodalParameters> WithSentArguments(
        ModelRequest<MultimodalInput, IMultimodalParameters> request)
        => new()
        {
            Model = request.Model,
            Parameters = request.Parameters,
            Input = new MultimodalInput
            {
                Messages = request.Input.Messages!
                    .Select(m => m with { ToolCalls = m.ToolCalls?.Select(WithSentArguments).ToList() })
                    .ToList()
            }
        };

    private static ToolCall WithSentArguments(ToolCall toolCall)
        => toolCall with
        {
            Function = new FunctionCall(
                toolCall.Function.Name,
                JsonSerializer.Serialize(
                    JsonSerializer.Deserialize<IDictionary<string, object?>>(
                        toolCall.Function.Arguments!,
                        AIJsonUtilities.DefaultOptions),
                    AIJsonUtilities.DefaultOptions))
        };

    /// <summary>
    /// An instance of the type carrying a sample value in every member, as deep as it goes.
    /// </summary>
    /// <param name="type">The type to build an instance of.</param>
    /// <returns>The instance, <c>null</c> for a type no sample is made for.</returns>
    private static object? SampleOf(Type type)
    {
        var underlying = Nullable.GetUnderlyingType(type);
        if (underlying is not null)
        {
            return SampleOf(underlying);
        }

        if (type == typeof(string))
        {
            return "value";
        }

        if (type == typeof(bool))
        {
            return true;
        }

        if (type == typeof(int))
        {
            return 7;
        }

        if (type == typeof(ulong))
        {
            return 7ul;
        }

        if (type == typeof(float))
        {
            return 0.5f;
        }

        if (type == typeof(object))
        {
            return JsonSerializer.SerializeToElement(new { type = "object" });
        }

        // its constructors are overloads of one another
        if (type == typeof(TextGenerationStop))
        {
            return new TextGenerationStop("stop");
        }

        // its constructors are overloads of one another
        if (type == typeof(MultimodalSeriesAmount))
        {
            return MultimodalSeriesAmount.Auto;
        }

        // its constructors are private
        if (type == typeof(ToolChoice))
        {
            return ToolChoice.FunctionChoice("GetWeather");
        }

        if (type.IsArray)
        {
            var array = Array.CreateInstance(type.GetElementType()!, 1);
            array.SetValue(SampleOf(type.GetElementType()!), 0);
            return array;
        }

        if (type.IsGenericType)
        {
            var arguments = type.GetGenericArguments();
            if (arguments.Length == 1)
            {
                // a list or an enumerable of the item type
                var list = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(arguments))!;
                if (SampleOf(arguments[0]) is { } item)
                {
                    list.Add(item);
                }

                return list;
            }

            if (type.GetGenericTypeDefinition() == typeof(Dictionary<,>))
            {
                var dictionary = (IDictionary)Activator.CreateInstance(typeof(Dictionary<,>).MakeGenericType(arguments))!;
                dictionary.Add(SampleOf(arguments[0])!, SampleOf(arguments[1]));
                return dictionary;
            }
        }

        // a type of the SDK: through its constructor, then every member that can be set
        var constructor = type.GetConstructors().OrderBy(c => c.GetParameters().Length).Last();
        var instance = constructor.GetParameters().Length == 0
            ? Activator.CreateInstance(type)
            : constructor.Invoke(constructor.GetParameters().Select(p => SampleOf(p.ParameterType)).ToArray());
        foreach (var property in type.GetProperties().Where(p => p.CanWrite && p.GetIndexParameters().Length == 0))
        {
            property.SetValue(instance, SampleOf(property.PropertyType));
        }

        return instance;
    }
}
