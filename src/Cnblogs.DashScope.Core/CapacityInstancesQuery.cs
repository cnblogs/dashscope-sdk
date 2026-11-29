namespace Cnblogs.DashScope.Core;

/// <summary>
/// The filter and the page of a capacity instances request, see
/// https://docs.bailian.console.aliyun.com/zh/model-studio/throughput-reservation-api. A member
/// that is left unset is not sent.
/// </summary>
public class CapacityInstancesQuery
{
    /// <summary>
    /// The page to return, starting from 1. Defaults to 1.
    /// </summary>
    public int? PageNo { get; set; }

    /// <summary>
    /// The number of instances per page, at most 100. Defaults to 20.
    /// </summary>
    public int? PageSize { get; set; }

    /// <summary>
    /// Whether the deleted instances are listed too, true by default.
    /// </summary>
    public bool? IncludeDeleted { get; set; }

    /// <summary>
    /// Only the instances in one of these statuses, e.g. <c>RUNNING</c> or <c>STOPPED</c>.
    /// </summary>
    public List<string>? Statuses { get; set; }

    /// <summary>
    /// Only the instances paid one of these ways, <c>pre_paid</c> or <c>post_paid</c>.
    /// </summary>
    public List<string>? ChargeTypes { get; set; }
}
