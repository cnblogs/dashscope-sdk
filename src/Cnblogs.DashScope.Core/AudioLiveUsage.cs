namespace Cnblogs.DashScope.Core;

/// <summary>
/// The usage of a Qwen-Audio-Live session: the accumulated billed seconds, reported every five
/// seconds in a session.usage.updated event and finally in the session.closed event. The token
/// usage of the backend Responses model travels in the response of a response.completed inner
/// event instead.
/// </summary>
public class AudioLiveUsage
{
    /// <summary>
    /// The accumulated billed seconds of the session. Once connected it is the larger of three
    /// seconds and the actual session duration.
    /// </summary>
    public double? Seconds { get; set; }
}
