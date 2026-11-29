namespace Cnblogs.DashScope.Core;

/// <summary>
/// A predefined subject of a HappyOyster script, the acts reference it by its label.
/// </summary>
public class HappyOysterScriptSubject
{
    /// <summary>
    /// The label that references the subject in the acts, in the form <c>[character_1]</c>. It is
    /// assigned by the array order when it is not set.
    /// </summary>
    public string? Label { get; set; }

    /// <summary>
    /// The human readable name, it is not rendered into the video. At most 64 characters.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The type of the subject: <c>character</c> (the default, a human being described by gender,
    /// position, ethnicity, age and appearance), <c>animal</c> (a real animal, the species
    /// replaces the gender and the breed the ethnicity), <c>creature</c> (a non-human fantasy
    /// being) or <c>narrator</c> (a voice over without a visual, only the voice applies and no
    /// reference image is produced).
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// The reference image of the subject, below 6 MB.
    /// </summary>
    public HappyOysterImage? RefImage { get; set; }

    /// <summary>
    /// The gender. At most 64 characters.
    /// </summary>
    public string? Gender { get; set; }

    /// <summary>
    /// The position in the frame. At most 64 characters.
    /// </summary>
    public string? Position { get; set; }

    /// <summary>
    /// The ethnicity. At most 64 characters.
    /// </summary>
    public string? Ethnicity { get; set; }

    /// <summary>
    /// The age. At most 64 characters.
    /// </summary>
    public string? Age { get; set; }

    /// <summary>
    /// The appearance. At most 500 characters.
    /// </summary>
    public string? Appearance { get; set; }

    /// <summary>
    /// The voice: the timbre, the pace and the volume. At most 200 characters.
    /// </summary>
    public string? Voice { get; set; }
}
