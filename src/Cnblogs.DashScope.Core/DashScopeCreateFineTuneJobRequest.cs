namespace Cnblogs.DashScope.Core;

/// <summary>
/// Represents the request payload for creating a fine-tune job via <see cref="IDashScopeClient.CreateFineTuneJobAsync"/>.
/// </summary>
public class DashScopeCreateFineTuneJobRequest
{
    /// <summary>
    /// The base model to fine-tune, e.g. <c>facechain-finetune</c>, or the model another
    /// fine-tune job produced (to tune an already tuned model again).
    /// </summary>
    public string Model { get; set; } = string.Empty;

    /// <summary>
    /// The training files, 1~10 items, either public urls or file ids uploaded via
    /// <see cref="IDashScopeClient.UploadFilesAsync"/> (or both). This is how the facechain
    /// portrait model and the image and video generation models take their training data,
    /// the text generation and speech synthesis models use <see cref="TrainingDatasets"/> instead.
    /// </summary>
    public List<string> TrainingFileIds { get; set; } = new();

    /// <summary>
    /// The validation files of the image and video generation models, the same kind of items
    /// as <see cref="TrainingFileIds"/>. The models split the training files themselves when it
    /// is null. Not sent when it is null.
    /// </summary>
    public List<string>? ValidationFileIds { get; set; }

    /// <summary>
    /// The training datasets of the text generation and speech synthesis models. Not sent when
    /// it is null.
    /// </summary>
    public List<DashScopeFineTuneDataset>? TrainingDatasets { get; set; }

    /// <summary>
    /// The validation (test) datasets, of the same structure as <see cref="TrainingDatasets"/>.
    /// When it is null the service splits the training data into a training and a validation
    /// part itself.
    /// </summary>
    public List<DashScopeFineTuneDataset>? ValidationDatasets { get; set; }

    /// <summary>
    /// The tuning method: <c>cpt</c>, <c>sft</c>, <c>efficient_sft</c>, <c>dpo_full</c> or
    /// <c>dpo_lora</c>. Not sent when it is null.
    /// </summary>
    public string? TrainingType { get; set; }

    /// <summary>
    /// The hyper parameters of the training. The supported keys and their defaults depend on the
    /// model and on <see cref="TrainingType"/>, the official docs list them per model family;
    /// the values are sent as they are, so a parameter documented as a string (such as
    /// <c>learning_rate</c> of the text generation models) has to be passed as a string.
    /// Not sent when it is null.
    /// </summary>
    public Dictionary<string, object?>? HyperParameters { get; set; }

    /// <summary>
    /// The name of the job, defaults to the job id. Not sent when it is null.
    /// </summary>
    public string? JobName { get; set; }

    /// <summary>
    /// The name of the tuned model. Not sent when it is null.
    /// </summary>
    public string? ModelName { get; set; }

    /// <summary>
    /// The suffix appended to the id of the tuned model. Not sent when it is null.
    /// </summary>
    public string? FinetunedOutputSuffix { get; set; }
}
