namespace Cnblogs.DashScope.Core;

/// <summary>
/// The throughput that can be bought for one dimension, see
/// <see cref="DashScopeDeploymentTemplate.InputTpmQuota"/>.
/// </summary>
/// <param name="Init">The lowest throughput that can be bought.</param>
/// <param name="Max">The highest throughput that can be bought. Zero means there is no quota
/// left to buy, not that it is unlimited.</param>
/// <param name="Step">The throughput has to be a multiple of the step, counted from zero.</param>
public record DashScopeTpmQuota(long? Init, long? Max, long? Step);
