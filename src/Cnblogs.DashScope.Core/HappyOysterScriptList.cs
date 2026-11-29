namespace Cnblogs.DashScope.Core;

/// <summary>
/// The structured script of a Directing world in the script mode, see
/// <see cref="HappyOysterCreateWorldInput.ScriptList"/>. The world detail returns it as stored.
/// </summary>
public class HappyOysterScriptList
{
    /// <summary>
    /// The synopsis of the story, 1 to 2000 characters. Required when the world is created.
    /// </summary>
    public string Synopsis { get; set; } = string.Empty;

    /// <summary>
    /// The name of the world, "New World" when it is not set. At most 128 characters.
    /// </summary>
    public string? VideoTitle { get; set; }

    /// <summary>
    /// The scene setting, "Static Shot" when it is not set. At most 64 characters.
    /// </summary>
    public string? Scene { get; set; }

    /// <summary>
    /// The visual style, "Stable" when it is not set. At most 64 characters.
    /// </summary>
    public string? Style { get; set; }

    /// <summary>
    /// The narrative pace, "Steady" when it is not set. At most 64 characters.
    /// </summary>
    public string? Speed { get; set; }

    /// <summary>
    /// The language of the script, "en" when it is not set, "zh" for Chinese. At most 64 characters.
    /// </summary>
    public string? Language { get; set; }

    /// <summary>
    /// The world view or the background setting. At most 2000 characters.
    /// </summary>
    public string? Setting { get; set; }

    /// <summary>
    /// The description of the soundtrack. At most 500 characters.
    /// </summary>
    public string? Soundtrack { get; set; }

    /// <summary>
    /// The prologue. At most 1000 characters.
    /// </summary>
    public string? Prologue { get; set; }

    /// <summary>
    /// The tags of the video, at most 20 of at most 32 characters each.
    /// </summary>
    public List<string>? VideoTags { get; set; }

    /// <summary>
    /// The predefined subjects, at most 6. The acts reference them by their label.
    /// </summary>
    public List<HappyOysterScriptSubject>? Subjects { get; set; }

    /// <summary>
    /// The acts of the script, 1 to 45 when the world is created. Required.
    /// </summary>
    public List<HappyOysterScriptAct> Acts { get; set; } = new();
}
