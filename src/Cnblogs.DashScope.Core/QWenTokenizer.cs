#if NET6_0
using Cnblogs.DashScope.Core.Internals;
using Microsoft.DeepDev;
#else
using System.Text.RegularExpressions;
using Cnblogs.DashScope.Core.Internals;
using Microsoft.ML.Tokenizers;
#endif

namespace Cnblogs.DashScope.Core;

/// <summary>
/// Tokenizer using QWen
/// </summary>
/// <remarks>
/// Two vocabularies are embedded. The legacy one is used by qwen2, qwen2.5, qwen3 and the commercial models
/// (qwen-plus, qwen-max, qwen-turbo), the Qwen4 one is shared by the models of the qwen3.5 and later generations.
/// The methods taking a model name pick the vocabulary by it, the others always use the legacy one. Each vocabulary
/// is loaded on its first use only.
/// </remarks>
public class QWenTokenizer
{
    private const string SplitRegexPattern =
        @"(?i:'s|'t|'re|'ve|'m|'ll|'d)|[^\r\n\p{L}\p{N}]?\p{L}+|\p{N}| ?[^\s\p{L}\p{N}]+[\r\n]*|\s*[\r\n]+|\s+(?!\S)|\s+";

    private const string Qwen4SplitRegexPattern =
        @"(?i:'s|'t|'re|'ve|'m|'ll|'d)|[^\r\n\p{L}\p{N}]?[\p{L}\p{M}]+|\p{N}| ?[^\s\p{L}\p{M}\p{N}]+[\r\n]*|\s*[\r\n]+|\s+(?!\S)|\s+";

    // the model names of these generations use the Qwen4 vocabulary
    private static readonly string[] Qwen4ModelPrefixes = { "qwen3.5", "qwen3.6", "qwen3.7", "qwen3.8", "qwen4" };

    private static readonly Dictionary<string, int> SpecialTokens =
        new[] { "<|endoftext|>", "<|im_start|>", "<|im_end|>" }
            .Concat(Enumerable.Range(0, 205).Select(x => $"<|extra_{x}|>"))
            .Select((x, i) => new KeyValuePair<string, int>(x, 151643 + i))
            .ToDictionary(x => x.Key, x => x.Value);

    private static readonly Dictionary<string, int> Qwen4SpecialTokens = new()
    {
        ["<|endoftext|>"] = 248044,
        ["<|im_start|>"] = 248045,
        ["<|im_end|>"] = 248046,
        ["<|object_ref_start|>"] = 248047,
        ["<|object_ref_end|>"] = 248048,
        ["<|box_start|>"] = 248049,
        ["<|box_end|>"] = 248050,
        ["<|quad_start|>"] = 248051,
        ["<|quad_end|>"] = 248052,
        ["<|vision_start|>"] = 248053,
        ["<|vision_end|>"] = 248054,
        ["<|vision_pad|>"] = 248055,
        ["<|image_pad|>"] = 248056,
        ["<|video_pad|>"] = 248057,
        ["<tool_call>"] = 248058,
        ["</tool_call>"] = 248059,
        ["<|fim_prefix|>"] = 248060,
        ["<|fim_middle|>"] = 248061,
        ["<|fim_suffix|>"] = 248062,
        ["<|fim_pad|>"] = 248063,
        ["<|repo_name|>"] = 248064,
        ["<|file_sep|>"] = 248065,
        ["<tool_response>"] = 248066,
        ["</tool_response>"] = 248067,
        ["<think>"] = 248068,
        ["</think>"] = 248069,
        ["<|audio_start|>"] = 248070,
        ["<|audio_end|>"] = 248071,
        ["<tts_pad>"] = 248072,
        ["<tts_text_bos>"] = 248073,
        ["<tts_text_eod>"] = 248074,
        ["<tts_text_bos_single>"] = 248075,
        ["<|audio_pad|>"] = 248076
    };

#if NET6_0
    private static readonly Lazy<ITokenizer> LegacyTokenizer = new(
        () => TokenizerBuilder.CreateTokenizer(
            DashScopeEmbeddedResource.ReadBpeFile(),
            SpecialTokens,
            SplitRegexPattern));

    private static readonly Lazy<ITokenizer> Qwen4Tokenizer = new(
        () => TokenizerBuilder.CreateTokenizer(
            DashScopeEmbeddedResource.ReadQwen4BpeFile(),
            Qwen4SpecialTokens,
            Qwen4SplitRegexPattern));

    /// <summary>
    /// Static tokenizer
    /// </summary>
    /// <remarks>
    /// It uses the legacy vocabulary, which is also the one of the methods without a model name, and loads it on
    /// the first use.
    /// </remarks>
    public static ITokenizer Tokenizer => LegacyTokenizer.Value;

    private static List<int> EncodeIds(ITokenizer tokenizer, string text)
    {
        return tokenizer.Encode(text, false);
    }

    private static string DecodeIds(ITokenizer tokenizer, int[] tokens)
    {
        return tokenizer.Decode(tokens);
    }
#else
    private static readonly Lazy<Tokenizer> LegacyTokenizer = new(
        () => CreateTokenizer(
            DashScopeEmbeddedResource.ReadBpeFile(),
            SplitRegexPattern,
            SpecialTokens));

    private static readonly Lazy<Tokenizer> Qwen4Tokenizer = new(
        () => CreateTokenizer(
            DashScopeEmbeddedResource.ReadQwen4BpeFile(),
            Qwen4SplitRegexPattern,
            Qwen4SpecialTokens));

    /// <summary>
    /// Static tokenizer
    /// </summary>
    /// <remarks>
    /// It uses the legacy vocabulary, which is also the one of the methods without a model name, and loads it on
    /// the first use.
    /// </remarks>
    public static Tokenizer Tokenizer => LegacyTokenizer.Value;

    private static List<int> EncodeIds(Tokenizer tokenizer, string text)
    {
        return tokenizer.EncodeToIds(text).ToList();
    }

    private static string DecodeIds(Tokenizer tokenizer, int[] tokens)
    {
        return tokenizer.Decode(tokens);
    }

    // the tokenizer api of DashScope encodes the text of the special tokens as plain text. The pre-tokenizer
    // is what picks the special tokens out of the text, so it gets an empty dictionary and the real one is
    // only used for decoding
    private static Tokenizer CreateTokenizer(
        Stream vocabStream,
        string splitRegexPattern,
        IReadOnlyDictionary<string, int> specialTokens)
    {
        return TiktokenTokenizer.Create(
            vocabStream,
            new RegexPreTokenizer(
                new Regex(splitRegexPattern, RegexOptions.CultureInvariant),
                new Dictionary<string, int>()),
            null,
            specialTokens);
    }
#endif

    /// <summary>
    /// Encode text.
    /// </summary>
    /// <param name="text">The text to be encoded.</param>
    /// <returns>The encoded token ids.</returns>
    public static List<int> Encode(string text)
    {
        return EncodeIds(LegacyTokenizer.Value, text);
    }

    /// <summary>
    /// Encode text with the vocabulary of the given model.
    /// </summary>
    /// <param name="text">The text to be encoded.</param>
    /// <param name="modelId">
    /// The name of the model, e.g. <c>qwen-plus</c> or <c>qwen4-max</c>. Models of the qwen3.5 and later
    /// generations use the Qwen4 vocabulary, any other name (or a null or empty one) uses the legacy one.
    /// </param>
    /// <returns>The encoded token ids.</returns>
    public static List<int> Encode(string text, string? modelId)
    {
        return EncodeIds(GetTokenizer(modelId), text);
    }

    /// <summary>
    /// Decode tokens.
    /// </summary>
    /// <param name="tokens">The tokens to be decoded</param>
    /// <returns>The decoded text.</returns>
    public static string Decode(int[] tokens)
    {
        return DecodeIds(LegacyTokenizer.Value, tokens);
    }

    /// <summary>
    /// Decode tokens with the vocabulary of the given model.
    /// </summary>
    /// <param name="tokens">The tokens to be decoded</param>
    /// <param name="modelId">
    /// The name of the model, e.g. <c>qwen-plus</c> or <c>qwen4-max</c>. Models of the qwen3.5 and later
    /// generations use the Qwen4 vocabulary, any other name (or a null or empty one) uses the legacy one.
    /// </param>
    /// <returns>The decoded text.</returns>
    public static string Decode(int[] tokens, string? modelId)
    {
        return DecodeIds(GetTokenizer(modelId), tokens);
    }

    /// <summary>
    /// Count tokens.
    /// </summary>
    /// <param name="text">Input text.</param>
    /// <returns>The number of tokens.</returns>
    public int CountTokens(string text)
    {
        return EncodeIds(LegacyTokenizer.Value, text).Count;
    }

    /// <summary>
    /// Count tokens with the vocabulary of the given model.
    /// </summary>
    /// <param name="text">Input text.</param>
    /// <param name="modelId">
    /// The name of the model, e.g. <c>qwen-plus</c> or <c>qwen4-max</c>. Models of the qwen3.5 and later
    /// generations use the Qwen4 vocabulary, any other name (or a null or empty one) uses the legacy one.
    /// </param>
    /// <returns>The number of tokens.</returns>
    public int CountTokens(string text, string? modelId)
    {
        return EncodeIds(GetTokenizer(modelId), text).Count;
    }

    /// <summary>
    /// Split text to string tokens.
    /// </summary>
    /// <param name="text">Input text.</param>
    /// <returns>The string form of each token.</returns>
    public IReadOnlyList<string> GetTokens(string text)
    {
        return GetTokens(LegacyTokenizer.Value, text);
    }

    /// <summary>
    /// Split text to string tokens with the vocabulary of the given model.
    /// </summary>
    /// <param name="text">Input text.</param>
    /// <param name="modelId">
    /// The name of the model, e.g. <c>qwen-plus</c> or <c>qwen4-max</c>. Models of the qwen3.5 and later
    /// generations use the Qwen4 vocabulary, any other name (or a null or empty one) uses the legacy one.
    /// </param>
    /// <returns>The string form of each token.</returns>
    public IReadOnlyList<string> GetTokens(string text, string? modelId)
    {
        return GetTokens(GetTokenizer(modelId), text);
    }

    /// <summary>
    /// Count tokens.
    /// </summary>
    /// <param name="text">The text to be tokenized.</param>
    /// <returns>The number of tokens.</returns>
    public static int CountTokensStatic(string text)
    {
        return EncodeIds(LegacyTokenizer.Value, text).Count;
    }

    /// <summary>
    /// Count tokens with the vocabulary of the given model.
    /// </summary>
    /// <param name="text">The text to be tokenized.</param>
    /// <param name="modelId">
    /// The name of the model, e.g. <c>qwen-plus</c> or <c>qwen4-max</c>. Models of the qwen3.5 and later
    /// generations use the Qwen4 vocabulary, any other name (or a null or empty one) uses the legacy one.
    /// </param>
    /// <returns>The number of tokens.</returns>
    public static int CountTokensStatic(string text, string? modelId)
    {
        return EncodeIds(GetTokenizer(modelId), text).Count;
    }

    /// <summary>
    /// Get tokens
    /// </summary>
    /// <param name="text">The text to tokenizers.</param>
    /// <returns>The string form of each token.</returns>
    public static IReadOnlyList<string> GetTokensStatic(string text)
    {
        return GetTokens(LegacyTokenizer.Value, text);
    }

    /// <summary>
    /// Get tokens with the vocabulary of the given model.
    /// </summary>
    /// <param name="text">The text to tokenizers.</param>
    /// <param name="modelId">
    /// The name of the model, e.g. <c>qwen-plus</c> or <c>qwen4-max</c>. Models of the qwen3.5 and later
    /// generations use the Qwen4 vocabulary, any other name (or a null or empty one) uses the legacy one.
    /// </param>
    /// <returns>The string form of each token.</returns>
    public static IReadOnlyList<string> GetTokensStatic(string text, string? modelId)
    {
        return GetTokens(GetTokenizer(modelId), text);
    }

#if NET6_0
    private static ITokenizer GetTokenizer(string? modelId)
#else
    private static Tokenizer GetTokenizer(string? modelId)
#endif
    {
        if (modelId != null && Qwen4ModelPrefixes.Any(x => modelId.StartsWith(x, StringComparison.OrdinalIgnoreCase)))
        {
            return Qwen4Tokenizer.Value;
        }

        return LegacyTokenizer.Value;
    }

#if NET6_0
    private static IReadOnlyList<string> GetTokens(ITokenizer tokenizer, string text)
#else
    private static IReadOnlyList<string> GetTokens(Tokenizer tokenizer, string text)
#endif
    {
        return EncodeIds(tokenizer, text).Select(x => DecodeIds(tokenizer, new[] { x })).ToList();
    }
}
