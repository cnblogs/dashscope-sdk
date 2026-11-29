namespace Cnblogs.DashScope.Core;

/// <summary>
/// The rate limits configured for a model. A member that is null is not limited, for
/// <see cref="UsageLimit"/> and <see cref="RequestLimit"/> the workspace level limit falls back
/// to the account level one.
/// </summary>
/// <param name="RequestLimit">The maximum number of requests allowed per <see cref="RequestLimitPeriod"/> seconds, e.g. a value of 60 with a period of 60 means 60 requests per minute (QPM).</param>
/// <param name="RequestLimitPeriod">The period of <see cref="RequestLimit"/> in seconds, 60 means per minute, 1 means per second.</param>
/// <param name="UsageLimit">The maximum token usage allowed per <see cref="UsageLimitPeriod"/> seconds (TPM).</param>
/// <param name="UsageLimitField">The usage type <see cref="UsageLimit"/> applies to, e.g. <c>total_tokens</c>.</param>
/// <param name="UsageLimitPeriod">The period of <see cref="UsageLimit"/> in seconds.</param>
/// <param name="AsyncUserQueueLimit">The maximum number of asynchronous tasks waiting in the queue.</param>
/// <param name="AsyncUserConcurrencyLimit">The maximum number of asynchronous tasks running at the same time.</param>
public record DashScopeRateLimit(
    int? RequestLimit,
    int? RequestLimitPeriod,
    int? UsageLimit,
    string? UsageLimitField,
    int? UsageLimitPeriod,
    int? AsyncUserQueueLimit,
    int? AsyncUserConcurrencyLimit);
