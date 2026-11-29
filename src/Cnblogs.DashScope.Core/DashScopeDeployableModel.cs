namespace Cnblogs.DashScope.Core;

/// <summary>
/// A model a deployment can be created from, with the plans it supports and their templates.
/// </summary>
/// <param name="ModelName">The id of the model, pass it as the model name of a deployment.</param>
/// <param name="Plans">The plans the model can be deployed with. Only answered when the request
/// asked for version <c>v1.0</c>.</param>
public record DashScopeDeployableModel(string ModelName, List<DashScopeDeploymentPlan>? Plans);
