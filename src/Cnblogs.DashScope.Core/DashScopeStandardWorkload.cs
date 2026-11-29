namespace Cnblogs.DashScope.Core;

/// <summary>
/// The standard workload a DTU template is sized for, see
/// <see cref="DashScopeDeploymentTemplate.StandardWorkload"/>.
/// </summary>
/// <param name="Tiers">The workload tiers of the template, each described by its
/// <see cref="DashScopeWorkloadSpec">specifications</see>.</param>
/// <param name="InputTpmUnit">The input throughput one unit of the template provides.</param>
/// <param name="OutputTpmUnit">The output throughput one unit of the template provides.</param>
public record DashScopeStandardWorkload(
    List<DashScopeWorkloadTier>? Tiers,
    DashScopeTpmUnit? InputTpmUnit,
    DashScopeTpmUnit? OutputTpmUnit);
