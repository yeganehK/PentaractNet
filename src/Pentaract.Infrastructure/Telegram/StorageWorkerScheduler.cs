using System.Collections.Concurrent;
using Pentaract.Domain;
using Pentaract.Domain.Entities;

namespace Pentaract.Infrastructure.Telegram;

/// <summary>
/// Rate-limited bot token scheduler using sliding window.
/// Ensures no more than 18 RPM per bot token.
/// </summary>
public class StorageWorkerScheduler
{
    private readonly ConcurrentDictionary<Guid, Queue<DateTime>> _usageWindows = new();
    private readonly SemaphoreSlim _lock = new(1, 1);

    /// <summary>
    /// Selects an available worker that hasn't exceeded its rate limit.
    /// Waits if all workers are busy.
    /// </summary>
    public async Task<StorageWorker> GetAvailableWorkerAsync(
        List<StorageWorker> workers,
        CancellationToken ct = default)
    {
        while (!ct.IsCancellationRequested)
        {
            await _lock.WaitAsync(ct);
            try
            {
                var now = DateTime.UtcNow;
                var windowStart = now - Constants.RateLimitWindow;

                foreach (var worker in workers)
                {
                    var window = _usageWindows.GetOrAdd(worker.Id, _ => new Queue<DateTime>());

                    // Remove expired entries
                    while (window.Count > 0 && window.Peek() < windowStart)
                        window.Dequeue();

                    if (window.Count < Constants.TelegramRpmLimit)
                    {
                        window.Enqueue(now);
                        return worker;
                    }
                }
            }
            finally
            {
                _lock.Release();
            }

            // All workers busy, wait a bit
            await Task.Delay(500, ct);
        }

        throw new OperationCanceledException();
    }
}
