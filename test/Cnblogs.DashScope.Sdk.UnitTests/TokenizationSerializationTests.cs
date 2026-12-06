using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Tests.Shared.Utils;
using NSubstitute;

namespace Cnblogs.DashScope.Sdk.UnitTests;

// the tokenizer api retires on 2027-03-01, its wire format stays covered by the live captures until then
#pragma warning disable CS0618
public class TokenizationSerializationTests
{
    [Fact]
    public async Task Tokenization_NoSse_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.Tokenization.TokenizeNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var response = await client.TokenizeAsync(testCase.RequestModel);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m => Checkers.IsJsonEquivalent(m.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, response);
        // the fixture is a live capture, the local tokenizer is expected to produce the same ids
        // while the api is still served by the legacy vocabulary
        Assert.Equal(
            testCase.ResponseModel.Output.TokenIds,
            QWenTokenizer.Encode(Snapshots.Tokenization.TokenizeCorpus));
    }

    [Theory]
    [MemberData(nameof(PromptNoSseData))]
    public async Task Tokenization_Prompt_NoSse_SuccessAsync(
        RequestSnapshot<ModelRequest<TextGenerationInput, ITextGenerationParameters>,
            ModelResponse<TokenizationOutput, TokenizationUsage>> testCase)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var response = await client.TokenizeAsync(testCase.RequestModel);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m => Checkers.IsJsonEquivalent(m.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, response);
        // qwen-plus/max/turbo returned identical ids for the corpus on 2026-12-06 and they match the
        // embedded legacy vocabulary; this pins the local tokenizer against the live service until the
        // endpoint goes offline on 2027-03-01. The last case covers the text of the special tokens,
        // which the api encodes as plain text
        var prompt = testCase.RequestModel.Input.Prompt!;
        Assert.Equal(testCase.ResponseModel.Output.TokenIds, QWenTokenizer.Encode(prompt));
        Assert.Equal(testCase.ResponseModel.Output.Tokens, QWenTokenizer.GetTokensStatic(prompt));
    }

    public static TheoryData<RequestSnapshot<ModelRequest<TextGenerationInput, ITextGenerationParameters>,
        ModelResponse<TokenizationOutput, TokenizationUsage>>> PromptNoSseData
        => new()
        {
            Snapshots.Tokenization.QwenPlus,
            Snapshots.Tokenization.QwenMax,
            Snapshots.Tokenization.QwenTurbo,
            Snapshots.Tokenization.QwenPlusSpecialTokens
        };
#pragma warning restore CS0618
}
