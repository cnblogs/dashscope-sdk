namespace Cnblogs.DashScope.Core.Internals;

/// <summary>
/// The wire shape of the model management responses (<c>models/limits</c>,
/// <c>models/permissions</c>). The success flag and the error fields are handled by the client
/// methods and are not part of the public types.
/// </summary>
internal record ModelManagementEnvelope<TOutput>(
    string? RequestId,
    bool? Success,
    string? Code,
    string? Message,
    TOutput? Output);
