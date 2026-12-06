namespace Cnblogs.DashScope.WebSample.Backend.Models;

// { "fileBase64": "...", "filename": "report.pdf" }
internal sealed record HostedFileUploadRequestDto(string FileBase64, string Filename);
