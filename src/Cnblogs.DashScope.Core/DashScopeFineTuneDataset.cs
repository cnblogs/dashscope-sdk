using System.Text.Json.Serialization;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// A dataset of a fine-tune job, the item of <see cref="DashScopeCreateFineTuneJobRequest.TrainingDatasets"/>
/// and of <see cref="DashScopeFineTuneJobOutput.TrainingDatasets"/>. The text generation and speech
/// synthesis models take their datasets this way, the image generation and video generation models
/// and facechain take file ids in <see cref="DashScopeCreateFineTuneJobRequest.TrainingFileIds"/>
/// instead.
/// </summary>
/// <param name="DataSourceType">How the dataset is accessed: <c>file_id</c> for a file uploaded via
/// <see cref="IDashScopeClient.UploadFilesAsync"/> with the purpose <c>fine-tune</c>, or
/// <c>oss_mount</c> for a path of an OSS bucket.</param>
/// <param name="FileId">The id of the uploaded file, required when <paramref name="DataSourceType"/>
/// is <c>file_id</c>.</param>
/// <param name="MountStorage">The OSS location to mount, required when
/// <paramref name="DataSourceType"/> is <c>oss_mount</c>.</param>
/// <param name="DeclaredMountSource">Answered by the service only: whether the dataset was declared
/// as a mounted source. Its wire name is camelCase unlike every other member, null in a request.</param>
public record DashScopeFineTuneDataset(
    string DataSourceType,
    string? FileId = null,
    DashScopeMountStorage? MountStorage = null,
    [property: JsonPropertyName("declaredMountSource")] bool? DeclaredMountSource = null);
