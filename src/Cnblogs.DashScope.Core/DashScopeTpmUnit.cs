namespace Cnblogs.DashScope.Core;

/// <summary>
/// The throughput one unit of a DTU template provides, see
/// <see cref="DashScopeStandardWorkload"/>.
/// </summary>
/// <param name="Unit">The unit of the value, e.g. <c>kTPM/单元</c>.</param>
/// <param name="Value">The throughput of the unit.</param>
public record DashScopeTpmUnit(string? Unit, double? Value);
