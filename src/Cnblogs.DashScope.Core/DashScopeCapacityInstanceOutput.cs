namespace Cnblogs.DashScope.Core;

/// <summary>
/// A capacity instance of a throughput reservation: one purchase of throughput under the model
/// code of the reservation.
/// </summary>
public record DashScopeCapacityInstanceOutput
{
    /// <summary>
    /// The model code of the throughput reservation the instance belongs to.
    /// </summary>
    public string? ModelServiceId { get; set; }

    /// <summary>
    /// The id of the instance.
    /// </summary>
    public string? InstanceId { get; set; }

    /// <summary>
    /// How the instance is paid: <c>pre_paid</c> or <c>post_paid</c>.
    /// </summary>
    public string? ChargeType { get; set; }

    /// <summary>
    /// The status of the instance, e.g. <c>WAIT_TO_DEPLOY</c>, <c>RUNNING</c>,
    /// <c>SCALING</c>, <c>STOPPED</c>, <c>SUSPENDED</c> or <c>FAILED</c>.
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// The status as the console shows it, e.g. <c>CREATING</c>. Not documented.
    /// </summary>
    public string? DisplayStatus { get; set; }

    /// <summary>
    /// Whether the instance was released. A released instance is recognized by this member, not
    /// by the stopped status alone.
    /// </summary>
    public bool? Deleted { get; set; }

    /// <summary>
    /// The throughput the instance currently serves with.
    /// </summary>
    public DashScopePtuCapacity? EffectiveCapacity { get; set; }

    /// <summary>
    /// The throughput the instance was bought with.
    /// </summary>
    public DashScopePtuCapacity? ConfiguredCapacity { get; set; }

    /// <summary>
    /// The throughput a running change aims at, null once the instance is stable.
    /// </summary>
    public DashScopePtuCapacity? TargetCapacity { get; set; }

    /// <summary>
    /// The pre-paid purchase settings of the instance.
    /// </summary>
    public DashScopePrePaidInfo? PrePaidInfo { get; set; }

    /// <summary>
    /// When the pre-paid instance took effect.
    /// </summary>
    public DateTimeOffset? GmtEffective { get; set; }

    /// <summary>
    /// When the pre-paid instance expires.
    /// </summary>
    public DateTimeOffset? GmtExpired { get; set; }

    /// <summary>
    /// Whether the instance may be scaled right now.
    /// </summary>
    public bool? CanScale { get; set; }

    /// <summary>
    /// Whether the instance may be renewed right now.
    /// </summary>
    public bool? CanRenew { get; set; }

    /// <summary>
    /// Whether the automatic renewal may be turned on.
    /// </summary>
    public bool? CanEnableAutoRenew { get; set; }

    /// <summary>
    /// Whether the automatic renewal may be turned off.
    /// </summary>
    public bool? CanDisableAutoRenew { get; set; }

    /// <summary>
    /// Whether the instance may be released. A pre-paid instance still has to be unsubscribed
    /// through the billing flow first.
    /// </summary>
    public bool? CanDelete { get; set; }

    /// <summary>
    /// Why the instance failed.
    /// </summary>
    public string? FailReason { get; set; }

    /// <summary>
    /// The creation time of the instance.
    /// </summary>
    public DateTimeOffset? GmtCreated { get; set; }

    /// <summary>
    /// The time of the last change of the instance.
    /// </summary>
    public DateTimeOffset? GmtModified { get; set; }

    /// <summary>
    /// The time the instance was released.
    /// </summary>
    public DateTimeOffset? GmtDeleted { get; set; }
}
