namespace Cnblogs.DashScope.Core;

/// <summary>
/// Represents the fetch result of an asynchronous task.
/// </summary>
/// <param name="RequestId">The unique id of this query request.</param>
/// <param name="Output">The task output.</param>
/// <param name="Usage">The task usage.</param>
/// <param name="Model">
/// The model name of the task, e.g. <c>text-embedding-async-v2</c>. The field is absent in some
/// legacy task query responses, where this property reads as <see langword="null" />.
/// </param>
/// <typeparam name="TOutput">The type of task output.</typeparam>
/// <typeparam name="TUsage">The type of task usage.</typeparam>
public record DashScopeTask<TOutput, TUsage>(
    string RequestId,
    TOutput Output,
    TUsage? Usage = null,
    string? Model = null)
    where TUsage : class;
