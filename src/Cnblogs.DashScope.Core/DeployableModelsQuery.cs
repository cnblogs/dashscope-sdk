namespace Cnblogs.DashScope.Core;

/// <summary>
/// The filter and the page of a deployable models request, see
/// https://docs.bailian.console.aliyun.com/zh/model-studio/model-deployment-api-reference. A
/// member that is left unset is not sent.
/// </summary>
public class DeployableModelsQuery
{
    /// <summary>
    /// The page to return, starting from 1. Defaults to 1.
    /// </summary>
    public int? PageNo { get; set; }

    /// <summary>
    /// The number of models per page, at most 100. Defaults to 50.
    /// </summary>
    public int? PageSize { get; set; }

    /// <summary>
    /// <c>base</c> (the default) for the system models, <c>custom</c> for the fine-tuned models.
    /// </summary>
    public string? ModelSource { get; set; }

    /// <summary>
    /// <c>v1.0</c> answers every plan of a model with its deployment templates and model unit
    /// types, they are left out when it is null.
    /// </summary>
    public string? Version { get; set; }

    /// <summary>
    /// <c>dtu</c> answers the DTU purchase templates of the models instead of the catalog, the
    /// <see cref="Version"/> is of no use then.
    /// </summary>
    public string? Plan { get; set; }
}
