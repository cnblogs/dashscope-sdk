namespace Cnblogs.DashScope.Core;

/// <summary>
/// The request of <see cref="IDashScopeClient.HappyOysterCreateWorldAsync"/>, shared by the three
/// experience modes. <see cref="Prompt"/> is required except for the script mode of Directing:
/// Adventure requires <see cref="Perspective"/> and <see cref="FirstFrameImage"/>, Acting requires
/// <see cref="FirstFrameImage"/>, Directing requires <see cref="Resolution"/> and either a prompt
/// (the simple mode) or <see cref="FirstFrameImage"/> and <see cref="ScriptList"/> (the script mode).
/// </summary>
/// <example>
/// <code>
/// var world = await client.HappyOysterCreateWorldAsync(HappyOysterMode.Adventure, new HappyOysterCreateWorldInput
/// {
///     Perspective = "third_person",
///     Prompt = "A rider on a black snowmobile heading for snowy mountains",
///     FirstFrameImage = new HappyOysterImage { Url = "https://example.com/first-frame.png" }
/// });
/// </code>
/// </example>
public class HappyOysterCreateWorldInput
{
    /// <summary>
    /// Whether to build the world in the background. When it is null or true the call returns at
    /// once with a world in the generating status, poll it with
    /// <see cref="IDashScopeClient.HappyOysterGetWorldBuildStatusAsync"/>. When it is false the
    /// call waits for the build for up to 120 seconds and returns the ready world, or the
    /// generating status when the build takes longer.
    /// </summary>
    public bool? Async { get; set; }

    /// <summary>
    /// The theme of the world in natural language, Chinese or English, 1 to 2000 characters.
    /// Required by Adventure, Acting and the simple mode of Directing; the script mode of
    /// Directing takes <see cref="ScriptList"/> instead and leaves it null.
    /// </summary>
    public string? Prompt { get; set; }

    /// <summary>
    /// The creation sub mode of Directing: <c>simple</c> (the default, the service writes the
    /// script, the first frame and the character reference images from the prompt) or
    /// <c>scriptlist</c> (the structured <see cref="ScriptList"/> is stored as is). Adventure and
    /// Acting support the simple mode only.
    /// </summary>
    public string? CreationModel { get; set; }

    /// <summary>
    /// The camera perspective of an Adventure world: <c>first_person</c> or <c>third_person</c>.
    /// Required by Adventure, not used by the other modes.
    /// </summary>
    public string? Perspective { get; set; }

    /// <summary>
    /// The script template of a Directing world in the simple mode: <c>normal</c> (the default)
    /// or <c>dramatic</c>. The legacy value <c>regular</c> is handled as <c>normal</c>. Not used
    /// by the script mode and the other modes.
    /// </summary>
    public string? EventStyle { get; set; }

    /// <summary>
    /// The resolution of the video: <c>480p</c> or <c>720p</c>. Required by Directing, optional
    /// for Acting (<c>480p</c> by default), not used by Adventure.
    /// </summary>
    public string? Resolution { get; set; }

    /// <summary>
    /// The aspect ratio of the stream of an Acting world: <c>9:16</c> (portrait, the default) or
    /// <c>16:9</c> (landscape), the first frame has to match it. Not used by the other modes,
    /// the aspect ratio follows the first frame there.
    /// </summary>
    public string? AspectRatio { get; set; }

    /// <summary>
    /// The camera movement style of a Directing world in the simple mode: <c>Stable</c>,
    /// <c>Fast</c> or <c>Calm</c>.
    /// </summary>
    public string? Layout { get; set; }

    /// <summary>
    /// The narrative style of a Directing world in the simple mode: <c>Calm</c>, <c>Dramatic</c>,
    /// <c>Normal</c> or <c>Steady</c>.
    /// </summary>
    public string? Narrative { get; set; }

    /// <summary>
    /// The image upload mode: <c>first_frame</c> only, which is the default of Adventure and
    /// Acting. Directing leaves it unset.
    /// </summary>
    public string? UploadMode { get; set; }

    /// <summary>
    /// The encrypted id of an existing world to derive the new world from. It has to belong to
    /// the same account and mode, otherwise the service answers 403001.
    /// </summary>
    public string? RefWorldId { get; set; }

    /// <summary>
    /// The image that is used as the first frame of the world as is, skipping the generated first
    /// frame. Required by Adventure, Acting and the script mode of Directing, optional in the
    /// simple mode of Directing. JPG / JPEG / PNG / WebP below 6 MB, landscape (width / height
    /// between 1.5 and 2.0) except for a portrait Acting world; the content has to pass the
    /// content safety and the copyright checks (403004 / 403005).
    /// </summary>
    public HappyOysterImage? FirstFrameImage { get; set; }

    /// <summary>
    /// Up to 6 reference images for the script generation and the character reference images of
    /// a Directing world in the simple mode, with the constraints of <see cref="FirstFrameImage"/>
    /// and independent of it.
    /// </summary>
    public List<HappyOysterImage>? InputImages { get; set; }

    /// <summary>
    /// The structured script of a Directing world in the script mode, required there together
    /// with a synopsis and 1 to 45 acts. Not used by the other modes.
    /// </summary>
    public HappyOysterScriptList? ScriptList { get; set; }
}
