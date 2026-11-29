namespace Cnblogs.DashScope.Core;

/// <summary>
/// The page data of a <see cref="IDashScopeClient.ListDeployableModelsAsync"/> response.
/// </summary>
/// <param name="Models">The models of the page.</param>
/// <param name="PageNo">The page index, starting from 1.</param>
/// <param name="PageSize">The page size of the request.</param>
/// <param name="Total">The number of models matching the request.</param>
public record DashScopeDeployableModelPage(
    List<DashScopeDeployableModel> Models,
    int? PageNo,
    int? PageSize,
    long? Total);
