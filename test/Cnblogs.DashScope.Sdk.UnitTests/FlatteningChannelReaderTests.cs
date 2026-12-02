using System.Threading.Channels;
using Cnblogs.DashScope.Core.Internals;

namespace Cnblogs.DashScope.Sdk.UnitTests;

public class FlatteningChannelReaderTests
{
    [Fact]
    public async Task ReadAllAsync_ChunksWithAnEmptyOne_YieldsTheBytesInOrderAsync()
    {
        // Arrange
        var chunks = Channel.CreateUnbounded<ReadOnlyMemory<byte>>(
            new UnboundedChannelOptions { SingleWriter = true, SingleReader = true, AllowSynchronousContinuations = true });
        var reader = new FlatteningChannelReader(chunks.Reader);
        chunks.Writer.TryWrite(new byte[] { 1, 2 });
        chunks.Writer.TryWrite(ReadOnlyMemory<byte>.Empty);
        chunks.Writer.TryWrite(new byte[] { 3 });
        chunks.Writer.TryWrite(new byte[] { 4, 5, 6 });
        chunks.Writer.Complete();

        // Act
        var bytes = await reader.ReadAllAsync().ToListAsync();

        // Assert
        Assert.Equal(new byte[] { 1, 2, 3, 4, 5, 6 }, bytes);
        Assert.True(reader.Completion.IsCompletedSuccessfully);
    }

    [Fact]
    public async Task TryRead_ChunkPartlyRead_ContinuesWithTheRestOfItAsync()
    {
        // Arrange
        var chunks = Channel.CreateUnbounded<ReadOnlyMemory<byte>>(
            new UnboundedChannelOptions { SingleWriter = true, SingleReader = true, AllowSynchronousContinuations = true });
        var reader = new FlatteningChannelReader(chunks.Reader);
        chunks.Writer.TryWrite(new byte[] { 1, 2, 3 });
        chunks.Writer.TryWrite(new byte[] { 4 });

        // Act
        var read = new List<byte>();
        for (var i = 0; i < 4; i++)
        {
            Assert.True(reader.TryRead(out var b));
            read.Add(b);
        }

        // Assert
        // the chunks are all read, but more may come: the reader is not through yet
        Assert.Equal(new byte[] { 1, 2, 3, 4 }, read);
        Assert.False(reader.TryRead(out _));
        Assert.False(reader.Completion.IsCompleted);

        // the bytes left in a chunk count as data waiting, without a round trip to the channel
        chunks.Writer.TryWrite(new byte[] { 5, 6 });
        Assert.True(await reader.WaitToReadAsync());
        Assert.True(reader.TryRead(out var first));
        Assert.True(await reader.WaitToReadAsync());
        Assert.True(reader.TryRead(out var second));
        Assert.Equal(new byte[] { 5, 6 }, new[] { first, second });

        // once the channel is complete and read empty, nothing waits anymore
        chunks.Writer.Complete();
        Assert.False(await reader.WaitToReadAsync());
        Assert.False(reader.TryRead(out _));
    }

    [Fact]
    public async Task ReadAllAsync_ReaderWaitingForAChunk_ContinuesWhenOneArrivesAsync()
    {
        // Arrange
        var chunks = Channel.CreateUnbounded<ReadOnlyMemory<byte>>(
            new UnboundedChannelOptions { SingleWriter = true, SingleReader = true, AllowSynchronousContinuations = true });
        var reader = new FlatteningChannelReader(chunks.Reader);

        // Act
        var bytesTask = reader.ReadAllAsync().ToListAsync();
        Assert.False(bytesTask.IsCompleted);
        chunks.Writer.TryWrite(new byte[] { 7, 8 });
        chunks.Writer.Complete();
        var bytes = await bytesTask;

        // Assert
        Assert.Equal(new byte[] { 7, 8 }, bytes);
    }

    [Fact]
    public void Completion_ChannelCompletedWithError_IsTheSameFaultedTask()
    {
        // Arrange
        var chunks = Channel.CreateUnbounded<ReadOnlyMemory<byte>>(
            new UnboundedChannelOptions { SingleWriter = true, SingleReader = true, AllowSynchronousContinuations = true });
        var reader = new FlatteningChannelReader(chunks.Reader);

        // Act
        chunks.Writer.Complete(new InvalidOperationException("closed"));

        // Assert
        Assert.Same(chunks.Reader.Completion, reader.Completion);
        Assert.True(reader.Completion.IsFaulted);
    }
}
