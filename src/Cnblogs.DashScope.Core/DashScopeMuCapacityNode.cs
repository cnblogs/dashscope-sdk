namespace Cnblogs.DashScope.Core;

/// <summary>
/// The capacity of one node of a model unit deployment, see
/// <see cref="DashScopeDeploymentOutput.MuCapacity"/>.
/// </summary>
/// <param name="BaseCapacity">The number of resource units of one instance.</param>
/// <param name="ModelUnitSpec">The model unit type of the node.</param>
/// <param name="ReadyCapacity">The number of resource units that are ready to serve.</param>
/// <param name="Capacity">The number of resource units of the node, the target while it scales.</param>
public record DashScopeMuCapacityNode(
    int? BaseCapacity,
    string? ModelUnitSpec,
    int? ReadyCapacity,
    int? Capacity);
