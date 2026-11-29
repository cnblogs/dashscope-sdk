namespace Cnblogs.DashScope.Core;

/// <summary>
/// The filter and the page of a deployments request, see
/// https://docs.bailian.console.aliyun.com/zh/model-studio/get-deployment-api. A member that is
/// left unset is not sent.
/// </summary>
public class DeploymentsQuery
{
    /// <summary>
    /// The page to return, starting from 1. Defaults to 1.
    /// </summary>
    public int? PageNo { get; set; }

    /// <summary>
    /// The number of deployments per page, at most 100. Defaults to 10.
    /// </summary>
    public int? PageSize { get; set; }

    /// <summary>
    /// Only the deployments of this plan, e.g. <c>dtu</c> or <c>ptu</c>. Every deployment when
    /// it is null. The throughput reservations are filtered by <c>ptu</c>, the tier is not a
    /// value of it.
    /// </summary>
    public string? Plan { get; set; }
}
