using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Pentaract.Domain.Interfaces;

namespace Pentaract.Infrastructure.Telegram;

public class TelegramBotApiClient(HttpClient httpClient, ILogger<TelegramBotApiClient> logger)
    : ITelegramBotApiClient
{
    private const string BaseUrl = "https://tapi.bale.ai";
    private static readonly TimeSpan[] RetryDelays =
    [
        TimeSpan.FromMilliseconds(300),
        TimeSpan.FromMilliseconds(800),
        TimeSpan.FromSeconds(2)
    ];
    private const int MaxAttempts = 4;

    public async Task<string> SendDocumentAsync(string botToken, long chatId, Stream fileStream, string fileName, CancellationToken ct = default)
    {
        var url = $"{BaseUrl}/bot{botToken}/sendDocument";
        var startPosition = fileStream.CanSeek ? fileStream.Position : 0;
        Stream? bufferedCopy = null;

        if (!fileStream.CanSeek)
        {
            bufferedCopy = new MemoryStream();
            await fileStream.CopyToAsync(bufferedCopy, ct);
            bufferedCopy.Position = 0;
            fileStream = bufferedCopy;
        }

        try
        {
            for (var attempt = 1; attempt <= MaxAttempts; attempt++)
            {
                try
                {
                    if (fileStream.CanSeek)
                        fileStream.Position = startPosition;

                    using var content = new MultipartFormDataContent();
                    content.Add(new StringContent(chatId.ToString()), "chat_id");

                    using var streamContent = new StreamContent(fileStream);
                    streamContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
                    content.Add(streamContent, "document", fileName);

                    using var response = await httpClient.PostAsync(url, content, ct);
                    var json = await response.Content.ReadAsStringAsync(ct);

                    if (!response.IsSuccessStatusCode)
                    {
                        if (IsRetriableStatusCode(response.StatusCode) && attempt < MaxAttempts)
                        {
                            await DelayRetryAsync(
                                attempt,
                                $"Telegram sendDocument returned {(int)response.StatusCode}",
                                null,
                                ct);
                            continue;
                        }

                        logger.LogError("Telegram sendDocument failed: {Response}", json);
                        throw new InvalidOperationException($"Telegram API error: {response.StatusCode}");
                    }

                    // Parse the response to get file_id
                    using var doc = JsonDocument.Parse(json);
                    var result = doc.RootElement.GetProperty("result");
                    var document = result.GetProperty("document");
                    var fileId = document.GetProperty("file_id").GetString()
                        ?? throw new InvalidOperationException("No file_id in Telegram response");

                    return fileId;
                }
                catch (OperationCanceledException ex) when (!ct.IsCancellationRequested && attempt < MaxAttempts)
                {
                    await DelayRetryAsync(attempt, "Telegram sendDocument timed out", ex, ct);
                }
                catch (HttpRequestException ex) when (attempt < MaxAttempts)
                {
                    await DelayRetryAsync(attempt, "Telegram sendDocument transport error", ex, ct);
                }
                catch (IOException ex) when (attempt < MaxAttempts)
                {
                    await DelayRetryAsync(attempt, "Telegram sendDocument stream I/O error", ex, ct);
                }
            }
        }
        finally
        {
            if (bufferedCopy is not null)
                await bufferedCopy.DisposeAsync();
        }

        throw new InvalidOperationException("Telegram sendDocument failed after all retry attempts.");
    }

    public async Task<Stream> DownloadFileAsync(string botToken, string telegramFileId, CancellationToken ct = default)
    {
        // First, get the file path
        var getFileUrl = $"{BaseUrl}/bot{botToken}/getFile?file_id={telegramFileId}";
        var getFileResponse = await httpClient.GetAsync(getFileUrl, ct);
        var getFileJson = await getFileResponse.Content.ReadAsStringAsync(ct);

        if (!getFileResponse.IsSuccessStatusCode)
        {
            logger.LogError("Telegram getFile failed: {Response}", getFileJson);
            throw new InvalidOperationException($"Telegram API error: {getFileResponse.StatusCode}");
        }

        using var doc = JsonDocument.Parse(getFileJson);
        var filePath = doc.RootElement.GetProperty("result").GetProperty("file_path").GetString()
            ?? throw new InvalidOperationException("No file_path in Telegram response");

        // Download the file
        var downloadUrl = $"{BaseUrl}/file/bot{botToken}/{filePath}";
        var stream = await httpClient.GetStreamAsync(downloadUrl, ct);

        // Copy to memory stream so we can dispose the HTTP response
        var memoryStream = new MemoryStream();
        await stream.CopyToAsync(memoryStream, ct);
        memoryStream.Position = 0;
        return memoryStream;
    }

    private async Task DelayRetryAsync(int attempt, string reason, Exception? exception, CancellationToken ct)
    {
        var delay = RetryDelays[Math.Min(attempt - 1, RetryDelays.Length - 1)];
        logger.LogWarning(exception,
            "{Reason}. Retrying attempt {NextAttempt}/{MaxAttempts} in {DelayMs} ms.",
            reason, attempt + 1, MaxAttempts, delay.TotalMilliseconds);
        await Task.Delay(delay, ct);
    }

    private static bool IsRetriableStatusCode(HttpStatusCode statusCode)
        => statusCode == HttpStatusCode.TooManyRequests || (int)statusCode >= 500;
}
