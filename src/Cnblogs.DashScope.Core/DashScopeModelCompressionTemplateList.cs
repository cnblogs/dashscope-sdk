namespace Cnblogs.DashScope.Core;

/// <summary>
/// The models that can be compressed and their compression templates, returned by
/// <see cref="IDashScopeClient.ListModelCompressionTemplatesAsync"/>.
/// </summary>
/// <param name="RequestId">The unique id of this request.</param>
/// <param name="Output">The base models and the custom models with their templates.</param>
public record DashScopeModelCompressionTemplateList(string RequestId, DashScopeModelCompressionTemplateOutput Output);
