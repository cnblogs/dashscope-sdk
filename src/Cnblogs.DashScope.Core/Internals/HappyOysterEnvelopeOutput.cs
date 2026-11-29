namespace Cnblogs.DashScope.Core.Internals;

/// <summary>
/// The business part of a HappyOyster Open API response: <see cref="Code"/> is 0 on success and a
/// business error code otherwise, e.g. 400000 for an invalid parameter, 403001 for an unknown
/// world or 404000 for an unknown travel.
/// </summary>
/// <typeparam name="TData">The type of the output.</typeparam>
internal record HappyOysterEnvelopeOutput<TData>(int? Code, string? Message, TData? Data);
