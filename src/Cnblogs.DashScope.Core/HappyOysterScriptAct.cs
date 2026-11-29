namespace Cnblogs.DashScope.Core;

/// <summary>
/// One act of a HappyOyster script.
/// </summary>
public class HappyOysterScriptAct
{
    /// <summary>
    /// The number of the turn, 1 to 45, unique. It is assigned by the array order from 1 when it
    /// is not set.
    /// </summary>
    public int? Turn { get; set; }

    /// <summary>
    /// The content of the act, 1 to 2000 characters. A subject is referenced by its label.
    /// Required.
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// The camera type: <c>Static</c> (the default), <c>Tracking</c>, <c>Pan Left</c>,
    /// <c>Pan Right</c>, <c>Tilt Up</c>, <c>Tilt Down</c>, <c>Push-in</c>, <c>Pull-out</c>,
    /// <c>POV Forward</c>, <c>POV Look Down</c>, <c>POV Look Up</c>, <c>POV Turn Left</c> or
    /// <c>POV Turn Right</c>.
    /// </summary>
    public string? CameraType { get; set; }

    /// <summary>
    /// The shot size: <c>Wide</c>, <c>Medium</c> (the default) or <c>Close-up</c>.
    /// </summary>
    public string? ShotSize { get; set; }

    /// <summary>
    /// The cut into the act: <c>long-take</c> (the default), <c>hard-cut</c>, <c>cut-in</c>,
    /// <c>cut-out</c>, <c>cutaway</c>, <c>cutback</c> or <c>camera movement transition</c>.
    /// </summary>
    public string? Cut { get; set; }
}
