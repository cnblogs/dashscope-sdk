namespace Cnblogs.DashScope.Core;

/// <summary>
/// The filters and the page of a model permissions request, see
/// https://docs.bailian.console.aliyun.com/zh/model-studio/list-model-permissions. A filter that
/// is left unset is not sent, the service then lists the models the workspace may authorize.
/// </summary>
public class ModelPermissionsQuery
{
    /// <summary>
    /// The text to search for in the model names and ids, e.g. <c>qwen</c>. The match is fuzzy.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The model id to look up, e.g. <c>qwen-plus</c>. The match is exact.
    /// </summary>
    public string? Model { get; set; }

    /// <summary>
    /// The page to return, starting from 1. Defaults to 1.
    /// </summary>
    public int? PageNo { get; set; }

    /// <summary>
    /// The number of models per page, at most 200. Defaults to 20.
    /// </summary>
    public int? PageSize { get; set; }

    /// <summary>
    /// The scope of the list: <c>AUTHORIZABLE</c> (the default) lists every model the workspace
    /// may authorize, <c>AUTHORIZED</c> only the ones it is authorized for.
    /// </summary>
    public string? AuthorizationScope { get; set; }

    /// <summary>
    /// The permission the authorized scope filters by, <c>INFERENCE</c> (the only supported
    /// value) is the default. It is only used together with the authorized scope.
    /// </summary>
    public string? Action { get; set; }
}
