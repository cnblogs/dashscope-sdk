namespace Cnblogs.DashScope.Core;

/// <summary>
/// Represents the request payload for adding a capacity instance to a throughput reservation via
/// <see cref="IDashScopeClient.AddCapacityInstanceAsync"/>.
/// </summary>
public class DashScopeAddCapacityInstanceRequest
{
    /// <summary>
    /// How the instance is paid: <c>PRE_PAY</c> (pre-paid) or <c>POST_PAY</c> (post-paid). The
    /// value is case sensitive.
    /// </summary>
    public string BillingMethod { get; set; } = string.Empty;

    /// <summary>
    /// The throughput of the new instance, in tokens a minute.
    /// </summary>
    public DashScopePtuCapacity PtuCapacity { get; set; } = new(null, null);

    /// <summary>
    /// The pre-paid purchase settings, required for a pre-paid instance.
    /// </summary>
    public DashScopePrePaidInfo? PrePaidInfo { get; set; }
}
