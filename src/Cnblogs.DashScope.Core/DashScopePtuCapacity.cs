namespace Cnblogs.DashScope.Core;

/// <summary>
/// The throughput a deployment or a throughput reservation is bought with, see
/// <see cref="DashScopeCreateDeploymentRequest.PtuCapacity"/>.
/// </summary>
/// <param name="InputTpm">The input capacity, in tokens a minute. A throughput reservation
/// (<c>plan</c> <c>ptu</c>) starts at 200,000 in steps of 10,000, which the billing names 200 kTPM
/// in steps of 10 kTPM; the API documentation calls the unit kTPM, but the service counts tokens.</param>
/// <param name="OutputTpm">The output capacity, in tokens a minute. A throughput reservation starts
/// at 20,000 in steps of 1,000.</param>
/// <param name="ThinkingOutputTpm">The reserved capacity of the thinking output. Only some
/// models of the <c>ptu_v2</c> deployments support it.</param>
public record DashScopePtuCapacity(long? InputTpm, long? OutputTpm, long? ThinkingOutputTpm = null)
{
    /// <summary>
    /// The input capacity under the name the <c>ptu_v2</c> deployments answer it: the update of
    /// the overflow strategy of a throughput reservation answers the reservation this way.
    /// </summary>
    public long? InputTpmQuota { get; init; }

    /// <summary>
    /// The output capacity under the name the <c>ptu_v2</c> deployments answer it.
    /// </summary>
    public long? OutputTpmQuota { get; init; }
}
