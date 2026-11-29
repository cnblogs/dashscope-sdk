namespace Cnblogs.DashScope.Core;

/// <summary>
/// The result of <see cref="IDashScopeClient.CancelModelCompressionJobAsync"/> and
/// <see cref="IDashScopeClient.DeleteModelCompressionJobAsync"/>, the operation itself carries
/// no payload.
/// </summary>
/// <param name="RequestId">The unique id of this request.</param>
/// <param name="Output">The outcome of the operation, <c>success</c> when it was accepted. Unlike
/// the fine-tune jobs, which answer an object with a status, the service answers a plain string
/// although the documentation shows <c>{ "status": "success" }</c>.</param>
public record DashScopeModelCompressionJobActionResult(string RequestId, string Output);
