namespace Cnblogs.DashScope.Core;

/// <summary>
/// The throughput a DTU deployment is bought with, in tokens a minute, see
/// <see cref="DashScopeCreateDeploymentRequest.DtuCapacity"/>. Both values have to lie within
/// the range the DTU template of the model answers
/// (<see cref="DashScopeDeploymentTemplate.InputTpmQuota"/> and
/// <see cref="DashScopeDeploymentTemplate.OutputTpmQuota"/>), and they have to be the same
/// multiple of their steps.
/// </summary>
/// <param name="InputTpm">The input capacity, in tokens a minute.</param>
/// <param name="OutputTpm">The output capacity, in tokens a minute.</param>
public record DashScopeDtuCapacity(long InputTpm, long OutputTpm);
