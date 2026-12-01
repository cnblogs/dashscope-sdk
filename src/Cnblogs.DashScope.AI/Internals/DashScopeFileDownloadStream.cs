using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.AI;

namespace Cnblogs.DashScope.AI.Internals;

/// <summary>
/// A <see cref="HostedFileDownloadStream" /> over the content of a DashScope file.
/// </summary>
[Experimental("MEAI001")]
internal sealed class DashScopeFileDownloadStream : HostedFileDownloadStream
{
    private readonly Stream _innerStream;

    /// <summary>
    /// Initializes a new instance of the <see cref="DashScopeFileDownloadStream" />.
    /// </summary>
    /// <param name="innerStream">The stream that holds the content of the file.</param>
    /// <param name="fileName">The name of the file.</param>
    public DashScopeFileDownloadStream(Stream innerStream, string? fileName)
    {
        _innerStream = innerStream;
        FileName = fileName;
        MediaType = DashScopeMediaTypeMap.GetMediaType(fileName);
    }

    /// <inheritdoc />
    public override string? MediaType { get; }

    /// <inheritdoc />
    public override string? FileName { get; }

    /// <inheritdoc />
    public override bool CanRead => _innerStream.CanRead;

    /// <inheritdoc />
    public override bool CanSeek => _innerStream.CanSeek;

    /// <inheritdoc />
    public override long Length => _innerStream.Length;

    /// <inheritdoc />
    public override long Position
    {
        get => _innerStream.Position;
        set => _innerStream.Position = value;
    }

    /// <inheritdoc />
    public override void Flush() => _innerStream.Flush();

    /// <inheritdoc />
    public override Task FlushAsync(CancellationToken cancellationToken) => _innerStream.FlushAsync(cancellationToken);

    /// <inheritdoc />
    public override int ReadByte() => _innerStream.ReadByte();

    /// <inheritdoc />
    public override int Read(byte[] buffer, int offset, int count) => _innerStream.Read(buffer, offset, count);

    /// <inheritdoc />
    public override int Read(Span<byte> buffer) => _innerStream.Read(buffer);

    /// <inheritdoc />
    public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        => _innerStream.ReadAsync(buffer, offset, count, cancellationToken);

    /// <inheritdoc />
    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        => _innerStream.ReadAsync(buffer, cancellationToken);

    /// <inheritdoc />
    public override long Seek(long offset, SeekOrigin origin) => _innerStream.Seek(offset, origin);

    /// <inheritdoc />
    public override void CopyTo(Stream destination, int bufferSize) => _innerStream.CopyTo(destination, bufferSize);

    /// <inheritdoc />
    public override Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken)
        => _innerStream.CopyToAsync(destination, bufferSize, cancellationToken);

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _innerStream.Dispose();
        }

        base.Dispose(disposing);
    }

    /// <inheritdoc />
    public override async ValueTask DisposeAsync()
    {
        await _innerStream.DisposeAsync();
        await base.DisposeAsync();
    }
}
