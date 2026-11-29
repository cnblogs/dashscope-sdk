namespace Cnblogs.DashScope.Core;

/// <summary>
/// A capacity operation of a throughput reservation: the asynchronous purchase, scaling,
/// renewal or release of a capacity instance. Poll it until its status is <c>SUCCEEDED</c> or
/// <c>FAILED</c>.
/// </summary>
public record DashScopeCapacityOperationOutput
{
    /// <summary>
    /// The id of the operation.
    /// </summary>
    public string? OperationId { get; set; }

    /// <summary>
    /// The request id of the request that started the operation. It differs from the request id
    /// of the lookup.
    /// </summary>
    public string? RequestId { get; set; }

    /// <summary>
    /// The type of the operation: <c>CREATE</c>, <c>SCALE</c>, <c>RENEW</c>, <c>DELETE</c>, or
    /// <c>STOP</c> and <c>REFUND</c> caused by the lifecycle.
    /// </summary>
    public string? OperationType { get; set; }

    /// <summary>
    /// The status of the operation: <c>PROCESSING</c> (running or queued), <c>SUCCEEDED</c> or
    /// <c>FAILED</c>.
    /// </summary>
    public string? OperationStatus { get; set; }

    /// <summary>
    /// The model code of the throughput reservation.
    /// </summary>
    public string? ModelServiceId { get; set; }

    /// <summary>
    /// The id of the capacity instance, missing while the purchase order is still being processed.
    /// </summary>
    public string? InstanceId { get; set; }

    /// <summary>
    /// The status of the instance before the operation.
    /// </summary>
    public string? FromStatus { get; set; }

    /// <summary>
    /// The current status of the instance.
    /// </summary>
    public string? CurrentStatus { get; set; }

    /// <summary>
    /// The error code of a failed operation.
    /// </summary>
    public string? ErrorCode { get; set; }

    /// <summary>
    /// The error message of a failed operation.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// The creation time of the operation.
    /// </summary>
    public DateTimeOffset? GmtCreated { get; set; }

    /// <summary>
    /// The time the operation finished.
    /// </summary>
    public DateTimeOffset? GmtFinished { get; set; }
}
