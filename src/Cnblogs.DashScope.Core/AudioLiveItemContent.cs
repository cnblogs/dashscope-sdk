namespace Cnblogs.DashScope.Core;

/// <summary>
/// A content part of a Qwen-Audio-Live conversation item: input_text (Text) for sending a user
/// message.
/// </summary>
/// <param name="Type">The content type, input_text for a text input.</param>
/// <param name="Text">The text of the content part.</param>
public record AudioLiveItemContent(string? Type = null, string? Text = null);
