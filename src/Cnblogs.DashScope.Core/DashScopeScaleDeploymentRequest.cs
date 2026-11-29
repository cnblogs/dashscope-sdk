namespace Cnblogs.DashScope.Core;

/// <summary>
/// Represents the request payload for scaling a deployment via
/// <see cref="IDashScopeClient.ScaleDeploymentAsync"/>. The capacity is the absolute value after
/// the change, not a delta. One request type serves the model unit deployments and the
/// throughput reservations, the members a plan needs are optional and documented per plan.
/// </summary>
public class DashScopeScaleDeploymentRequest
{
    /// <summary>
    /// The capacity instance of the throughput reservation to scale. It may be left out while
    /// the reservation holds a single undeleted instance.
    /// </summary>
    public string? InstanceId { get; set; }

    /// <summary>
    /// The number of resource units after the change, a multiple of the base capacity of the
    /// template. The coupled (non PD separated) templates of the <c>mu</c> plan.
    /// </summary>
    public int? Capacity { get; set; }

    /// <summary>
    /// The prefill capacity after the change. The PD separated templates of the <c>mu</c> plan.
    /// </summary>
    public int? PrefillCapacity { get; set; }

    /// <summary>
    /// The decode capacity after the change. The PD separated templates of the <c>mu</c> plan.
    /// </summary>
    public int? DecodeCapacity { get; set; }

    /// <summary>
    /// The throughput of the capacity instance after the change, in tokens a minute.
    /// </summary>
    public DashScopePtuCapacity? PtuCapacity { get; set; }

    /// <summary>
    /// The throughput of the DTU deployment after the change, in tokens a minute. The input and
    /// the output throughput have to move in the same direction.
    /// </summary>
    public DashScopeDtuCapacity? DtuCapacity { get; set; }

    /// <summary>
    /// The pre-paid purchase settings of a throughput reservation. The saved ones are reused
    /// when it is null.
    /// </summary>
    public DashScopePrePaidInfo? PrePaidInfo { get; set; }

    /// <summary>
    /// <c>UPGRADE</c> or <c>DOWNGRADE</c>. The service decides when it is null; a given value has
    /// to match the direction of the change.
    /// </summary>
    public string? OrderType { get; set; }
}
