using System.Text.Json.Serialization;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// Explicit cache creation details.
/// </summary>
/// <param name="Ephemeral5MInputTokens">Token count used to create an explicit cache with 5 minutes TTL.</param>
/// <param name="Ephemeral1HInputTokens">Token count used to create an explicit cache with 1 hour TTL
/// (<see cref="CacheControlOptions.Ttl"/> set to <c>1h</c>). Not in the documentation; the models that read the TTL
/// answer it next to <paramref name="Ephemeral5MInputTokens"/>.</param>
public record CacheCreationDetails(
    [property: JsonPropertyName("ephemeral_5m_input_tokens")] int? Ephemeral5MInputTokens = null,
    [property: JsonPropertyName("ephemeral_1h_input_tokens")] int? Ephemeral1HInputTokens = null);
