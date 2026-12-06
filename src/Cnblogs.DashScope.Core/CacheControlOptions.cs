namespace Cnblogs.DashScope.Core;

/// <summary>
/// Explicit context cache marker on a content block, the model caches the prefix
/// from the start of the messages array to the content block that carries it.
/// </summary>
public class CacheControlOptions
{
    /// <summary>
    /// The cache type, no need to change, defaults to "ephemeral".
    /// </summary>
    public string Type { get; set; } = "ephemeral";

    /// <summary>
    /// How long the cache lives, <c>5m</c> (the default) or <c>1h</c>; a hit within the lifetime renews it. The documentation
    /// lists kimi-k3.1-pro and kimi-k3 for <c>1h</c>, qwen4-max accepts it as well. The tokens that created the cache are
    /// reported in <see cref="CacheCreationDetails.Ephemeral5MInputTokens"/> or
    /// <see cref="CacheCreationDetails.Ephemeral1HInputTokens"/>, by the lifetime.
    /// </summary>
    public string? Ttl { get; set; }
}
