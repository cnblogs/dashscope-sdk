using System.Text.Json.Serialization;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// The token usage data of multimodal generation request.
/// </summary>
public class MultimodalTokenUsage
{
    /// <summary>
    /// The token usage of model output.
    /// </summary>
    public int OutputTokens { get; set; }

    /// <summary>
    /// The total token usage of model input.
    /// </summary>
    public int InputTokens { get; set; }

    /// <summary>
    /// The token usage of input image.
    /// </summary>
    public int? ImageTokens { get; set; }

    /// <summary>
    /// The token usage of input audio.
    /// </summary>
    public int? AudioTokens { get; set; }

    /// <summary>
    /// The token usage of input video.
    /// </summary>
    public int? VideoTokens { get; set; }

    /// <summary>
    /// Count of cached tokens.
    /// </summary>
    /// <remarks>
    /// The documented position of this field is <see cref="PromptTokensDetails"/>.CachedTokens;
    /// the flat form is an undocumented variant kept for compatibility. Prefer
    /// <see cref="PromptTokensDetails"/> when reading cached token counts.
    /// </remarks>
    public int? CachedTokens { get; set; }

    /// <summary>
    /// Count of total tokens.
    /// </summary>
    public int? TotalTokens { get; set; }

    /// <summary>
    /// Height of generated image from model.
    /// </summary>
    public int? Height { get; set; }

    /// <summary>
    /// Width of generated image from model.
    /// </summary>
    public int? Width { get; set; }

    /// <summary>
    /// Count of generated image.
    /// </summary>
    public int? ImageCount { get; set; }

    /// <summary>
    /// The credits consumed by the task, calculated from the token usage and rounded up
    /// to two decimal places. Returned by vidu-i2.5 image models; kling-v4 image and long
    /// image generation report the same name with up to three decimal places.
    /// </summary>
    public double? CreditsConsumed { get; set; }

    /// <summary>
    /// The width of the final output image. Returned by qwen-image-3.0 series
    /// in place of <see cref="Width"/>.
    /// </summary>
    public int? OutputWidth { get; set; }

    /// <summary>
    /// The height of the final output image. Returned by qwen-image-3.0 series
    /// in place of <see cref="Height"/>.
    /// </summary>
    public int? OutputHeight { get; set; }

    /// <summary>
    /// The count of the input images, 0 for text-to-image. Returned by qwen-image-3.0 series
    /// and kling-v4 image / long image generation.
    /// </summary>
    public int? InputImageCount { get; set; }

    /// <summary>
    /// The count of the output images. Returned by qwen-image-3.0 series
    /// in place of <see cref="ImageCount"/>.
    /// </summary>
    public int? OutputImageCount { get; set; }

    /// <summary>
    /// The billing tier of the input images by the pixel area of the output resolution:
    /// <c>qima_input_1k</c> (at most 2250000 pixels) or <c>qima_input_2k</c>.
    /// Returned by qwen-image-3.0 series.
    /// </summary>
    public string? InputImageType { get; set; }

    /// <summary>
    /// The billing tier of the output images by the pixel area of the output resolution:
    /// <c>qima_output_1k</c> (at most 2250000 pixels) or <c>qima_output_2k</c>.
    /// Returned by qwen-image-3.0 series.
    /// </summary>
    public string? OutputImageType { get; set; }

    /// <summary>
    /// The size of the generated image, in <c>width*height</c> pixels.
    /// Returned by image generation tasks of kling / vidu models.
    /// </summary>
    public string? Size { get; set; }

    /// <summary>
    /// The resolution tier of the generated image (e.g. 1080, 2K).
    /// Returned by image generation tasks of kling / vidu models.
    /// </summary>
    [JsonPropertyName("SR")]
    public string? SR { get; set; }

    /// <summary>
    /// The scene of the long image, ecommerce or webpage. Returned by
    /// kling-v4-long-image-generation tasks.
    /// </summary>
    public string? Skill { get; set; }

    /// <summary>
    /// The length of the product detail page (short, medium or long). Returned by
    /// kling-v4-long-image-generation tasks with the ecommerce skill.
    /// </summary>
    public string? Length { get; set; }

    /// <summary>
    /// The details of input token usage.
    /// </summary>
    public MultimodalInputTokenDetails? InputTokensDetails { get; set; }

    /// <summary>
    /// The details of output token usage.
    /// </summary>
    public MultimodalOutputTokenDetails? OutputTokensDetails { get; set; }

    /// <summary>
    /// The details of prompt token usage. (e.g. cached tokens)
    /// </summary>
    public MultimodalPromptTokenDetails? PromptTokensDetails { get; set; }

    /// <summary>
    /// Usages of plugins.
    /// </summary>
    public DashScopePluginUsages? Plugins { get; set; }

    /// <summary>
    /// The character count of the input text. Returned by speech synthesis models
    /// (qwen3-tts-flash, MiniMax speech).
    /// </summary>
    public int? Characters { get; set; }

    /// <summary>
    /// The count of voice clone unlock billings. Returned by MiniMax speech models on the
    /// first synthesis with a cloned voice (the unlock fee is charged once), absent afterwards.
    /// </summary>
    public int? Count { get; set; }

    /// <summary>
    /// The duration of the audio, in seconds. Returned by speech recognition models
    /// (qwen3-asr-flash) and speech transcription tasks (qwen3-asr-flash-filetrans).
    /// </summary>
    public int? Seconds { get; set; }

    /// <summary>
    /// The duration of the processed audio, in seconds. Returned by recorded speech
    /// recognition of the Fun-ASR-Flash / Qwen-Audio-3.x-ASR-Flash models.
    /// </summary>
    public int? Duration { get; set; }
}
