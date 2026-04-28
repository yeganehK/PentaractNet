using System.Threading.Channels;
using Pentaract.Domain.Interfaces;

namespace Pentaract.Infrastructure.BackgroundServices;

public class StorageManagerChannel : IStorageManagerChannel
{
    private readonly Channel<UploadTask> _uploadChannel = Channel.CreateUnbounded<UploadTask>();
    private readonly Channel<DownloadTask> _downloadChannel = Channel.CreateUnbounded<DownloadTask>();

    public ValueTask EnqueueUploadAsync(UploadTask task, CancellationToken ct = default)
        => _uploadChannel.Writer.WriteAsync(task, ct);

    public ValueTask EnqueueDownloadAsync(DownloadTask task, CancellationToken ct = default)
        => _downloadChannel.Writer.WriteAsync(task, ct);

    public IAsyncEnumerable<UploadTask> ReadAllUploadAsync(CancellationToken ct = default)
        => _uploadChannel.Reader.ReadAllAsync(ct);

    public IAsyncEnumerable<DownloadTask> ReadAllDownloadAsync(CancellationToken ct = default)
        => _downloadChannel.Reader.ReadAllAsync(ct);
}
