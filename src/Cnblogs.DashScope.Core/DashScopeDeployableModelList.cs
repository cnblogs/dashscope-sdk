using System.Text.Json.Serialization;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// The models a deployment can be created from, returned by
/// <see cref="IDashScopeClient.ListDeployableModelsAsync"/>.
/// </summary>
/// <param name="RequestId">The unique id of this request.</param>
/// <param name="Output">The page: the models and the paging.</param>
public record DashScopeDeployableModelList(string RequestId, DashScopeDeployableModelPage Output);
