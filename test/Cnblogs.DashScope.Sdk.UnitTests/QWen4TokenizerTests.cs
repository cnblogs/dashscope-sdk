#if !NET6_0
using Cnblogs.DashScope.Core.Internals;
using Microsoft.ML.Tokenizers;

namespace Cnblogs.DashScope.Sdk.UnitTests;

public class QWen4TokenizerTests
{
    // expected values are generated with the official python tiktoken against the
    // Qwen/Qwen4-35B-A3B vocabulary, using Qwen4's pre-tokenizer regex
    private static readonly Tokenizer Tokenizer =
        TiktokenTokenizer.Create(DashScopeEmbeddedResource.ReadQwen4BpeFile(), null, null, null);

    [Theory]
    [InlineData("hello", "14556")]
    [InlineData("你好，世界！123", "109266,3709,96748,6115,16,17,18")]
    [InlineData("请问 1+1 是多少？", "110450,220,16,10,16,220,111229,10992")]
    [InlineData(
        "The quick brown fox jumps over the lazy dog. 2026-12-06.",
        "760,3841,13477,37550,33075,888,279,15217,5388,13,220,17,15,17,21,12,16,17,12,15,21,13")]
    [InlineData(
        "博客园（cnblogs.com）是面向开发者的知识社区。",
        "101664,96591,9616,13863,52096,877,7313,95761,100778,97039,98316,96905,98620,1710")]
    public void QWen4Tokenizer_Encode_MatchesTiktokenReference(string text, string expectedIds)
    {
        // Act
        var ids = Tokenizer.EncodeToIds(text).ToList();

        // Assert
        Assert.Equal(expectedIds.Split(',').Select(int.Parse), ids);
        Assert.Equal(text, Tokenizer.Decode(ids));
    }
}
#endif
