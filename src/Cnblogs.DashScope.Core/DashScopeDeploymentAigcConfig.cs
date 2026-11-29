namespace Cnblogs.DashScope.Core;

/// <summary>
/// The generation configuration of a video generation deployment, see
/// <see cref="DashScopeCreateDeploymentRequest.AigcConfig"/>.
/// </summary>
public class DashScopeDeploymentAigcConfig
{
    /// <summary>
    /// Whether to use the prompt passed to the generation call. When it is false the
    /// <see cref="Prompt"/> of the deployment is used instead.
    /// </summary>
    public bool? UseInputPrompt { get; set; }

    /// <summary>
    /// The prompt that describes the effect to show. It overrides the prompt of every generation
    /// call.
    /// </summary>
    public string? Prompt { get; set; }

    /// <summary>
    /// The effect description that is appended to the prompt by default.
    /// </summary>
    public string? LoraPromptDefault { get; set; }
}
