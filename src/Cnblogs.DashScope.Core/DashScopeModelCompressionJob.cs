namespace Cnblogs.DashScope.Core;

/// <summary>
/// A model compression job, returned by <see cref="IDashScopeClient.CreateModelCompressionJobAsync"/>
/// and <see cref="IDashScopeClient.GetModelCompressionJobAsync"/>.
/// </summary>
/// <param name="RequestId">The unique id of this request.</param>
/// <param name="Output">The compression job.</param>
public record DashScopeModelCompressionJob(string RequestId, DashScopeModelCompressionJobOutput Output);
