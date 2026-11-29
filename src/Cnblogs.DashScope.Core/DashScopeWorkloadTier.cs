namespace Cnblogs.DashScope.Core;

/// <summary>
/// One tier of the standard workload of a DTU template.
/// </summary>
/// <param name="Spec">The specifications of the tier: the input and the output length, the time
/// to the first token, the time per output token and the cache hit rate.</param>
public record DashScopeWorkloadTier(List<DashScopeWorkloadSpec>? Spec);
