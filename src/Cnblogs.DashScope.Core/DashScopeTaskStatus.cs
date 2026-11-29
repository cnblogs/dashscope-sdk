using System.Text.Json.Serialization;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// Represents status of DashScope task.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum DashScopeTaskStatus
{
    /// <summary>
    /// Task not running yet.
    /// </summary>
    Pending = 1,

    /// <summary>
    /// Task is running.
    /// </summary>
    Running = 2,

    /// <summary>
    /// Task has succeeded.
    /// </summary>
    /// <remarks>If task contains multiple subtask, then this means at lease one subtask has been succeeded.</remarks>
    Succeeded = 3,

    /// <summary>
    /// Task has failed.
    /// </summary>
    Failed = 4,

    /// <summary>
    /// Task status unknown, usually because the task is not exits.
    /// </summary>
    Unknown = 5,

    /// <summary>
    /// Task has been canceled. Tasks can only be canceled while pending,
    /// otherwise the cancel request fails with UnsupportedOperation.
    /// </summary>
    Canceled = 6,

    /// <summary>
    /// Task is waiting for a free slot to run. Fine-tune jobs only, one job of an account runs at a time.
    /// </summary>
    Queuing = 7,

    /// <summary>
    /// A cancel was requested and the task is stopping. Fine-tune jobs only.
    /// </summary>
    Canceling = 8
}
