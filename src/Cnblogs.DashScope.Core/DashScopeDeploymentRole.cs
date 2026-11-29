namespace Cnblogs.DashScope.Core;

/// <summary>
/// A node role of a model unit deployment template, see
/// <see cref="DashScopeDeploymentTemplate.Roles"/>.
/// </summary>
/// <param name="ModelUnitSpec">The model unit type of the node, e.g. <c>MU1</c>.</param>
/// <param name="CapacityUnitPerInstance">The number of resource units of one instance: the base
/// capacity. The capacity of a deployment has to be a multiple of it.</param>
/// <param name="CapacityUnitInit">The number of resource units a deployment starts with.</param>
public record DashScopeDeploymentRole(
    string? ModelUnitSpec,
    int? CapacityUnitPerInstance,
    int? CapacityUnitInit);
