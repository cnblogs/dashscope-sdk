namespace Cnblogs.DashScope.Core;

/// <summary>
/// One voice for the speaking characters of a Kling video synthesis task.
/// </summary>
/// <param name="VoiceId">The id of the voice, must come from the official voice library of Kling, voice customization is not supported. Kling 4.0 models only.</param>
public record VideoSynthesisVoice(string VoiceId);
