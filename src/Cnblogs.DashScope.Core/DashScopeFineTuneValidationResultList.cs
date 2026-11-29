namespace Cnblogs.DashScope.Core;

/// <summary>
/// The checkpoints of an image or video generation job that produced a preview for the
/// validation dataset, returned by
/// <see cref="IDashScopeClient.ListFineTuneJobValidationResultsAsync"/>. The checkpoints that
/// failed the validation are left out.
/// </summary>
/// <param name="RequestId">The unique id of this request.</param>
/// <param name="Output">The checkpoints, empty until the job finished.</param>
public record DashScopeFineTuneValidationResultList(
    string RequestId,
    List<DashScopeFineTuneValidationResult> Output);
