namespace Cnblogs.DashScope.Core;

/// <summary>
/// Represents a temporary API key that inherits the permissions of the key issued it.
/// </summary>
/// <param name="Token">The temporary API key, prefixed with <c>st-</c>.</param>
/// <param name="ExpiresAt">Unix timestamp(in seconds) of the moment the key expires.</param>
public record DashScopeTemporaryApiKey(string Token, int ExpiresAt);
