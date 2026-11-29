namespace Cnblogs.DashScope.Core;

/// <summary>
/// Represents the request payload for renewing a capacity instance of a throughput reservation
/// via <see cref="IDashScopeClient.RenewCapacityInstanceAsync"/>. Only a pre-paid instance can be
/// renewed.
/// </summary>
public class DashScopeRenewCapacityInstanceRequest
{
    /// <summary>
    /// The renewal settings.
    /// </summary>
    public DashScopePrePaidInfo PrePaidInfo { get; set; } = new();

    /// <summary>
    /// Whether the throughput changes with the renewal, false by default.
    /// </summary>
    public bool? IsChange { get; set; }

    /// <summary>
    /// The throughput after the renewal, in tokens a minute. The configured throughput is kept when it is
    /// null; a value that differs from the current throughput requires
    /// <see cref="IsChange"/> to be true.
    /// </summary>
    public DashScopePtuCapacity? PtuCapacity { get; set; }
}
