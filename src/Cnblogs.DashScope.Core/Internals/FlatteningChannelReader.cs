using System.Threading.Channels;

namespace Cnblogs.DashScope.Core.Internals;

/// <summary>
/// A <see cref="ChannelReader{T}" /> of bytes over a reader of byte chunks: the chunks are read
/// one byte at a time. Like the channel it reads, the reader serves one reader at a time.
/// </summary>
internal sealed class FlatteningChannelReader : ChannelReader<byte>
{
    private readonly ChannelReader<ReadOnlyMemory<byte>> _chunks;
    private ReadOnlyMemory<byte> _current;
    private int _position;

    public FlatteningChannelReader(ChannelReader<ReadOnlyMemory<byte>> chunks)
    {
        _chunks = chunks;
    }

    /// <inheritdoc />
    public override bool TryRead(out byte item)
    {
        if (_position < _current.Length)
        {
            item = _current.Span[_position++];
            return true;
        }

        // the current chunk is read to the end, the bytes go on with the next one
        while (_chunks.TryRead(out _current))
        {
            _position = 0;
            if (_current.IsEmpty == false)
            {
                item = _current.Span[0];
                _position = 1;
                return true;
            }
        }

        item = 0;
        return false;
    }

    /// <inheritdoc />
    public override ValueTask<bool> WaitToReadAsync(CancellationToken cancellationToken = default)
    {
        // the bytes left in the current chunk are data waiting to be read
        return _position < _current.Length
            ? new ValueTask<bool>(true)
            : _chunks.WaitToReadAsync(cancellationToken);
    }

    /// <inheritdoc />
    public override Task Completion => _chunks.Completion;
}
