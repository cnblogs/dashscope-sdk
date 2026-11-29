namespace Cnblogs.DashScope.Core;

/// <summary>
/// A lightweight snapshot of a HappyOyster world in <see cref="HappyOysterWorldList"/>. It carries
/// neither the images, the prompt nor the script, call
/// <see cref="IDashScopeClient.HappyOysterGetWorldDetailAsync"/> for the complete definition.
/// </summary>
/// <param name="EncryptedWorldId">The encrypted id of the world.</param>
/// <param name="Status">The build status: generating, ready or failed.</param>
/// <param name="Name">The name the service gave to the world.</param>
/// <param name="Mode">The experience mode of the world, the value of a <see cref="HappyOysterMode"/> member.</param>
/// <param name="PreviewUrl">Currently always null.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="Perspective">first_person or third_person for an Adventure world, null for the other modes.</param>
/// <param name="CreationModel">The creation sub mode: simple, or scriptlist for a Directing world
/// created from a script.</param>
/// <param name="UploadMode">first_frame for Adventure and Acting, null for Directing.</param>
/// <param name="Resolution">The resolution of the video: 480p or 720p. Not documented.</param>
public record HappyOysterWorldListItem(
    string EncryptedWorldId,
    string Status,
    string? Name = null,
    int? Mode = null,
    string? PreviewUrl = null,
    DateTimeOffset? CreatedAt = null,
    string? Perspective = null,
    string? CreationModel = null,
    string? UploadMode = null,
    string? Resolution = null);
