namespace Cnblogs.DashScope.Core;

/// <summary>
/// The content of a resource downloaded from DashScope by its url
/// (<see cref="IDashScopeClient.DownloadFromUrlAsync" />): the stream of the response, which also
/// tells the media type the response named. Dispose the stream when the content is not needed any
/// more, it releases the response.
/// </summary>
public sealed class DashScopeDownloadStream : Stream
{
    private readonly Stream _content;

    /// <summary>
    /// Initializes a new instance of the <see cref="DashScopeDownloadStream" />.
    /// </summary>
    /// <param name="content">The stream of the content, it is disposed together with this stream.</param>
    /// <param name="mediaType">The media type the response named, <see langword="null" /> when it
    /// named none.</param>
    /// <exception cref="ArgumentNullException"><paramref name="content" /> is <see langword="null" />.</exception>
    public DashScopeDownloadStream(Stream content, string? mediaType)
    {
        ArgumentNullException.ThrowIfNull(content);
        _content = content;
        MediaType = mediaType;
    }

    /// <summary>
    /// The media type of the content as the response named it (<c>image/png</c>,
    /// <c>application/json</c> ...), without its parameters (e.g. the charset). Null when the
    /// response named none: the url of the resource tells the type then, when its extension names one.
    /// </summary>
    public string? MediaType { get; }

    /// <inheritdoc />
    public override bool CanRead => _content.CanRead;

    /// <inheritdoc />
    public override bool CanSeek => _content.CanSeek;

    /// <inheritdoc />
    public override bool CanWrite => _content.CanWrite;

    /// <inheritdoc />
    public override long Length => _content.Length;

    /// <inheritdoc />
    public override long Position
    {
        get => _content.Position;
        set => _content.Position = value;
    }

    /// <inheritdoc />
    public override void Flush() => _content.Flush();

    /// <inheritdoc />
    public override Task FlushAsync(CancellationToken cancellationToken) => _content.FlushAsync(cancellationToken);

    /// <inheritdoc />
    public override int ReadByte() => _content.ReadByte();

    /// <inheritdoc />
    public override int Read(byte[] buffer, int offset, int count) => _content.Read(buffer, offset, count);

    /// <inheritdoc />
    public override int Read(Span<byte> buffer) => _content.Read(buffer);

    /// <inheritdoc />
    public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        => _content.ReadAsync(buffer, offset, count, cancellationToken);

    /// <inheritdoc />
    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        => _content.ReadAsync(buffer, cancellationToken);

    /// <inheritdoc />
    public override long Seek(long offset, SeekOrigin origin) => _content.Seek(offset, origin);

    /// <inheritdoc />
    public override void SetLength(long value) => _content.SetLength(value);

    /// <inheritdoc />
    public override void Write(byte[] buffer, int offset, int count) => _content.Write(buffer, offset, count);

    /// <inheritdoc />
    public override void Write(ReadOnlySpan<byte> buffer) => _content.Write(buffer);

    /// <inheritdoc />
    public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        => _content.WriteAsync(buffer, offset, count, cancellationToken);

    /// <inheritdoc />
    public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
        => _content.WriteAsync(buffer, cancellationToken);

    /// <inheritdoc />
    public override void CopyTo(Stream destination, int bufferSize) => _content.CopyTo(destination, bufferSize);

    /// <inheritdoc />
    public override Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken)
        => _content.CopyToAsync(destination, bufferSize, cancellationToken);

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _content.Dispose();
        }

        base.Dispose(disposing);
    }

    /// <inheritdoc />
    public override async ValueTask DisposeAsync()
    {
        await _content.DisposeAsync();
        await base.DisposeAsync();
    }
}
