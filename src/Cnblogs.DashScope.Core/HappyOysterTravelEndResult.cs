namespace Cnblogs.DashScope.Core;

/// <summary>
/// The result of <see cref="IDashScopeClient.HappyOysterEndTravelAsync"/>. Ending a travel that
/// already ended returns its final state again.
/// </summary>
/// <param name="EncryptedTravelId">The encrypted id of the travel.</param>
/// <param name="Status">completed for a normal end, failed when the travel was ended with a fail
/// code such as TRAVEL_NO_STREAM_AUTO_END.</param>
/// <param name="EndedAt">The time the travel ended.</param>
/// <param name="DurationSec">The duration of the video in seconds, null when no video was produced.</param>
/// <param name="ErrorCode">The reason of a failed end, e.g. TRAVEL_NO_STREAM_AUTO_END.</param>
/// <param name="ErrorMessage">The description of <see cref="ErrorCode"/>.</param>
/// <param name="ResumedAtSec">The position a rewind resumed at, in seconds. Not documented, null
/// unless the travel was rewound.</param>
/// <param name="ActualRewindToSec">The position a rewind landed at, in seconds. Not documented,
/// null unless the travel was rewound.</param>
public record HappyOysterTravelEndResult(
    string EncryptedTravelId,
    string Status,
    DateTimeOffset? EndedAt = null,
    int? DurationSec = null,
    string? ErrorCode = null,
    string? ErrorMessage = null,
    double? ResumedAtSec = null,
    double? ActualRewindToSec = null);
