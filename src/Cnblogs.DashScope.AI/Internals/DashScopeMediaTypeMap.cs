namespace Cnblogs.DashScope.AI.Internals;

/// <summary>
/// Guesses the media type of a file from the extension of its name, and the extension of a media
/// type. The file API of DashScope reports no media type (the service detects the type of an
/// upload itself), so <c>HostedFileContent.MediaType</c> is guessed instead.
/// </summary>
internal static class DashScopeMediaTypeMap
{
    /// <summary>
    /// The formats the file API accepts for <c>file-extract</c> and the media the multimodal
    /// generation endpoint reads.
    /// </summary>
    private static readonly Dictionary<string, string> MediaTypesByExtension =
        new(StringComparer.OrdinalIgnoreCase)
        {
            [".txt"] = "text/plain",
            [".md"] = "text/markdown",
            [".csv"] = "text/csv",
            [".html"] = "text/html",
            [".htm"] = "text/html",
            [".xml"] = "application/xml",
            [".json"] = "application/json",
            [".pdf"] = "application/pdf",
            [".doc"] = "application/msword",
            [".docx"] = "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            [".xls"] = "application/vnd.ms-excel",
            [".xlsx"] = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            [".ppt"] = "application/vnd.ms-powerpoint",
            [".pptx"] = "application/vnd.openxmlformats-officedocument.presentationml.presentation",
            [".epub"] = "application/epub+zip",
            [".mobi"] = "application/x-mobipocket-ebook",
            [".zip"] = "application/zip",
            [".bmp"] = "image/bmp",
            [".png"] = "image/png",
            [".jpg"] = "image/jpeg",
            [".jpeg"] = "image/jpeg",
            [".gif"] = "image/gif",
            [".webp"] = "image/webp",
            [".tif"] = "image/tiff",
            [".tiff"] = "image/tiff",
            [".mp3"] = "audio/mpeg",
            [".wav"] = "audio/wav",
            [".aac"] = "audio/aac",
            [".mp4"] = "video/mp4",
            [".mov"] = "video/quicktime",
            [".avi"] = "video/x-msvideo",
            [".mkv"] = "video/x-matroska"
        };

    private static readonly Dictionary<string, string> ExtensionsByMediaType = MediaTypesByExtension
        .GroupBy(pair => pair.Value, StringComparer.OrdinalIgnoreCase)
        .ToDictionary(group => group.Key, group => group.First().Key, StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Gets the media type of a file name, <c>null</c> for an unknown or missing extension.
    /// </summary>
    /// <param name="fileName">The name of the file.</param>
    public static string? GetMediaType(string? fileName)
    {
        if (string.IsNullOrEmpty(fileName))
        {
            return null;
        }

        var extension = Path.GetExtension(fileName);
        return extension.Length == 0 ? null : MediaTypesByExtension.GetValueOrDefault(extension);
    }

    /// <summary>
    /// Gets the extension (with the leading dot) of a media type, <c>null</c> for an unknown one.
    /// </summary>
    /// <param name="mediaType">The media type, parameters (e.g. <c>; charset=utf-8</c>) are ignored.</param>
    public static string? GetExtension(string? mediaType)
    {
        if (string.IsNullOrWhiteSpace(mediaType))
        {
            return null;
        }

        var semicolon = mediaType.IndexOf(';');
        var type = (semicolon < 0 ? mediaType : mediaType[..semicolon]).Trim();
        return ExtensionsByMediaType.GetValueOrDefault(type);
    }
}
