namespace Cnblogs.DashScope.Core;

/// <summary>
/// Optional parameters for multi-model generation request.
/// </summary>
public class MultimodalParameters : IMultimodalParameters
{
    /// <inheritdoc />
    public float? TopP { get; set; }

    /// <inheritdoc />
    public int? TopK { get; set; }

    /// <inheritdoc />
    public float? Temperature { get; set; }

    /// <inheritdoc />
    public string? Style { get; set; }

    /// <inheritdoc />
    public string? Size { get; set; }

    /// <inheritdoc />
    public int? N { get; set; }

    /// <inheritdoc />
    public ulong? Seed { get; set; }

    /// <inheritdoc />
    public bool? PromptExtend { get; set; }

    /// <inheritdoc />
    public bool? Watermark { get; set; }

    /// <inheritdoc />
    public bool? IncrementalOutput { get; set; }

    /// <inheritdoc />
    public bool? VlHighResolutionImages { get; set; }

    /// <inheritdoc />
    public bool? VlEnableImageHwOutput { get; set; }

    /// <inheritdoc />
    public AsrOptions? AsrOptions { get; set; }

    /// <inheritdoc />
    public string? Format { get; set; }

    /// <inheritdoc />
    public string? SampleRate { get; set; }

    /// <inheritdoc />
    public string? VocabularyId { get; set; }

    /// <inheritdoc />
    public Dictionary<string, int>? Vocabulary { get; set; }

    /// <inheritdoc />
    public List<string>? LanguageHints { get; set; }

    /// <inheritdoc />
    public bool? SpeakerDiarizationEnabled { get; set; }

    /// <inheritdoc />
    public bool? KeepDialect { get; set; }

    /// <inheritdoc />
    public float? RepetitionPenalty { get; set; }

    /// <inheritdoc />
    public float? PresencePenalty { get; set; }

    /// <inheritdoc />
    public float? FrequencyPenalty { get; set; }

    /// <inheritdoc />
    public int? MaxTokens { get; set; }

    /// <inheritdoc />
    public int? MaxCompletionTokens { get; set; }

    /// <inheritdoc />
    public TextGenerationStop? Stop { get; set; }

    /// <inheritdoc />
    public bool? EnableThinking { get; set; }

    /// <inheritdoc />
    public int? ThinkingBudget { get; set; }

    /// <inheritdoc />
    public bool? PreserveThinking { get; set; }

    /// <inheritdoc />
    public bool? ClearThinking { get; set; }

    /// <inheritdoc />
    public string? ReasoningEffort { get; set; }

    /// <inheritdoc />
    public string? ThinkingDisplay { get; set; }

    /// <inheritdoc />
    public MultimodalOcrOptions? OcrOptions { get; set; }

    /// <inheritdoc />
    public string? NegativePrompt { get; set; }

    /// <inheritdoc />
    public bool? EnableInterleave { get; set; }

    /// <inheritdoc />
    public bool? ThinkingMode { get; set; }

    /// <inheritdoc />
    public bool? EnableSequential { get; set; }

    /// <inheritdoc />
    public List<List<List<int>>>? BboxList { get; set; }

    /// <inheritdoc />
    public List<MultimodalColorPalette>? ColorPalette { get; set; }

    /// <inheritdoc />
    public string? PromptExtendMode { get; set; }

    /// <inheritdoc />
    public string? AspectRatio { get; set; }

    /// <inheritdoc />
    public string? Resolution { get; set; }

    /// <inheritdoc />
    public string? ResultType { get; set; }

    /// <inheritdoc />
    public MultimodalSeriesAmount? SeriesAmount { get; set; }

    /// <inheritdoc />
    public string? Skill { get; set; }

    /// <inheritdoc />
    public string? Length { get; set; }

    /// <inheritdoc />
    public string? Quality { get; set; }

    /// <inheritdoc />
    public string? Background { get; set; }

    /// <inheritdoc />
    public string? OutputFormat { get; set; }

    /// <inheritdoc />
    public MultimodalMaskOptions? Mask { get; set; }

    /// <inheritdoc />
    public IEnumerable<ToolDefinition>? Tools { get; set; }

    /// <inheritdoc />
    public ToolChoice? ToolChoice { get; set; }

    /// <inheritdoc />
    public bool? ParallelToolCalls { get; set; }

    /// <inheritdoc />
    public DashScopeResponseFormat? ResponseFormat { get; set; }

    /// <inheritdoc />
    public bool? EnableSearch { get; set; }

    /// <inheritdoc />
    public bool? EnableTextImageMixed { get; set; }

    /// <inheritdoc />
    public SearchOptions? SearchOptions { get; set; }

    /// <inheritdoc />
    public bool? EnableCodeInterpreter { get; set; }

    /// <inheritdoc />
    public bool? ToolStream { get; set; }
}
