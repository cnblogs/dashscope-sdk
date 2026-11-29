namespace Cnblogs.DashScope.Core;

/// <summary>
/// The rate limit update of one model, see
/// https://docs.bailian.console.aliyun.com/zh/model-studio/update-model-rate-limits. A member that
/// is null is not changed by an overlay, every member has to be left unset for a deletion.
/// </summary>
/// <param name="Model">The model id to update, e.g. <c>qwen-plus</c>.</param>
/// <param name="OperationType"><c>OVERLAY</c> (default) merges the given members into the current
/// limits, <c>DELETE</c> removes the workspace level limits of the model.</param>
/// <param name="RequestLimit">The requests per minute limit (QPM) to set, 0 blocks the requests.</param>
/// <param name="RequestLimitPeriod">The period of <see cref="RequestLimit"/> in seconds, 60 by default, e.g. 60 means per minute.</param>
/// <param name="UsageLimit">The token usage limit per minute (TPM) to set. The service rejects a usage limit for a model without a request limit.</param>
/// <param name="UsageLimitPeriod">The period of <see cref="UsageLimit"/> in seconds, 60 by default.</param>
public record DashScopeUpdateModelLimit(
    string Model,
    string? OperationType = null,
    int? RequestLimit = null,
    int? RequestLimitPeriod = null,
    int? UsageLimit = null,
    int? UsageLimitPeriod = null);
