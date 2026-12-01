namespace Cnblogs.DashScope.Core;

/// <summary>
/// Usage of the pdf page parser, the plugin that reads a pdf passed to the multimodal generation
/// endpoint (<see cref="MultimodalMessageContent.FileUrl"/> / <see cref="MultimodalMessageContent.FileData"/>).
/// The parsing is billed per page.
/// </summary>
/// <param name="Count">The number of pages parsed.</param>
/// <param name="Strategy">The parsing strategy, e.g. <c>normal</c>.</param>
public record DashScopePdfPageParserPluginUsage(int Count, string? Strategy);
