namespace Cnblogs.DashScope.Core;

/// <summary>
/// A plan a model can be deployed with.
/// </summary>
/// <param name="Plan">The plan, e.g. <c>mu</c>, <c>ptu_v2</c>, <c>lora</c> or <c>dtu</c>.</param>
/// <param name="Templates">The deployment templates of the plan. The <c>mu</c> and the
/// <c>dtu</c> plans have templates, the others have none.</param>
public record DashScopeDeploymentPlan(string Plan, List<DashScopeDeploymentTemplate>? Templates);
