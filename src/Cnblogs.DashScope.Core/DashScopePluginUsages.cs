namespace Cnblogs.DashScope.Core;

/// <summary>
/// Plugin usages.
/// </summary>
public class DashScopePluginUsages
{
    /// <summary>
    /// Plugin usages.
    /// </summary>
    /// <param name="search">Usage of search plugin.</param>
    /// <param name="imageSearch">Usage of image search plugin.</param>
    /// <param name="codeInterpreter">Usage of code interpreter plugin.</param>
    /// <param name="pdfPageParser">Usage of the pdf page parser plugin.</param>
    public DashScopePluginUsages(
        DashScopeSearchPluginUsage? search = null,
        DashScopeImageSearchPluginUsage? imageSearch = null,
        DashScopeCodeInterpreterPluginUsage? codeInterpreter = null,
        DashScopePdfPageParserPluginUsage? pdfPageParser = null)
    {
        Search = search;
        ImageSearch = imageSearch;
        CodeInterpreter = codeInterpreter;
        PdfPageParser = pdfPageParser;
    }

    /// <summary>Usage of search plugin.</summary>
    public DashScopeSearchPluginUsage? Search { get; set; }

    /// <summary>
    /// Image search plugin usage.
    /// </summary>
    public DashScopeImageSearchPluginUsage? ImageSearch { get; set; }

    /// <summary>
    /// Usage of code interpreter plugin.
    /// </summary>
    public DashScopeCodeInterpreterPluginUsage? CodeInterpreter { get; set; }

    /// <summary>
    /// Usage of the pdf page parser plugin, reported when a pdf was read (<see cref="MultimodalMessageContent.FileUrl"/>).
    /// </summary>
    public DashScopePdfPageParserPluginUsage? PdfPageParser { get; set; }
}
