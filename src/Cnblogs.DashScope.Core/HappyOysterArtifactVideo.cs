namespace Cnblogs.DashScope.Core;

/// <summary>
/// One video variant of a completed HappyOyster travel, see <see cref="HappyOysterTravelArtifacts.Video"/>.
/// </summary>
/// <param name="Url">The download url of the video, null unless the status is ready.</param>
/// <param name="Status">ready, processing (the composition is still running) or unavailable (the
/// composition failed).</param>
/// <param name="Resolution">The resolution of the video, e.g. 480p or 720p.</param>
/// <param name="DurationSec">The duration of the video in seconds, null while it is not available.</param>
/// <param name="BillingDurationSec">The duration that is billed, in seconds. Not documented.</param>
public record HappyOysterArtifactVideo(
    string? Url,
    string Status,
    string? Resolution = null,
    int? DurationSec = null,
    int? BillingDurationSec = null);
