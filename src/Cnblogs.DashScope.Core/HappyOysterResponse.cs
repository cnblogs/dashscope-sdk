namespace Cnblogs.DashScope.Core;

/// <summary>
/// The response of a HappyOyster Open API call. A failed call throws a <see cref="DashScopeException"/>
/// instead, so <see cref="Data"/> always is the output of a successful call.
/// </summary>
/// <param name="RequestId">The unique id of this request, for troubleshooting.</param>
/// <param name="Data">The output of the call.</param>
/// <typeparam name="TData">The type of the output.</typeparam>
public record HappyOysterResponse<TData>(string RequestId, TData Data);
