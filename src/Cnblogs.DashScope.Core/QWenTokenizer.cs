#if NET6_0
using Cnblogs.DashScope.Core.Internals;
using Microsoft.DeepDev;
#else
using Cnblogs.DashScope.Core.Internals;
using Microsoft.ML.Tokenizers;
#endif

namespace Cnblogs.DashScope.Core;

/// <summary>
/// Tokenizer using QWen
/// </summary>
public class QWenTokenizer
{
    private const string SplitRegexPattern =
        @"(?i:'s|'t|'re|'ve|'m|'ll|'d)|[^\r\n\p{L}\p{N}]?\p{L}+|\p{N}| ?[^\s\p{L}\p{N}]+[\r\n]*|\s*[\r\n]+|\s+(?!\S)|\s+";

#if NET6_0
    private static readonly Dictionary<string, int> SpecialTokens =
        new[] { "<|endoftext|>", "<|im_start|>", "<|im_end|>" }
            .Concat(Enumerable.Range(0, 205).Select(x => $"<|extra_{x}|>"))
            .Select((x, i) => new KeyValuePair<string, int>(x, 151643 + i))
            .ToDictionary(x => x.Key, x => x.Value);

    /// <summary>
    /// Static tokenizer
    /// </summary>
    public static readonly ITokenizer Tokenizer = TokenizerBuilder.CreateTokenizer(
        DashScopeEmbeddedResource.ReadBpeFile(),
        SpecialTokens,
        SplitRegexPattern);

    private static List<int> EncodeIds(string text)
    {
        return Tokenizer.Encode(text, false);
    }

    private static string DecodeIds(int[] tokens)
    {
        return Tokenizer.Decode(tokens);
    }
#else
    private static readonly Dictionary<string, int> SpecialTokens =
        new[] { "<|endoftext|>", "<|im_start|>", "<|im_end|>" }
            .Concat(Enumerable.Range(0, 205).Select(x => $"<|extra_{x}|>"))
            .Select((x, i) => new KeyValuePair<string, int>(x, 151643 + i))
            .ToDictionary(x => x.Key, x => x.Value);

    /// <summary>
    /// Static tokenizer
    /// </summary>
    public static readonly Tokenizer Tokenizer = TiktokenTokenizer.Create(
        DashScopeEmbeddedResource.ReadBpeFile(),
        null,
        null,
        SpecialTokens);

    private static List<int> EncodeIds(string text)
    {
        return Tokenizer.EncodeToIds(text).ToList();
    }

    private static string DecodeIds(int[] tokens)
    {
        return Tokenizer.Decode(tokens) ?? string.Empty;
    }
#endif

    /// <summary>
    /// Encode text.
    /// </summary>
    /// <param name="text">The text to be encoded.</param>
    /// <returns>The encoded token ids.</returns>
    public static List<int> Encode(string text)
    {
        return EncodeIds(text);
    }

    /// <summary>
    /// Decode tokens.
    /// </summary>
    /// <param name="tokens">The tokens to be decoded</param>
    /// <returns>The decoded text.</returns>
    public static string Decode(int[] tokens)
    {
        return DecodeIds(tokens);
    }

    /// <summary>
    /// Count tokens.
    /// </summary>
    /// <param name="text">Input text.</param>
    /// <returns>The number of tokens.</returns>
    public int CountTokens(string text)
    {
        return EncodeIds(text).Count;
    }

    /// <summary>
    /// Split text to string tokens.
    /// </summary>
    /// <param name="text">Input text.</param>
    /// <returns>The string form of each token.</returns>
    public IReadOnlyList<string> GetTokens(string text)
    {
        return TokenizeToStrings(text);
    }

    /// <summary>
    /// Count tokens.
    /// </summary>
    /// <param name="text">The text to be tokenized.</param>
    /// <returns>The number of tokens.</returns>
    public static int CountTokensStatic(string text)
    {
        return EncodeIds(text).Count;
    }

    /// <summary>
    /// Get tokens
    /// </summary>
    /// <param name="text">The text to tokenizers.</param>
    /// <returns>The string form of each token.</returns>
    public static IReadOnlyList<string> GetTokensStatic(string text)
    {
        return TokenizeToStrings(text);
    }

    private static IReadOnlyList<string> TokenizeToStrings(string text)
    {
        return EncodeIds(text).Select(x => DecodeIds(new[] { x })).ToList();
    }
}
