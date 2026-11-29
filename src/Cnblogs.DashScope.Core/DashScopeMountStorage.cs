namespace Cnblogs.DashScope.Core;

/// <summary>
/// The OSS location a fine-tune dataset is mounted from, see
/// <see cref="DashScopeFineTuneDataset.MountStorage"/>.
/// </summary>
/// <param name="Region">The region of the bucket, <c>cn-beijing</c> or <c>ap-southeast-1</c>.</param>
/// <param name="Bucket">The name of the bucket.</param>
/// <param name="FilePath">The object key of the dataset: the data.jsonl of a dataset holding several
/// files. The dataset folder has to be uploaded to the bucket uncompressed, zip files are not
/// supported.</param>
public record DashScopeMountStorage(string Region, string Bucket, string FilePath);
