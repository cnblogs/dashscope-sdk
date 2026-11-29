namespace Cnblogs.DashScope.Core;

/// <summary>
/// The OSS location a model import job reads the model files from, see
/// <see cref="DashScopeCreateModelImportJobRequest.StorageInfo"/> and
/// https://docs.bailian.console.aliyun.com/zh/model-studio/custom-models-api.
/// </summary>
/// <param name="BucketName">The name of the bucket, in a domestic region. The bucket has to be
/// tagged <c>bailian-datahub-access=read</c> and the Bailian service linked role has to be
/// authorized for OSS, both is done in the console; a bucket the service cannot read is rejected
/// when the job is created.</param>
/// <param name="ObjectKey">The path prefix holding the model files, ending with a slash, e.g.
/// <c>models/qwen3-32b-lora/</c>. The files have to sit directly in it: <c>adapter_model.safetensors</c>,
/// <c>adapter_config.json</c> and <c>config.json</c>. A path without the trailing slash is rejected
/// when the job is created (<c>InvalidParameter</c>); the root of the bucket and a path that holds
/// no model files are accepted, the job fails afterwards (<c>Import.OssPathMissing</c>).</param>
public record DashScopeModelImportStorage(string BucketName, string ObjectKey);
