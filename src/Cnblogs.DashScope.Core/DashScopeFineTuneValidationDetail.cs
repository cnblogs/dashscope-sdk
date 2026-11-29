namespace Cnblogs.DashScope.Core;

/// <summary>
/// The preview a checkpoint generated for one validation data of an image or video generation
/// job.
/// </summary>
public record DashScopeFineTuneValidationDetail
{
    /// <summary>
    /// The url of the generated video, answered by the video generation models. It expires 24
    /// hours after it was generated.
    /// </summary>
    public string? VideoPath { get; set; }

    /// <summary>
    /// The prompt of the validation data, from the <c>data.jsonl</c> of the validation dataset.
    /// </summary>
    public string? Prompt { get; set; }

    /// <summary>
    /// The url of the first frame image the video was generated from, answered by the video
    /// generation models.
    /// </summary>
    public string? FirstFramePath { get; set; }

    /// <summary>
    /// The url of the generated image, answered by the image generation models. It expires 24
    /// hours after it was generated.
    /// </summary>
    public string? ImgPath { get; set; }

    /// <summary>
    /// The width of the generated image.
    /// </summary>
    public int? Width { get; set; }

    /// <summary>
    /// The height of the generated image.
    /// </summary>
    public int? Height { get; set; }

    /// <summary>
    /// The training step the checkpoint was saved at.
    /// </summary>
    public int? Step { get; set; }

    /// <summary>
    /// The epoch the checkpoint was saved at.
    /// </summary>
    public int? Epoch { get; set; }

    /// <summary>
    /// The seed the preview was generated with.
    /// </summary>
    public int? Seed { get; set; }

    /// <summary>
    /// The position of the validation data in the dataset, starting from 0.
    /// </summary>
    public int? Idx { get; set; }

    /// <summary>
    /// How the preview was generated, e.g. <c>acc</c>.
    /// </summary>
    public string? EvalInferenceMode { get; set; }

    /// <summary>
    /// The engine that generated the preview, e.g. <c>diffsynth_engine</c>.
    /// </summary>
    public string? EvalBackend { get; set; }

    /// <summary>
    /// The path of the evaluation model on the platform.
    /// </summary>
    public string? EvalModel { get; set; }
}
