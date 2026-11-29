namespace Cnblogs.DashScope.Core;

/// <summary>
/// The videos of a completed HappyOyster travel, returned by
/// <see cref="IDashScopeClient.HappyOysterGetTravelArtifactsAsync"/>. The composition of the
/// variants may still run after the travel completed, poll until <see cref="ComposeStatus"/> is ready.
/// </summary>
/// <param name="EncryptedTravelId">The encrypted id of the travel.</param>
/// <param name="ComposeStatus">The status of the three composed variants: ready when all of them
/// are ready, partial when only some are, processing when none is. The raw recording does not
/// count.</param>
/// <param name="Video">The four variants of the video.</param>
/// <param name="Resolution">The resolution of the video. Not documented.</param>
public record HappyOysterTravelArtifacts(
    string EncryptedTravelId,
    string ComposeStatus,
    HappyOysterArtifactVideos Video,
    string? Resolution = null);
