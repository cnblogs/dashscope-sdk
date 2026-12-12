using System.Text.Json.Serialization;
using Cnblogs.DashScope.Core.Internals;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// The details of a deployment. One type serves every plan, the members a plan answers are
/// optional and documented per plan.
/// </summary>
public record DashScopeDeploymentOutput
{
    /// <summary>
    /// The model code of the deployment, the unique identifier to query, scale, stop and delete
    /// it with, and the model to call.
    /// </summary>
    public string DeployedModel { get; set; } = string.Empty;

    /// <summary>
    /// The name of the service as the console shows it.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The model the deployment serves.
    /// </summary>
    public string? ModelName { get; set; }

    /// <summary>
    /// The base model of the deployed model.
    /// </summary>
    public string? BaseModel { get; set; }

    /// <summary>
    /// The status of the deployment, e.g. <c>PENDING</c>, <c>DEPLOYING</c>, <c>RUNNING</c>
    /// (serving, and billed), <c>SCALING</c>, <c>UPDATING</c>, <c>STOPPING</c>, <c>STOPPED</c>
    /// (not billed), <c>STARTING</c>, <c>FAILED</c>, <c>DELETING</c>. For a throughput
    /// reservation it is the status of its model code, not of every capacity instance.
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// The number of resource units of the deployment.
    /// </summary>
    public int? Capacity { get; set; }

    /// <summary>
    /// The number of resource units that are ready to serve.
    /// </summary>
    public int? ReadyCapacity { get; set; }

    /// <summary>
    /// The number of resource units of one instance.
    /// </summary>
    public int? BaseCapacity { get; set; }

    /// <summary>
    /// The id of the workspace the deployment belongs to.
    /// </summary>
    public string? WorkspaceId { get; set; }

    /// <summary>
    /// How the deployment is paid: <c>post_paid</c> or <c>pre_paid</c>.
    /// </summary>
    public string? ChargeType { get; set; }

    /// <summary>
    /// The plan of the deployment, e.g. <c>mu</c>, <c>lora</c>, <c>ptu</c>, <c>ptu_v2</c>,
    /// <c>dtu</c> or <c>mr</c>.
    /// </summary>
    public string? Plan { get; set; }

    /// <summary>
    /// The routing configuration of a model routing deployment (the <c>mr</c> plan). Its
    /// <see cref="DashScopeRoutingConfig.OfflineModelIds"/> are answered by the lookup only.
    /// </summary>
    public DashScopeRoutingConfig? RoutingConfig { get; set; }

    /// <summary>
    /// The model unit type of a model unit deployment, e.g. <c>MU1</c>.
    /// </summary>
    public string? ModelUnitSpec { get; set; }

    /// <summary>
    /// The limit of requests a minute.
    /// </summary>
    public long? RpmLimit { get; set; }

    /// <summary>
    /// The limit of requests a minute, the DTU deployments answer it under this name.
    /// </summary>
    public long? QpmLimit { get; set; }

    /// <summary>
    /// The limit of tokens a minute.
    /// </summary>
    public long? TpmLimit { get; set; }

    /// <summary>
    /// The capacity per node of a model unit deployment: the <c>unified</c> node, or the
    /// <c>prefill</c> and the <c>decode</c> nodes of a PD separated template.
    /// </summary>
    public Dictionary<string, DashScopeMuCapacityNode>? MuCapacity { get; set; }

    /// <summary>
    /// The throughput a DTU deployment was bought with.
    /// </summary>
    public DashScopeDtuCapacity? DtuCapacity { get; set; }

    /// <summary>
    /// The throughput of the deployment, answered by the throughput reservations.
    /// </summary>
    public DashScopePtuCapacity? PtuCapacity { get; set; }

    /// <summary>
    /// The pre-paid purchase settings.
    /// </summary>
    public DashScopePrePaidInfo? PrePaidInfo { get; set; }

    /// <summary>
    /// The id of the pre-paid instance. It is not the model code.
    /// </summary>
    public string? PrePaidInstanceId { get; set; }

    /// <summary>
    /// When the pre-paid purchase expires.
    /// </summary>
    public string? PrePaidGmtExpired { get; set; }

    /// <summary>
    /// The creation time of the deployment.
    /// </summary>
    [JsonConverter(typeof(DashScopeDateTimeConvertor))]
    public DateTime? GmtCreate { get; set; }

    /// <summary>
    /// The time of the last change of the deployment.
    /// </summary>
    [JsonConverter(typeof(DashScopeDateTimeConvertor))]
    public DateTime? GmtModified { get; set; }

    /// <summary>
    /// The account that created the deployment.
    /// </summary>
    public string? Creator { get; set; }

    /// <summary>
    /// The account that changed the deployment last.
    /// </summary>
    public string? Modifier { get; set; }

    /// <summary>
    /// Why the deployment failed, answered in the failed status.
    /// </summary>
    public string? FailReason { get; set; }

    /// <summary>
    /// Whether the model runs in the thinking mode.
    /// </summary>
    public bool? EnableThinking { get; set; }

    /// <summary>
    /// The maximum context length of the deployment.
    /// </summary>
    public int? MaxContextLength { get; set; }

    /// <summary>
    /// The quantization precision of the deployment.
    /// </summary>
    public string? QuantizationPrecision { get; set; }

    /// <summary>
    /// The id of the capacity operation a write on a throughput reservation started, poll it
    /// with <see cref="IDashScopeClient.GetCapacityOperationAsync"/>.
    /// </summary>
    public string? OperationId { get; set; }

    /// <summary>
    /// The id of the capacity instance of a throughput reservation. It is missing while the
    /// purchase order is still being processed.
    /// </summary>
    public string? InstanceId { get; set; }

    /// <summary>
    /// The tier of a throughput reservation: <c>ptu_fast</c> or <c>ptu_default</c>.
    /// </summary>
    public string? PtuServiceTier { get; set; }

    /// <summary>
    /// What happens to the traffic that exceeds the reserved throughput: <c>enable</c> bills it
    /// per token, <c>disable</c> answers it with 429.
    /// </summary>
    public string? OverflowStrategy { get; set; }
}
