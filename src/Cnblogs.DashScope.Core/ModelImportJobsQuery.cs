namespace Cnblogs.DashScope.Core;

/// <summary>
/// The filter and the page of a model import jobs request, see
/// https://docs.bailian.console.aliyun.com/zh/model-studio/custom-models-api. A member that is
/// left unset is not sent.
/// </summary>
public class ModelImportJobsQuery
{
    /// <summary>
    /// The page to return, starting from 1. Defaults to 1, a smaller page number is answered
    /// with the first page.
    /// </summary>
    public int? PageNo { get; set; }

    /// <summary>
    /// The number of jobs per page, at most 100 (a larger one is rejected). Defaults to 10.
    /// </summary>
    public int? PageSize { get; set; }

    /// <summary>
    /// Only the jobs in this status are listed, e.g. <c>SUCCESSED</c> (the service spells it this
    /// way, <c>SUCCEEDED</c> matches no job). A value the service does not know is not rejected,
    /// it matches no job.
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// Only the job of this model is listed. It is the exact, system generated model id of the
    /// response (<see cref="DashScopeModelImportJobOutput.ModelName"/>), not the display name.
    /// </summary>
    public string? ModelName { get; set; }
}
