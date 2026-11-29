namespace Cnblogs.DashScope.Core;

/// <summary>
/// A model import job, returned by <see cref="IDashScopeClient.CreateModelImportJobAsync"/> and
/// <see cref="IDashScopeClient.GetModelImportJobAsync"/>.
/// </summary>
/// <param name="RequestId">The unique id of this request.</param>
/// <param name="Output">The import job.</param>
public record DashScopeModelImportJob(string RequestId, DashScopeModelImportJobOutput Output);
