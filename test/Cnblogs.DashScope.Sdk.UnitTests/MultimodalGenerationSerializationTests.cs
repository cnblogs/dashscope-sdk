using System.Text;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Tests.Shared.Utils;
using NSubstitute;

namespace Cnblogs.DashScope.Sdk.UnitTests;

public class MultimodalGenerationSerializationTests
{
    [Theory]
    [MemberData(nameof(NoSseData))]
    public async Task MultimodalGeneration_NoSse_SuccessAsync(
        RequestSnapshot<ModelRequest<MultimodalInput, IMultimodalParameters>,
            ModelResponse<MultimodalOutput, MultimodalTokenUsage>> testCase)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var response = await client.GetMultimodalGenerationAsync(testCase.RequestModel);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m => Checkers.IsJsonEquivalent(m.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, response);
    }

    [Theory]
    [MemberData(nameof(SseData))]
    public async Task MultimodalGeneration_Sse_SuccessAsync(
        RequestSnapshot<ModelRequest<MultimodalInput, IMultimodalParameters>,
            ModelResponse<MultimodalOutput, MultimodalTokenUsage>> testCase)
    {
        // Arrange
        const bool sse = true;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var message = new StringBuilder();
        var reasoning = new StringBuilder();
        var outputs = await client.GetMultimodalGenerationStreamAsync(testCase.RequestModel).ToListAsync();
        outputs.ForEach(x
            =>
        {
            message.Append(x.Output.Choices[0].Message.Content.FirstOrDefault()?.Text ?? string.Empty);
            reasoning.Append(x.Output.Choices[0].Message.ReasoningContent);
        });

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m
                => m.Headers.Accept.ToString() == "text/event-stream"
                   && m.Headers.GetValues("X-DashScope-SSE").First() == "enable"
                   && Checkers.IsJsonEquivalent(m.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
        Assert.All(outputs.SkipLast(1), x => Assert.Equal("null", x.Output.Choices[0].FinishReason));
        Assert.Equal(testCase.ResponseModel.Output.Choices[0].Message.Content[0].Text, message.ToString());
        Assert.Equal(testCase.ResponseModel.Output.Choices[0].Message.ReasoningContent, reasoning.Length > 0 ? reasoning.ToString() : null);
        var last = outputs.Last();
        last = last with
        {
            Output = new MultimodalOutput(
                new List<MultimodalChoice>
                {
                    last.Output.Choices[0] with
                    {
                        Message = last.Output.Choices[0].Message with
                        {
                            Content = testCase.ResponseModel.Output.Choices[0].Message.Content,
                            ReasoningContent = testCase.ResponseModel.Output.Choices[0].Message.ReasoningContent
                        }
                    }
                })
        };
        Assert.Equivalent(testCase.ResponseModel, last);
    }

    [Fact]
    public async Task MultimodalGeneration_FunctionCall_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.MultimodalGeneration.FunctionCallSse;
        const bool sse = true;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var message = new StringBuilder();
        var reasoning = new StringBuilder();
        var toolCalls = new Dictionary<int, ToolCall>();
        var outputs = await client.GetMultimodalGenerationStreamAsync(testCase.RequestModel).ToListAsync();
        outputs.ForEach(x =>
        {
            message.Append(x.Output.Choices[0].Message.Content.FirstOrDefault()?.Text ?? string.Empty);
            reasoning.Append(x.Output.Choices[0].Message.ReasoningContent);
            var messageToolCalls = x.Output.Choices[0].Message.ToolCalls;

            if (messageToolCalls == null)
            {
                return;
            }

            foreach (var toolCall in messageToolCalls)
            {
                var isNew = toolCalls.TryAdd(toolCall.Index, toolCall);
                if (!isNew)
                {
                    toolCalls[toolCall.Index].Function.Arguments += toolCall.Function.Arguments;
                }
            }
        });
        var last = outputs.Last();
        last = last with
        {
            Output = new MultimodalOutput(
                new List<MultimodalChoice>
                {
                    last.Output.Choices[0] with
                    {
                        Message = last.Output.Choices[0].Message with
                        {
                            Content = new List<MultimodalMessageContent>()
                            {
                                MultimodalMessageContent.TextContent(message.ToString())
                            },
                            ReasoningContent = reasoning.ToString(),
                            ToolCalls = toolCalls.Values.ToList()
                        }
                    }
                })
        };

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m
                => m.Headers.Accept.ToString() == "text/event-stream"
                   && m.Headers.GetValues("X-DashScope-SSE").First() == "enable"
                   && Checkers.IsJsonEquivalent(m.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
        Assert.All(outputs.SkipLast(1), x => Assert.Equal("null", x.Output.Choices[0].FinishReason));

        Assert.Equal("tool_calls", last.Output.Choices.First().FinishReason);
        Assert.Equivalent(testCase.ResponseModel, last);
    }

    [Fact]
    public async Task MultimodalGeneration_RecordedAsr_NoSse_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.MultimodalGeneration.RecordedAsrNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var response = await client.GetMultimodalGenerationAsync(testCase.RequestModel);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m => Checkers.IsJsonEquivalent(m.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
        // recorded speech recognition returns no choices, the text and sentence are top level members
        Assert.Null(response.Output.Choices);
        Assert.Equivalent(testCase.ResponseModel, response);
    }

    [Fact]
    public async Task MultimodalGeneration_RecordedAsr_Sse_SuccessAsync()
    {
        // Arrange
        const bool sse = true;
        var testCase = Snapshots.MultimodalGeneration.RecordedAsrSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var outputs = await client.GetMultimodalGenerationStreamAsync(testCase.RequestModel).ToListAsync();

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m
                => m.Headers.Accept.ToString() == "text/event-stream"
                   && m.Headers.GetValues("X-DashScope-SSE").First() == "enable"
                   && Checkers.IsJsonEquivalent(m.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
        // intermediate frames carry a sentence that may still be revised, the final one is the last
        var last = outputs.Last();
        Assert.Null(last.Output.Choices);
        Assert.Equivalent(testCase.ResponseModel, last);
    }

    [Fact]
    public async Task MultimodalGeneration_OmniSearchStream_OpeningFrameIsTheBareOutput_ReadAsAResponseAsync()
    {
        // Arrange
        const bool sse = true;
        var testCase = Snapshots.MultimodalGeneration.OmniSearchSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);
        var wireFrames = (await File.ReadAllLinesAsync(Path.Combine("RawHttpData", $"{testCase.Name}-sse.response.body.txt")))
            .Count(line => line.StartsWith("data:"));

        // Act
        var outputs = await client.GetMultimodalGenerationStreamAsync(testCase.RequestModel).ToListAsync();

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m
                => m.Headers.Accept.ToString() == "text/event-stream"
                   && m.Headers.GetValues("X-DashScope-SSE").First() == "enable"
                   && Checkers.IsJsonEquivalent(m.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
        // the gateway opens the stream with a default frame, the output without the envelope of a
        // response: it reads as a response holding that output, without a request id and a usage
        Assert.Equal(wireFrames, outputs.Count);
        var opening = outputs[0];
        Assert.Equal(string.Empty, opening.RequestId);
        Assert.Null(opening.Usage);
        Assert.Equal("null", opening.Output.Choices[0].FinishReason);
        Assert.Equal("assistant", opening.Output.Choices[0].Message.Role);
        Assert.Empty(opening.Output.Choices[0].Message.Content);
        Assert.All(outputs.Skip(1), output => Assert.Equal(testCase.ResponseModel.RequestId, output.RequestId));
    }

    [Fact]
    public async Task MultimodalGeneration_OmniSearchSharedStream_OpeningFrameContentIsAString_ReadAsEmptyAsync()
    {
        // Arrange
        const bool sse = true;
        var testCase = Snapshots.MultimodalGeneration.OmniSearchSharedSse;
        var (client, _) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var outputs = await client.GetMultimodalGenerationStreamAsync(testCase.RequestModel).ToListAsync();

        // Assert
        // on the shared domain the default frame carries the envelope, but its content is an empty
        // string where every other frame carries an array: it reads as an empty content
        var opening = outputs[0].Output.Choices[0];
        Assert.Equal("null", opening.FinishReason);
        Assert.Empty(opening.Message.Content);
        Assert.Equal(testCase.ResponseModel.RequestId, outputs[0].RequestId);
        Assert.All(outputs, output => Assert.Equal("assistant", output.Output.Choices[0].Message.Role));
    }

    [Fact]
    public async Task ImageGeneration_CreateWan26T2iTask_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.MultimodalGeneration.Wan26T2iTaskNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var response = await client.CreateImageGenerationTaskAsync(testCase.RequestModel);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m => Checkers.IsJsonEquivalent(m.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, response);
    }

    [Fact]
    public async Task MultimodalGeneration_QwenImageB64JsonNoSse_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.MultimodalGeneration.QwenImageB64JsonNoSse;
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var response = await client.GetMultimodalGenerationAsync(testCase.RequestModel);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m => Checkers.IsJsonEquivalent(m.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
        // the image comes back as a base64 data url instead of a signed url: the prefix and the
        // png magic number of the decoded payload are the wire invariants, the rest of the
        // response is compared against the snapshot with the data url filled in
        var image = response.Output.Choices[0].Message.Content[0].Image!;
        Assert.StartsWith("data:image/", image);
        var payload = Convert.FromBase64String(image[(image.IndexOf(',') + 1)..]);
        Assert.Equal(new byte[] { 0x89, 0x50, 0x4E, 0x47 }, payload.Take(4));
        var expected = testCase.ResponseModel with
        {
            Output = testCase.ResponseModel.Output with
            {
                Choices = new List<MultimodalChoice>
                {
                    testCase.ResponseModel.Output.Choices[0] with
                    {
                        Message = testCase.ResponseModel.Output.Choices[0].Message with { Content = response.Output.Choices[0].Message.Content }
                    }
                }
            }
        };
        Assert.Equivalent(expected, response);
    }

    [Fact]
    public async Task MultimodalGeneration_QwenTtsSse_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.MultimodalGeneration.QwenTtsSse;
        const bool sse = true;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var outputs = await client.GetMultimodalGenerationStreamAsync(testCase.RequestModel).ToListAsync();

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m
                => m.Headers.Accept.ToString() == "text/event-stream"
                   && m.Headers.GetValues("X-DashScope-SSE").First() == "enable"
                   && Checkers.IsJsonEquivalent(m.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
        // Intermediate frames stream base64 wav chunks, the url is only filled in the last frame.
        Assert.All(outputs.SkipLast(1), x => Assert.Equal("null", x.Output.FinishReason));
        Assert.All(outputs.SkipLast(1), x => Assert.True(string.IsNullOrEmpty(x.Output.Audio!.Url)));
        Assert.Contains(outputs.SkipLast(1), x => x.Output.Audio!.Data?.Length > 0);
        Assert.Equivalent(testCase.ResponseModel, outputs.Last());
    }

    [Fact]
    public async Task MultimodalGeneration_MinimaxSpeechNoSse_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.MultimodalGeneration.MinimaxSpeechNoSse;
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var response = await client.GetMultimodalGenerationAsync(testCase.RequestModel);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m => Checkers.IsJsonEquivalent(m.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
        // Data.Audio is a placeholder in the snapshot, the hex audio itself stays in the raw
        // fixture; assert its wire invariants (valid hex, byte count matches ExtraInfo) instead.
        var expected = testCase.ResponseModel with
        {
            Output = testCase.ResponseModel.Output with { Data = response.Output.Data }
        };
        Assert.Equivalent(expected, response);
        var audio = Convert.FromHexString(response.Output.Data!.Audio!);
        Assert.Equal(response.Output.ExtraInfo!.AudioSize, audio.Length);
    }

    [Fact]
    public async Task MultimodalGeneration_MinimaxVoiceCloneNoSse_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.MultimodalGeneration.MinimaxVoiceCloneNoSse;
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var response = await client.GetMultimodalGenerationAsync(testCase.RequestModel);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m => Checkers.IsJsonEquivalent(m.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, response);
    }

    [Fact]
    public async Task MultimodalGeneration_MinimaxSpeechSse_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.MultimodalGeneration.MinimaxSpeechSse;
        const bool sse = true;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var outputs = await client.GetMultimodalGenerationStreamAsync(testCase.RequestModel).ToListAsync();

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m
                => m.Headers.Accept.ToString() == "text/event-stream"
                   && m.Headers.GetValues("X-DashScope-SSE").First() == "enable"
                   && Checkers.IsJsonEquivalent(m.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
        Assert.All(outputs, x => Assert.Equal(0, x.Output.BaseResp!.StatusCode));
        // Intermediate frames stream hex chunks with status 1, the last frame carries the
        // aggregated audio of the whole synthesis with status 2.
        Assert.All(outputs.SkipLast(1), x => Assert.Equal(1, x.Output.Data!.Status));
        Assert.Contains(outputs.SkipLast(1), x => x.Output.Data!.Audio?.Length > 0);
        var last = outputs.Last();
        var expected = testCase.ResponseModel with
        {
            Output = testCase.ResponseModel.Output with { Data = last.Output.Data }
        };
        Assert.Equivalent(expected, last);
        var audio = Convert.FromHexString(last.Output.Data!.Audio!);
        Assert.Equal(last.Output.ExtraInfo!.AudioSize, audio.Length);
    }

    public static TheoryData<RequestSnapshot<ModelRequest<MultimodalInput, IMultimodalParameters>,
        ModelResponse<MultimodalOutput, MultimodalTokenUsage>>> NoSseData
        => new()
        {
            Snapshots.MultimodalGeneration.VlNoSse,
            Snapshots.MultimodalGeneration.AudioNoSse,
            Snapshots.MultimodalGeneration.OcrNoSse,
            Snapshots.MultimodalGeneration.OcrAdvancedRecognitionNoSse,
            Snapshots.MultimodalGeneration.OcrKeyInformationExtractionNoSse,
            Snapshots.MultimodalGeneration.VideoNoSse,
            Snapshots.MultimodalGeneration.WebSearchNoSse,
            Snapshots.MultimodalGeneration.ImageGenerationNoSse,
            Snapshots.MultimodalGeneration.QwenImageEditNoSse,
            Snapshots.MultimodalGeneration.ZImageTurboNoSse,
            Snapshots.MultimodalGeneration.Wan26T2iNoSse,
            Snapshots.MultimodalGeneration.Wan26ImageEditNoSse,
            Snapshots.MultimodalGeneration.Wan27T2iNoSse,
            Snapshots.MultimodalGeneration.Wan27InteractiveEditNoSse,
            Snapshots.MultimodalGeneration.Wan27SequentialNoSse,
            Snapshots.MultimodalGeneration.JsonSchemaNoSse,
            Snapshots.MultimodalGeneration.QwenTtsNoSse,
            Snapshots.MultimodalGeneration.QwenAsrNoSse,
            Snapshots.MultimodalGeneration.OmniMixedInputNoSse,
            Snapshots.MultimodalGeneration.ThinkingDisplayMultiTurnNoSse
        };

    public static TheoryData<RequestSnapshot<ModelRequest<MultimodalInput, IMultimodalParameters>,
        ModelResponse<MultimodalOutput, MultimodalTokenUsage>>> SseData
        => new()
        {
            Snapshots.MultimodalGeneration.VlSse,
            Snapshots.MultimodalGeneration.VlImageHwOutputSse,
            Snapshots.MultimodalGeneration.AudioSse,
            Snapshots.MultimodalGeneration.AudioCaptionSse,
            Snapshots.MultimodalGeneration.OcrSse,
            Snapshots.MultimodalGeneration.VideoSse,
            Snapshots.MultimodalGeneration.VultureSse,
            Snapshots.MultimodalGeneration.VultureLimitsSse,
            Snapshots.MultimodalGeneration.OssVideoSse,
            Snapshots.MultimodalGeneration.ToolUseSse,
            Snapshots.MultimodalGeneration.JsonSchemaSse,
            Snapshots.MultimodalGeneration.PartialSse,
            Snapshots.MultimodalGeneration.QwenAsrSse,
            Snapshots.MultimodalGeneration.OmniAudioInputSse,
            Snapshots.MultimodalGeneration.OmniAudioInputBase64Sse,
            Snapshots.MultimodalGeneration.OmniSearchSse,
            Snapshots.MultimodalGeneration.OmniSearchSharedSse,
            Snapshots.MultimodalGeneration.PdfUrlSse,
            Snapshots.MultimodalGeneration.PdfBase64Sse,
            Snapshots.MultimodalGeneration.FrequencyPenaltySse,
            Snapshots.MultimodalGeneration.ImageDetailSse,
            Snapshots.MultimodalGeneration.CacheControlTtlSse
        };

    [Fact]
    public async Task MultimodalGeneration_ThinkingDisplaySummarizedSse_CiphertextComesInOneFrameAsync()
    {
        // Arrange
        const bool sse = true;
        var testCase = Snapshots.MultimodalGeneration.ThinkingDisplaySse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var outputs = await client.GetMultimodalGenerationStreamAsync(testCase.RequestModel).ToListAsync();

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m
                => m.Headers.Accept.ToString() == "text/event-stream"
                   && m.Headers.GetValues("X-DashScope-SSE").First() == "enable"
                   && Checkers.IsJsonEquivalent(m.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
        var messages = outputs.Select(x => x.Output.Choices[0].Message).ToList();
        var expected = testCase.ResponseModel.Output.Choices[0].Message;
        var ciphertextAt = messages.FindIndex(m => m.EncryptedContent != null);

        // the summary streams as reasoning deltas, then the ciphertext of the complete thinking arrives
        // once, in a frame of its own that carries no content, then the answer streams
        Assert.InRange(ciphertextAt, 1, messages.Count - 2);
        Assert.Equal(expected.ReasoningContent, string.Concat(messages.Take(ciphertextAt).Select(m => m.ReasoningContent)));
        Assert.All(messages.Take(ciphertextAt), m => Assert.Empty(m.Content));
        Assert.Equal(expected.EncryptedContent, messages[ciphertextAt].EncryptedContent);
        Assert.Empty(messages[ciphertextAt].Content);
        Assert.Equal(string.Empty, messages[ciphertextAt].ReasoningContent);
        Assert.All(messages.Skip(ciphertextAt + 1), m => Assert.Null(m.EncryptedContent));
        Assert.Equal(
            expected.Content[0].Text,
            string.Concat(messages.Skip(ciphertextAt + 1).Select(m => m.Content.FirstOrDefault()?.Text)));
        Assert.All(outputs.SkipLast(1), x => Assert.Equal("null", x.Output.Choices[0].FinishReason));
        var last = outputs.Last();
        last = last with
        {
            Output = new MultimodalOutput(new List<MultimodalChoice> { last.Output.Choices[0] with { Message = expected } })
        };
        Assert.Equivalent(testCase.ResponseModel, last);
    }

    [Fact]
    public async Task MultimodalGeneration_PdfWithOssUrl_AsksForTheResolveOfTheLinkAsync()
    {
        // Arrange
        // the answers of the pdf captures serve the requests here, the headers are what counts
        var (ossClient, ossHandler) = await Sut.GetTestClientAsync(true, Snapshots.MultimodalGeneration.PdfBase64Sse);
        var (urlClient, urlHandler) = await Sut.GetTestClientAsync(true, Snapshots.MultimodalGeneration.PdfUrlSse);
        var withOssLink = new ModelRequest<MultimodalInput, IMultimodalParameters>
        {
            Model = "qwen3.8-flash",
            Input = new MultimodalInput
            {
                Messages = new List<MultimodalMessage>
                {
                    MultimodalMessage.User(
                        new List<MultimodalMessageContent>
                        {
                            MultimodalMessageContent.FileContent("oss://dashscope-instant/report.pdf"),
                            MultimodalMessageContent.TextContent("总结这个文档")
                        })
                }
            },
            Parameters = new MultimodalParameters { IncrementalOutput = true }
        };

        // Act
        await ossClient.GetMultimodalGenerationStreamAsync(withOssLink).ToListAsync();
        await urlClient.GetMultimodalGenerationStreamAsync(Snapshots.MultimodalGeneration.PdfUrlSse.RequestModel).ToListAsync();

        // Assert
        // a temporary oss link is resolved by the service when asked for, a public url needs no resolving
        _ = ossHandler.Received(1).MockSend(
            Arg.Is<HttpRequestMessage>(m
                => m.Headers.Contains("X-DashScope-OssResourceResolve")
                   && m.Headers.GetValues("X-DashScope-OssResourceResolve").First() == "enable"),
            Arg.Any<CancellationToken>());
        _ = urlHandler.Received(1).MockSend(
            Arg.Is<HttpRequestMessage>(m => m.Headers.Contains("X-DashScope-OssResourceResolve") == false),
            Arg.Any<CancellationToken>());
    }
}
