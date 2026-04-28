namespace Pentaract.Domain.Interfaces;

public interface ITelegramBotApiClient
{
    Task<string> SendDocumentAsync(string botToken, long chatId, Stream fileStream, string fileName, CancellationToken ct = default);
    Task<Stream> DownloadFileAsync(string botToken, string telegramFileId, CancellationToken ct = default);
}
