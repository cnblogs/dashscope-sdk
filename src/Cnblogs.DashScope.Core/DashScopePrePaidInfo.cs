namespace Cnblogs.DashScope.Core;

/// <summary>
/// The pre-paid purchase and automatic renewal settings of a deployment or of a throughput
/// reservation capacity instance, see <see cref="DashScopeCreateDeploymentRequest.PrePaidInfo"/>.
/// </summary>
public class DashScopePrePaidInfo
{
    /// <summary>
    /// The billing cycle: <c>Month</c> (the DTU deployments), <c>Day</c> (the default, by day) or
    /// <c>Hour</c> (a fixed window of 8 hours, the standard tier of the throughput reservations
    /// only). The value is case sensitive.
    /// </summary>
    public string? PricingCycle { get; set; }

    /// <summary>
    /// The duration to buy or to renew: days for the <c>Day</c> cycle, 8 for the <c>Hour</c> cycle
    /// and months for the <c>Month</c> cycle.
    /// </summary>
    public int? Duration { get; set; }

    /// <summary>
    /// Whether to renew the purchase automatically. It has to be false for the <c>Hour</c> cycle.
    /// </summary>
    public bool? AutoRenewal { get; set; }

    /// <summary>
    /// The duration of every automatic renewal, required once
    /// <see cref="AutoRenewal"/> is true.
    /// </summary>
    public int? AutoRenewalDuration { get; set; }

    /// <summary>
    /// The unit of the automatic renewal cycle, e.g. <c>Day</c>.
    /// </summary>
    public string? AutoRenewalCycle { get; set; }
}
