namespace Cnblogs.DashScope.Core;

/// <summary>
/// A lightweight snapshot of a HappyOyster travel in <see cref="HappyOysterTravelList"/>.
/// </summary>
/// <param name="EncryptedTravelId">The encrypted id of the travel.</param>
/// <param name="Status">The lifecycle status: init, pending, running, paused (Directing and Acting
/// only), failed or completed.</param>
/// <param name="EncryptedWorldId">The encrypted id of the world the travel is based on.</param>
/// <param name="Mode">The experience mode of the travel, the value of a <see cref="HappyOysterMode"/>
/// member. It is null once the world was deleted.</param>
/// <param name="DurationSec">The duration of the video in seconds, null while the travel runs, when
/// it failed or when the duration is not available yet.</param>
/// <param name="BillingDurationSec">The duration that is billed, in seconds. Not documented.</param>
/// <param name="CreatedAt">The time the travel started.</param>
/// <param name="EndedAt">The time the travel ended, null while it runs.</param>
/// <param name="ErrorCode">The reason of a failed travel, e.g. TRAVEL_SESSION_INIT_FAILED. Only
/// returned for a failed travel.</param>
/// <param name="ErrorMessage">The English description of <see cref="ErrorCode"/>.</param>
public record HappyOysterTravelListItem(
    string EncryptedTravelId,
    string Status,
    string EncryptedWorldId,
    int? Mode = null,
    int? DurationSec = null,
    int? BillingDurationSec = null,
    DateTimeOffset? CreatedAt = null,
    DateTimeOffset? EndedAt = null,
    string? ErrorCode = null,
    string? ErrorMessage = null);
