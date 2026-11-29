namespace Cnblogs.DashScope.Core;

/// <summary>
/// The build status of a HappyOyster world, returned when a world is created and by
/// <see cref="IDashScopeClient.HappyOysterGetWorldBuildStatusAsync"/>.
/// </summary>
/// <param name="EncryptedWorldId">The encrypted id of the world, the handle of every later call.</param>
/// <param name="Status">The build status: generating, ready or failed. Only a ready world can be experienced.</param>
/// <param name="FirstFrame">The url of the first frame, null until it is available.</param>
/// <param name="Name">The name the service gave to the world, returned when the status is ready.</param>
/// <param name="Mode">The experience mode of the world, the value of a <see cref="HappyOysterMode"/>
/// member. Returned when the status is ready.</param>
/// <param name="Resolution">The resolution of the video, returned when the status is ready. Not documented.</param>
/// <param name="PreviewUrl">Currently always null.</param>
public record HappyOysterWorldBuildStatus(
    string EncryptedWorldId,
    string Status,
    string? FirstFrame = null,
    string? Name = null,
    int? Mode = null,
    string? Resolution = null,
    string? PreviewUrl = null);
