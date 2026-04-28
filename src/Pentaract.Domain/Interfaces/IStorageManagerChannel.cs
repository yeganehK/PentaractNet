namespace Pentaract.Domain.Interfaces;

public record UploadTask(
    Guid FileId,
    Guid StorageId,
    Stream FileStream,
    string FileName,
    long FileSize,
    TaskCompletionSource<bool> Completion);

public record DownloadTask(
    Guid FileId,
    TaskCompletionSource<Stream> Completion);

public interface IStorageManagerChannel
{
    ValueTask EnqueueUploadAsync(UploadTask task, CancellationToken ct = default);
    ValueTask EnqueueDownloadAsync(DownloadTask task, CancellationToken ct = default);
    IAsyncEnumerable<UploadTask> ReadAllUploadAsync(CancellationToken ct = default);
    IAsyncEnumerable<DownloadTask> ReadAllDownloadAsync(CancellationToken ct = default);
}
