namespace Cnblogs.DashScope.Core;

/// <summary>
/// The complete definition of a HappyOyster world, returned by
/// <see cref="IDashScopeClient.HappyOysterGetWorldDetailAsync"/>. It echoes the parameters the
/// world was created with (except <see cref="HappyOysterCreateWorldInput.Async"/>); a member that
/// the mode of the world does not use is null.
/// </summary>
/// <param name="EncryptedWorldId">The encrypted id of the world.</param>
/// <param name="Status">The build status: generating, ready or failed.</param>
/// <param name="Mode">The experience mode of the world, the value of a <see cref="HappyOysterMode"/> member.</param>
/// <param name="Name">The name the service gave to the world.</param>
/// <param name="Prompt">The prompt the world was created with. Null for the script mode of Directing.</param>
/// <param name="CreationModel">The creation sub mode: simple, or scriptlist for a Directing world
/// created from a script.</param>
/// <param name="EventStyle">The script template of a Directing world in the simple mode: normal,
/// dramatic or regular. Acting echoes its upload mode (first_frame) in this compat field, Adventure
/// leaves it null.</param>
/// <param name="Perspective">first_person or third_person for an Adventure world, null for the
/// other modes.</param>
/// <param name="UploadMode">first_frame for Adventure and Acting, null for Directing.</param>
/// <param name="Resolution">The resolution of the video: 480p or 720p.</param>
/// <param name="AspectRatio">9:16 or 16:9 for an Acting world, null for the other modes.</param>
/// <param name="Layout">The camera movement style of a Directing world in the simple mode, null
/// otherwise.</param>
/// <param name="Narrative">The narrative style of a Directing world in the simple mode, null
/// otherwise.</param>
/// <param name="RefWorldId">The encrypted id of the world this world was derived from, null when
/// it was not derived from another world.</param>
/// <param name="FirstFrameImage">The first frame. Only the url is returned, never the base64 content.</param>
/// <param name="InputImages">The reference images of a Directing world in the simple mode.</param>
/// <param name="SceneImage">A reserved slot, null for every mode.</param>
/// <param name="RoleImage">A reserved slot, null for every mode.</param>
/// <param name="ScenePrompt">A reserved slot, null for every mode.</param>
/// <param name="RolePrompt">A reserved slot, null for every mode.</param>
/// <param name="ScriptList">The script of a Directing world in the script mode, null for the other
/// modes and when the stored script cannot be read.</param>
/// <param name="PreviewUrl">Currently always null.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The time of the last update.</param>
public record HappyOysterWorldDetail(
    string EncryptedWorldId,
    string Status,
    int? Mode = null,
    string? Name = null,
    string? Prompt = null,
    string? CreationModel = null,
    string? EventStyle = null,
    string? Perspective = null,
    string? UploadMode = null,
    string? Resolution = null,
    string? AspectRatio = null,
    string? Layout = null,
    string? Narrative = null,
    string? RefWorldId = null,
    HappyOysterImage? FirstFrameImage = null,
    List<HappyOysterImage>? InputImages = null,
    HappyOysterImage? SceneImage = null,
    HappyOysterImage? RoleImage = null,
    string? ScenePrompt = null,
    string? RolePrompt = null,
    HappyOysterScriptList? ScriptList = null,
    string? PreviewUrl = null,
    DateTimeOffset? CreatedAt = null,
    DateTimeOffset? UpdatedAt = null);
