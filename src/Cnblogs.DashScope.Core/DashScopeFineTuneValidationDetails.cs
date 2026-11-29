namespace Cnblogs.DashScope.Core;

/// <summary>
/// The previews a checkpoint of an image or video generation job generated for the validation
/// dataset, returned by
/// <see cref="IDashScopeClient.GetFineTuneJobValidationDetailsAsync"/>, one page per call.
/// </summary>
/// <param name="RequestId">The unique id of this request.</param>
/// <param name="Output">The page: the previews of the validation data and the paging.</param>
public record DashScopeFineTuneValidationDetails(string RequestId, DashScopeFineTuneValidationDetailPage Output);
