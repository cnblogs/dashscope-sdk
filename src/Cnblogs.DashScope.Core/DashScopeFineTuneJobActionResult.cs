namespace Cnblogs.DashScope.Core;

/// <summary>
/// The result of <see cref="IDashScopeClient.CancelFineTuneJobAsync"/> and
/// <see cref="IDashScopeClient.DeleteFineTuneJobAsync"/>, the operation itself carries no payload.
/// </summary>
/// <param name="RequestId">The unique id of this request.</param>
/// <param name="Output">The outcome of the operation.</param>
public record DashScopeFineTuneJobActionResult(string RequestId, DashScopeFineTuneJobActionOutput Output);
