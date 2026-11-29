namespace Cnblogs.DashScope.Core;

/// <summary>
/// One specification of a workload tier, e.g. the time to the first token in milliseconds.
/// </summary>
/// <param name="Unit">The unit of the value, e.g. <c>tokens</c>, <c>ms</c> or <c>%</c>.</param>
/// <param name="DisplayText">The name of the specification.</param>
/// <param name="Value">The value of the specification.</param>
/// <param name="Key">The key of the specification, e.g. <c>input_length</c> or <c>ttft</c>.</param>
public record DashScopeWorkloadSpec(string? Unit, string? DisplayText, double? Value, string? Key);
