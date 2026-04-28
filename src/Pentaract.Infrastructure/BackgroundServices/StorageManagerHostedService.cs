using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Pentaract.Domain;
using Pentaract.Domain.Entities;
using Pentaract.Domain.Interfaces;
using Pentaract.Infrastructure.Persistence;
using Pentaract.Infrastructure.Telegram;

namespace Pentaract.Infrastructure.BackgroundServices;

public class StorageManagerHostedService(
    IStorageManagerChannel channel,
    IServiceScopeFactory scopeFactory,
    StorageWorkerScheduler scheduler,
    ILogger<StorageManagerHostedService> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("StorageManager started.");

        var uploadTask = ProcessUploadsAsync(stoppingToken);
        var downloadTask = ProcessDownloadsAsync(stoppingToken);

        await Task.WhenAll(uploadTask, downloadTask);
    }

    private async Task ProcessUploadsAsync(CancellationToken ct)
    {
        await foreach (var task in channel.ReadAllUploadAsync(ct))
        {
            try
            {
                await ProcessUploadAsync(task, ct);
                task.Completion.SetResult(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Upload failed for file {FileId}", task.FileId);
                task.Completion.SetException(ex);
            }
        }
    }

    private async Task ProcessUploadAsync(UploadTask uploadTask, CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var fileRepo = scope.ServiceProvider.GetRequiredService<IStorageFileRepository>();
        var workerRepo = scope.ServiceProvider.GetRequiredService<IStorageWorkerRepository>();
        var telegramClient = scope.ServiceProvider.GetRequiredService<ITelegramBotApiClient>();
        var dbContext = scope.ServiceProvider.GetRequiredService<PentaractDbContext>();

        var file = await fileRepo.GetByIdWithChunksAsync(uploadTask.FileId, ct)
            ?? throw new InvalidOperationException($"File {uploadTask.FileId} not found");

        var workers = await workerRepo.GetByStorageIdAsync(uploadTask.StorageId, ct);
        if (workers.Count == 0)
            throw new InvalidOperationException("No workers available for this storage");

        // Get storage to find chat_id
        var storageRepo = scope.ServiceProvider.GetRequiredService<IStorageRepository>();
        var storage = await storageRepo.GetByIdAsync(uploadTask.StorageId, ct)
            ?? throw new InvalidOperationException($"Storage {uploadTask.StorageId} not found");

        var chatId = long.Parse($"{storage.ChatId}");

        // Split into chunks and upload
        var totalChunks = (int)Math.Ceiling((double)uploadTask.FileSize / Constants.ChunkSize);

        for (short i = 0; i < totalChunks; i++)
        {
            var chunkSize = (int)Math.Min(Constants.ChunkSize, uploadTask.FileSize - (long)i * Constants.ChunkSize);
            var buffer = new byte[chunkSize];
            var bytesRead = await ReadExactAsync(uploadTask.FileStream, buffer, ct);

            using var chunkStream = new MemoryStream(buffer, 0, bytesRead);
            var chunkName = totalChunks > 1
                ? $"{uploadTask.FileName}.part{i:D3}"
                : uploadTask.FileName;

            var worker = await scheduler.GetAvailableWorkerAsync(workers, ct);
            var telegramFileId = await telegramClient.SendDocumentAsync(
                worker.Token, chatId, chunkStream, chunkName, ct);

            dbContext.FileChunks.Add(FileChunk.Create(file.Id, telegramFileId, i));
        }

        file.MarkUploaded();
        await dbContext.SaveChangesAsync(ct);

        logger.LogInformation("File {FileId} uploaded successfully ({Chunks} chunks)", file.Id, totalChunks);
    }

    private static async Task<int> ReadExactAsync(Stream stream, byte[] buffer, CancellationToken ct)
    {
        var totalRead = 0;
        while (totalRead < buffer.Length)
        {
            var read = await stream.ReadAsync(buffer.AsMemory(totalRead), ct);
            if (read == 0) break;
            totalRead += read;
        }
        return totalRead;
    }

    private async Task ProcessDownloadsAsync(CancellationToken ct)
    {
        await foreach (var task in channel.ReadAllDownloadAsync(ct))
        {
            try
            {
                var stream = await ProcessDownloadAsync(task, ct);
                task.Completion.SetResult(stream);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Download failed for file {FileId}", task.FileId);
                task.Completion.SetException(ex);
            }
        }
    }

    private async Task<Stream> ProcessDownloadAsync(DownloadTask downloadTask, CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var fileRepo = scope.ServiceProvider.GetRequiredService<IStorageFileRepository>();
        var workerRepo = scope.ServiceProvider.GetRequiredService<IStorageWorkerRepository>();
        var telegramClient = scope.ServiceProvider.GetRequiredService<ITelegramBotApiClient>();

        var file = await fileRepo.GetByIdWithChunksAsync(downloadTask.FileId, ct)
            ?? throw new InvalidOperationException($"File {downloadTask.FileId} not found");

        var workers = await workerRepo.GetByStorageIdAsync(file.StorageId, ct);
        if (workers.Count == 0)
            throw new InvalidOperationException("No workers available");

        var resultStream = new MemoryStream();

        foreach (var chunk in file.Chunks.OrderBy(c => c.Position))
        {
            var worker = await scheduler.GetAvailableWorkerAsync(workers, ct);
            using var chunkStream = await telegramClient.DownloadFileAsync(worker.Token, chunk.TelegramFileId, ct);
            await chunkStream.CopyToAsync(resultStream, ct);
        }

        resultStream.Position = 0;
        return resultStream;
    }
}
