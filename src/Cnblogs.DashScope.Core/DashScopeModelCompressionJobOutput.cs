using System.Text.Json.Serialization;
using Cnblogs.DashScope.Core.Internals;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// The details of a model compression job.
/// </summary>
public record DashScopeModelCompressionJobOutput
{
    /// <summary>
    /// The unique id of the job, e.g. <c>quant-202604111200-a1b2</c>.
    /// </summary>
    public string JobId { get; set; } = string.Empty;

    /// <summary>
    /// The name of the job.
    /// </summary>
    public string? JobName { get; set; }

    /// <summary>
    /// The description of the job.
    /// </summary>
    public string? JobDescription { get; set; }

    /// <summary>
    /// The status of the job: <c>PENDING</c>, <c>QUEUING</c>, <c>RUNNING</c>, <c>CANCELING</c>,
    /// <c>SUCCEEDED</c>, <c>FAILED</c> or <c>CANCELED</c>.
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// The id of the model that is compressed.
    /// </summary>
    public string? Model { get; set; }

    /// <summary>
    /// The id of the base model.
    /// </summary>
    public string? BaseModel { get; set; }

    /// <summary>
    /// The id of the compression template in use.
    /// </summary>
    public string? TemplateId { get; set; }

    /// <summary>
    /// The name of the compression template.
    /// </summary>
    public string? TemplateName { get; set; }

    /// <summary>
    /// The description of the compression template.
    /// </summary>
    public string? TemplateDescription { get; set; }

    /// <summary>
    /// The type of the job, <c>quantization</c>.
    /// </summary>
    public string? TrainingType { get; set; }

    /// <summary>
    /// The compression type, <c>quantization</c>.
    /// </summary>
    public string? CompressType { get; set; }

    /// <summary>
    /// The hyper parameters in effect, the ones the user may see.
    /// </summary>
    public Dictionary<string, object?>? HyperParameters { get; set; }

    /// <summary>
    /// The ids of the custom calibration datasets of the job.
    /// </summary>
    public List<string>? CustomCalibrationFileIds { get; set; }

    /// <summary>
    /// The id the compressed model gets, <c>{base model}-{suffix}-{job id}</c>. The service
    /// answers it from the creation of the job on, although the documentation announces it for a
    /// succeeded job only; the model exists once the job succeeded. Deploy it with this id.
    /// </summary>
    public string? QuantizedOutput { get; set; }

    /// <summary>
    /// The workspace the job belongs to, the one the <c>X-DashScope-WorkSpace</c> header named
    /// when the job was created. Not in the documentation.
    /// </summary>
    public string? WorkspaceId { get; set; }

    /// <summary>
    /// The id of the user the job belongs to. Not in the documentation.
    /// </summary>
    public string? UserIdentity { get; set; }

    /// <summary>
    /// The id of the user who created the job. Not in the documentation; the service answered it
    /// for one job and left it empty for another, both created through the API.
    /// </summary>
    public string? Creator { get; set; }

    /// <summary>
    /// The id of the user who changed the job last. Not in the documentation.
    /// </summary>
    public string? Modifier { get; set; }

    /// <summary>
    /// The creation time of the job.
    /// </summary>
    [JsonConverter(typeof(DashScopeDateTimeConvertor))]
    public DateTime? CreateTime { get; set; }

    /// <summary>
    /// The time the job started.
    /// </summary>
    [JsonConverter(typeof(DashScopeDateTimeConvertor))]
    public DateTime? StartTime { get; set; }

    /// <summary>
    /// The time the job ended.
    /// </summary>
    [JsonConverter(typeof(DashScopeDateTimeConvertor))]
    public DateTime? EndTime { get; set; }

    /// <summary>
    /// The error of a failed job, null while the job did not fail.
    /// </summary>
    public DashScopeModelCompressionError? Error { get; set; }

    /// <summary>
    /// The group of the job, <c>quantization</c>.
    /// </summary>
    public string? Group { get; set; }

    /// <summary>
    /// The GPU seconds the job consumed.
    /// </summary>
    public int? Usage { get; set; }
}
