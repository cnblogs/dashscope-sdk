using System.Text.Json.Serialization;

namespace Cnblogs.DashScope.Core.Internals;

/// <summary>
/// The wire shape of a HappyOyster Open API response: the business envelope of the service
/// wrapped in the request id envelope of the gateway. The request id of the gateway envelope is
/// snake case like the other APIs, the business envelope is camelCase. The business code and the
/// message are handled by <see cref="DashScopeClientCore"/> and are not part of the public types.
/// </summary>
/// <typeparam name="TData">The type of the output.</typeparam>
internal record HappyOysterEnvelope<TData>(
    [property: JsonPropertyName("request_id")] string? RequestId,
    HappyOysterEnvelopeOutput<TData>? Output);
