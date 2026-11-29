namespace Cnblogs.DashScope.Core;

/// <summary>
/// The filters, the order and the page of a model compression jobs request, see
/// https://docs.bailian.console.aliyun.com/zh/model-studio/model-compression-api. A member that
/// is left unset is not sent.
/// </summary>
public class ModelCompressionJobsQuery
{
    /// <summary>
    /// Only the jobs in this status are listed, e.g. <c>RUNNING</c> or <c>SUCCEEDED</c>.
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// Only the jobs of this source model are listed.
    /// </summary>
    public string? Model { get; set; }

    /// <summary>
    /// Only the jobs of this compression template are listed.
    /// </summary>
    public string? TemplateId { get; set; }

    /// <summary>
    /// Only the jobs of this quantization specification are listed, e.g. <c>w4a16</c>.
    /// </summary>
    public string? QuantSpec { get; set; }

    /// <summary>
    /// Only the jobs of this quantization algorithm are listed, e.g. <c>gptq</c>.
    /// </summary>
    public string? QuantMethod { get; set; }

    /// <summary>
    /// Only the jobs that started no earlier than this time are listed, e.g.
    /// <c>2026-04-01</c> or <c>2026-04-01 08:00:00</c>.
    /// </summary>
    public string? StartTime { get; set; }

    /// <summary>
    /// Only the jobs that ended no later than this time are listed, in the same formats as
    /// <see cref="StartTime"/>.
    /// </summary>
    public string? EndTime { get; set; }

    /// <summary>
    /// Only the jobs whose name contains this text are listed.
    /// </summary>
    public string? JobName { get; set; }

    /// <summary>
    /// Only the jobs whose id contains this text are listed.
    /// </summary>
    public string? JobId { get; set; }

    /// <summary>
    /// The keyword to search for. Without <see cref="SelectKey"/> it matches the job id and the
    /// job name, with it the selected field only.
    /// </summary>
    public string? SearchKey { get; set; }

    /// <summary>
    /// The field <see cref="SearchKey"/> matches: <c>job_id</c> or <c>job_name</c>.
    /// </summary>
    public string? SelectKey { get; set; }

    /// <summary>
    /// The field to order by, <c>create_time</c> only.
    /// </summary>
    public string? SortBy { get; set; }

    /// <summary>
    /// The order direction: <c>asc</c> or <c>desc</c> (the default).
    /// </summary>
    public string? SortOrder { get; set; }

    /// <summary>
    /// The page to return, starting from 1. Defaults to 1.
    /// </summary>
    public int? PageNo { get; set; }

    /// <summary>
    /// The number of jobs per page, at most 100. Defaults to 10.
    /// </summary>
    public int? PageSize { get; set; }
}
