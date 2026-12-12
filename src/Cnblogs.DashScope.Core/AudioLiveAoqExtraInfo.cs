using System.Text.Json.Serialization;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// Additional connection information of an AOQ transport, the
/// <see cref="AudioLiveTransportAoq.ExtraInfo"/> of the session.updated event.
/// </summary>
public class AudioLiveAoqExtraInfo
{
    /// <summary>
    /// The hash of the workspace id.
    /// </summary>
    [JsonPropertyName("workspaceIdHash")]
    public string? WorkspaceIdHash { get; set; }
}
