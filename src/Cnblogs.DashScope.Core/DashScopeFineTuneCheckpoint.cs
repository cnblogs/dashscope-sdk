using System.Text.Json.Serialization;
using Cnblogs.DashScope.Core.Internals;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// A checkpoint of a fine-tune job: a snapshot of the model parameters saved while the job
/// trained. A checkpoint that succeeded can be exported and deployed.
/// </summary>
public record DashScopeFineTuneCheckpoint
{
    /// <summary>
    /// The unique id of the checkpoint: the job id and the checkpoint name, joined with a colon
    /// by the text generation models. The facechain model leaves it out.
    /// </summary>
    public string? CheckpointId { get; set; }

    /// <summary>
    /// The full name of the checkpoint: the job id and the checkpoint name, joined with a colon
    /// by the text generation models and with a hyphen by the facechain model.
    /// </summary>
    public string? FullName { get; set; }

    /// <summary>
    /// The name of the checkpoint, <c>checkpoint-{step}</c>. Pass it to
    /// <see cref="IDashScopeClient.ExportFineTuneJobCheckpointAsync"/> and to the validation
    /// detail queries.
    /// </summary>
    public string Checkpoint { get; set; } = string.Empty;

    /// <summary>
    /// The id of the fine-tune job the checkpoint belongs to.
    /// </summary>
    public string JobId { get; set; } = string.Empty;

    /// <summary>
    /// The training step the checkpoint was saved at. The speech synthesis models encode two
    /// epochs in it: the language model epoch times 10000 plus the flow matching epoch.
    /// </summary>
    public int Step { get; set; }

    /// <summary>
    /// The status of the checkpoint: <c>SUCCEEDED</c> when it is ready to be deployed,
    /// <c>PENDING</c> while it is not.
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// The id of the model of the checkpoint, deploy it with this id. Only answered when
    /// <see cref="Status"/> is <c>SUCCEEDED</c>.
    /// </summary>
    public string? ModelName { get; set; }

    /// <summary>
    /// The name of the model as the console shows it, the name of the job. Only the text
    /// generation models answer it.
    /// </summary>
    public string? ModelDisplayName { get; set; }

    /// <summary>
    /// The creation time of the checkpoint.
    /// </summary>
    [JsonConverter(typeof(DashScopeDateTimeConvertor))]
    public DateTime? CreateTime { get; set; }

    /// <summary>
    /// The time the checkpoint expires.
    /// </summary>
    [JsonConverter(typeof(DashScopeDateTimeConvertor))]
    public DateTime? ExpireTime { get; set; }

    /// <summary>
    /// Whether the model of the checkpoint was deleted. Only the text generation models answer
    /// it.
    /// </summary>
    public bool? OutputModelDeleted { get; set; }
}
