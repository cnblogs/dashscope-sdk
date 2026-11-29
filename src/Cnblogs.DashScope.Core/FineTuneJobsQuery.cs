namespace Cnblogs.DashScope.Core;

/// <summary>
/// The filter and the page of a fine-tune jobs request, see
/// https://docs.bailian.console.aliyun.com/zh/model-studio/get-fine-tuning-job-api. A member that is
/// left unset is not sent, the service then lists the jobs of every model of the page.
/// </summary>
public class FineTuneJobsQuery
{
    /// <summary>
    /// The id of the base model, only the jobs tuning this model are listed when it is set,
    /// e.g. <c>qwen3-8b</c>. The match is exact.
    /// </summary>
    public string? Model { get; set; }

    /// <summary>
    /// The page to return, starting from 1. Defaults to 1.
    /// </summary>
    public int? PageNo { get; set; }

    /// <summary>
    /// The number of jobs per page, at most 1000. Defaults to 10.
    /// </summary>
    public int? PageSize { get; set; }
}
