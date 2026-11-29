namespace Cnblogs.DashScope.Core;

/// <summary>
/// The rate limit quotas of one model.
/// </summary>
/// <param name="Model">The model id.</param>
/// <param name="WorkspaceId">The id of the workspace the quotas belong to.</param>
/// <param name="ModelLimit">The account level limit, the total upper bound of the model for the whole account.</param>
/// <param name="WorkspaceLimit">The workspace level limit, set per workspace with
/// <see cref="IDashScopeClient.UpdateModelLimitsAsync"/> and null when none was set. The limits of
/// every workspace of the account may not exceed <paramref name="ModelLimit"/> in total.</param>
public record DashScopeModelQuota(
    string Model,
    string WorkspaceId,
    DashScopeRateLimit ModelLimit,
    DashScopeRateLimit? WorkspaceLimit);
