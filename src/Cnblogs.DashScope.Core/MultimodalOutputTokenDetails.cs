namespace Cnblogs.DashScope.Core;

/// <summary>
/// Token details of multimodal outputs.
/// </summary>
/// <param name="ReasoningTokens">Token count of reasoning output.</param>
/// <param name="TextTokens">Token count of text output.</param>
/// <param name="ImageTokens">Token count of image output. Returned by vidu-i2.5 image models.</param>
public record MultimodalOutputTokenDetails(
    int? ReasoningTokens = null,
    int? TextTokens = null,
    int? ImageTokens = null);
