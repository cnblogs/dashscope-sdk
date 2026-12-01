namespace Cnblogs.DashScope.AspNetCore;

internal static class DashScopeAspNetCoreDefaults
{
    public const string DefaultHttpClientName = "Cnblogs.DashScope.Http";

    /// <summary>
    /// The named client that talks to the file storage of DashScope: it reads the download links
    /// of the file details and posts the temporary uploads. Unlike the default client it carries
    /// neither the api key nor the workspace header: the storage answers a signed link or a form
    /// with its policy fields.
    /// </summary>
    public const string FileStorageHttpClientName = "Cnblogs.DashScope.FileStorage";
}
