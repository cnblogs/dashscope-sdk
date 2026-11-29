namespace Cnblogs.DashScope.Core;

/// <summary>
/// Represents the request payload for importing a model from OSS via
/// <see cref="IDashScopeClient.CreateModelImportJobAsync"/>.
/// </summary>
public class DashScopeCreateModelImportJobRequest
{
    /// <summary>
    /// The name of the base model the imported model was tuned from, e.g. <c>qwen3-8b</c>. Only
    /// some base models can be imported (the Qwen3, Qwen3-VL, Qwen2.5 and Qwen2.5-VL families at
    /// the time of writing), any other is rejected with status 400 <c>InvalidParameter</c>
    /// (<c>Model import is not supported for base model: ...</c>).
    /// </summary>
    public string ModelName { get; set; } = string.Empty;

    /// <summary>
    /// The display name of the imported model, at most 50 characters. The base model name is
    /// used when it is null.
    /// </summary>
    public string? DisplayName { get; set; }

    /// <summary>
    /// The source of the import, currently <c>oss</c> only: any other value is rejected with
    /// status 400 <c>InvalidParameter</c> (<c>Unsupported import source</c>).
    /// </summary>
    public string Source { get; set; } = "oss";

    /// <summary>
    /// The tuning type of the model: <c>lora</c> for a LoRA model. The documentation also names
    /// <c>full</c>, but the live API refused it with status 403 <c>AccessDenied</c>
    /// (<c>No import access for base model: ...</c>): only LoRA models can be imported. Any other
    /// value is rejected with status 400 <c>InvalidParameter</c> (<c>Invalid weight type</c>).
    /// </summary>
    public string WeightType { get; set; } = string.Empty;

    /// <summary>
    /// The OSS location holding the model files. Their structure and safety are validated after
    /// the job is created: a path that holds no model files fails the job, it is not rejected.
    /// </summary>
    public DashScopeModelImportStorage StorageInfo { get; set; } = new(string.Empty, string.Empty);
}
