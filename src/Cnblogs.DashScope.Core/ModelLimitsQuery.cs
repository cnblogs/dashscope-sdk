namespace Cnblogs.DashScope.Core;

/// <summary>
/// The filters and the page of a model limits request, see
/// https://docs.bailian.console.aliyun.com/zh/model-studio/list-quotas. A filter that is left
/// unset is not sent, the service then returns the quotas of every model of the page.
/// </summary>
public class ModelLimitsQuery
{
    /// <summary>
    /// The model name to search for, e.g. <c>qwen</c>. The match is fuzzy.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The model id to look up, e.g. <c>qwen3.8-max</c>. The match is exact.
    /// </summary>
    public string? Model { get; set; }

    /// <summary>
    /// The page to return, starting from 1. Defaults to 1.
    /// </summary>
    public int? PageNo { get; set; }

    /// <summary>
    /// The number of models per page. Defaults to 20.
    /// </summary>
    public int? PageSize { get; set; }
}
