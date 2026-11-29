namespace Cnblogs.DashScope.Core.Internals;

/// <summary>
/// The wire shape of the model limits responses. The success flag and the error fields are
/// handled by the client methods and are not part of the public types.
/// </summary>
internal record ModelLimitsEnvelope<TOutput>(
    string? RequestId,
    bool? Success,
    string? Code,
    string? Message,
    TOutput? Output);
