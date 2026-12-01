using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Cnblogs.DashScope.AI.Internals;
using Cnblogs.DashScope.Core;
using Microsoft.Extensions.AI;

namespace Cnblogs.DashScope.AI;

/// <summary>
/// <see cref="IHostedFileClient" /> implemented with the OpenAI compatible file API of DashScope
/// (<c>/compatible-mode/v1/files</c>).
/// </summary>
/// <remarks>
/// <para>
/// The service requires a purpose for an upload, and the models read a file uploaded as
/// <c>file-extract</c> only: that is the purpose used when
/// <see cref="HostedFileClientOptions.Purpose" /> is left out. The other purposes are <c>batch</c>
/// (the input file of a batch job) and <c>fine-tune</c> (the dataset of a fine-tune job). Reference
/// an uploaded file in a chat request with a <see cref="HostedFileContent" />.
/// </para>
/// <para>
/// The storage of an account holds at most 10000 files and 100 GB, the files that are not deleted
/// count against both. DashScope keeps the files of an account in one storage, so
/// <see cref="HostedFileClientOptions.Scope" /> has no effect. The service reports no media type,
/// <see cref="HostedFileContent.MediaType" /> is guessed from the name of the file.
/// </para>
/// </remarks>
[Experimental("MEAI001")]
public sealed class DashScopeHostedFileClient : IHostedFileClient
{
    /// <summary>
    /// The most files the list API answers per page.
    /// </summary>
    private const int MaximumPageSize = 2000;

    private readonly IDashScopeClient _dashScopeClient;
    private readonly HostedFileClientMetadata _metadata;

    /// <summary>
    /// Initializes a new instance of the <see cref="DashScopeHostedFileClient" />.
    /// </summary>
    /// <param name="dashScopeClient">The DashScope client that sends the requests.</param>
    public DashScopeHostedFileClient(IDashScopeClient dashScopeClient)
    {
        ArgumentNullException.ThrowIfNull(dashScopeClient);
        _dashScopeClient = dashScopeClient;
        _metadata = new HostedFileClientMetadata("dashscope", dashScopeClient.BaseAddress);
    }

    /// <summary>
    /// Uploads a file to DashScope. The stream is left open.
    /// </summary>
    /// <param name="content">The stream containing the file content to upload.</param>
    /// <param name="mediaType">The media type of the content. The service detects the type of an
    /// upload itself, it only names the result and the extension of a generated file name.</param>
    /// <param name="fileName">The name of the file: the name of a <see cref="FileStream" /> when
    /// left out, or a generated one when there is none.</param>
    /// <param name="options">Options to configure the upload, <see cref="HostedFileClientOptions.Purpose" />
    /// is the purpose of the file (<c>file-extract</c> when left out).</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken" /> to monitor for cancellation requests.</param>
    /// <returns>Information about the uploaded file, its <see cref="AIContent.RawRepresentation" />
    /// is the <see cref="DashScopeFile" /> the service answered.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="content" /> is <see langword="null" />.</exception>
    /// <exception cref="DashScopeException">Throws when the request fails, e.g. the purpose is
    /// unknown to the service.</exception>
    public async Task<HostedFileContent> UploadAsync(
        Stream content,
        string? mediaType = null,
        string? fileName = null,
        HostedFileClientOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);

        fileName ??= content is FileStream fileStream ? Path.GetFileName(fileStream.Name) : null;
        mediaType ??= DashScopeMediaTypeMap.GetMediaType(fileName);
        fileName ??= Guid.NewGuid().ToString("N") + DashScopeMediaTypeMap.GetExtension(mediaType);

        var file = await _dashScopeClient.OpenAiCompatibleUploadFileAsync(
            content,
            fileName,
            options?.Purpose ?? "file-extract",
            cancellationToken);
        return ToHostedFileContent(file, mediaType);
    }

    /// <summary>
    /// Downloads a file from DashScope.
    /// </summary>
    /// <param name="fileId">The ID of the file to download.</param>
    /// <param name="options">Options to configure the download, it has no effect here.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken" /> to monitor for cancellation requests.</param>
    /// <returns>A <see cref="HostedFileDownloadStream" /> containing the file content, dispose it when
    /// it is not needed any more.</returns>
    /// <exception cref="ArgumentException"><paramref name="fileId" /> is empty or whitespace.</exception>
    /// <exception cref="DashScopeException">Throws when the file does not exist (Status is 404), or
    /// when its content cannot be read, see <see cref="IDashScopeClient.DownloadFileAsync" />.</exception>
    public async Task<HostedFileDownloadStream> DownloadAsync(
        string fileId,
        HostedFileClientOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileId);

        // the file is looked up for its name, its content is read by the DashScope client
        var file = await _dashScopeClient.OpenAiCompatibleGetFileAsync(fileId, cancellationToken);
        var content = await _dashScopeClient.DownloadFileAsync(file.Id, cancellationToken);
        return new DashScopeFileDownloadStream(content, file.Filename);
    }

    /// <summary>
    /// Gets metadata about a file.
    /// </summary>
    /// <param name="fileId">The ID of the file.</param>
    /// <param name="options">Options to configure the request, it has no effect here.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken" /> to monitor for cancellation requests.</param>
    /// <returns>Information about the file, or <see langword="null" /> if not found.</returns>
    /// <exception cref="ArgumentException"><paramref name="fileId" /> is empty or whitespace.</exception>
    public async Task<HostedFileContent?> GetFileInfoAsync(
        string fileId,
        HostedFileClientOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileId);

        try
        {
            return ToHostedFileContent(await _dashScopeClient.OpenAiCompatibleGetFileAsync(fileId, cancellationToken));
        }
        catch (DashScopeException e) when (e.Status == 404)
        {
            return null;
        }
    }

    /// <summary>
    /// Lists the files of the account, the newest first.
    /// </summary>
    /// <param name="options">Options to configure the listing: <see cref="HostedFileClientOptions.Purpose" />
    /// leaves the files of other purposes out, <see cref="HostedFileClientOptions.Limit" /> is the
    /// most files to return.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken" /> to monitor for cancellation requests.</param>
    /// <returns>An async enumerable of file information.</returns>
    public async IAsyncEnumerable<HostedFileContent> ListFilesAsync(
        HostedFileClientOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var limit = options?.Limit ?? int.MaxValue;
        if (limit <= 0)
        {
            yield break;
        }

        // the list API answers one page per call, `after` is the id of the last file of a page
        var pageSize = limit < MaximumPageSize ? limit : (int?)null;
        var count = 0;
        string? after = null;
        while (true)
        {
            var page = await _dashScopeClient.OpenAiCompatibleListFilesAsync(
                after,
                pageSize,
                purpose: options?.Purpose,
                cancellationToken: cancellationToken);
            foreach (var file in page.Data)
            {
                if (count >= limit)
                {
                    yield break;
                }

                yield return ToHostedFileContent(file);
                count++;
            }

            if (page.HasMore == false || page.Data.Count == 0)
            {
                yield break;
            }

            after = page.Data[^1].Id.Value;
        }
    }

    /// <summary>
    /// Deletes a file from DashScope.
    /// </summary>
    /// <param name="fileId">The ID of the file to delete.</param>
    /// <param name="options">Options to configure the request, it has no effect here.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken" /> to monitor for cancellation requests.</param>
    /// <returns><see langword="true" /> if the file was deleted; <see langword="false" /> if the file was not found.</returns>
    /// <exception cref="ArgumentException"><paramref name="fileId" /> is empty or whitespace.</exception>
    public async Task<bool> DeleteAsync(
        string fileId,
        HostedFileClientOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileId);

        try
        {
            var result = await _dashScopeClient.OpenAiCompatibleDeleteFileAsync(fileId, cancellationToken);
            return result.Deleted;
        }
        catch (DashScopeException e) when (e.Status == 404)
        {
            return false;
        }
    }

    /// <inheritdoc />
    public object? GetService(Type serviceType, object? serviceKey = null)
    {
        ArgumentNullException.ThrowIfNull(serviceType);
        return
            serviceKey is not null ? null :
            serviceType == typeof(HostedFileClientMetadata) ? _metadata :
            serviceType == typeof(IDashScopeClient) ? _dashScopeClient :
            serviceType.IsInstanceOfType(this) ? this :
            null;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        // nothing to dispose, the client is not owned by this instance.
    }

    private static HostedFileContent ToHostedFileContent(DashScopeFile file, string? mediaType = null)
        => new(file.Id.Value)
        {
            Name = file.Filename,
            MediaType = mediaType ?? DashScopeMediaTypeMap.GetMediaType(file.Filename),
            SizeInBytes = file.Bytes,
            CreatedAt = DateTimeOffset.FromUnixTimeSeconds(file.CreatedAt),
            Purpose = file.Purpose,
            RawRepresentation = file
        };
}
