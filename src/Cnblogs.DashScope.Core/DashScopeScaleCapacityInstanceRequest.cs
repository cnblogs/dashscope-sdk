namespace Cnblogs.DashScope.Core;

/// <summary>
/// Represents the request payload for scaling a capacity instance of a throughput reservation
/// via <see cref="IDashScopeClient.ScaleCapacityInstanceAsync"/>. The capacity is the absolute
/// value after the change, not a delta.
/// </summary>
public class DashScopeScaleCapacityInstanceRequest
{
    /// <summary>
    /// The throughput of the instance after the change, in tokens a minute.
    /// </summary>
    public DashScopePtuCapacity PtuCapacity { get; set; } = new(null, null);

    /// <summary>
    /// <c>UPGRADE</c> or <c>DOWNGRADE</c>. The service decides when it is null; a given value has
    /// to match the direction of the change.
    /// </summary>
    public string? OrderType { get; set; }
}
