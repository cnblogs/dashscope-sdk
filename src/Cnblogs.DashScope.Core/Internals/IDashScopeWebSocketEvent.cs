namespace Cnblogs.DashScope.Core.Internals;

internal interface IDashScopeWebSocketEvent
{
    string? Code { get; }
    string? Message { get; }
    string? RequestId { get; }
    string? Type { get; }
}
