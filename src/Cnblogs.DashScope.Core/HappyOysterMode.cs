namespace Cnblogs.DashScope.Core;

/// <summary>
/// The experience mode of HappyOyster, the interactive world model of Bailian. Every mode is an
/// independent deployment with its own Open API: a world and a travel belong to the mode they
/// were created with, accessing them through another mode is rejected. The value of a member is
/// the <c>mode</c> the service reports for its worlds and travels.
/// </summary>
public enum HappyOysterMode
{
    /// <summary>
    /// World exploration: a landscape first frame and a prompt make a world to explore with
    /// direction, view and action commands. Served in cn-beijing, ap-southeast-1 and us-east-1.
    /// </summary>
    Adventure = 1,

    /// <summary>
    /// Real-time directing: a prompt or a structured script and a landscape first frame make a
    /// drama that is driven by text instructions, it can be paused, rewound and resumed. Served
    /// in ap-southeast-1 and us-east-1, the gateway of cn-beijing answers 403 AccessDenied.
    /// </summary>
    Directing = 2,

    /// <summary>
    /// Role acting: a portrait first frame and a prompt make a character to talk to, driven by
    /// text instructions, it can be paused and resumed but not rewound. Served in ap-southeast-1
    /// and us-east-1, the gateway of cn-beijing answers 403 AccessDenied.
    /// </summary>
    Acting = 3
}
