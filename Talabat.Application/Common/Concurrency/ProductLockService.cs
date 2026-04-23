using System.Collections.Concurrent;

namespace Talabat.Application.Common.Concurrency;

public class ProductLockService : IDisposable
{
    private readonly ConcurrentDictionary<int, SemaphoreSlim> _productLocks = new();
    private readonly ConcurrentDictionary<int, DateTime> _lockLastUsed = new();
    private readonly Timer _cleanupTimer;
    private readonly ILogger<ProductLockService> _logger;

    public ProductLockService(ILogger<ProductLockService> logger)
    {
        _logger = logger;
        _cleanupTimer = new Timer(_ => CleanupOldLocks(), null, 
            TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5));
    }

    public async Task<IDisposable> AcquireLockAsync(int productId, TimeSpan timeout, CancellationToken cancellationToken = default)
    {
        var semaphore = _productLocks.GetOrAdd(productId, _ => new SemaphoreSlim(1, 1));
        _lockLastUsed.AddOrUpdate(productId, DateTime.UtcNow, (_, __) => DateTime.UtcNow);

        try
        {
            var acquired = await semaphore.WaitAsync(timeout, cancellationToken);
            
            if (!acquired)
                throw new TimeoutException($"Could not acquire lock for product {productId} within {timeout}");

            _logger.LogDebug("Acquired lock for product {ProductId}", productId);
            return new DisposableLock(() => ReleaseLock(productId));
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning("Lock acquisition for product {ProductId} was cancelled", productId);
            throw;
        }
    }

    private void ReleaseLock(int productId)
    {
        if (_productLocks.TryGetValue(productId, out var semaphore))
        {
            semaphore.Release();
            _lockLastUsed.AddOrUpdate(productId, DateTime.UtcNow, (_, __) => DateTime.UtcNow);
            _logger.LogDebug("Released lock for product {ProductId}", productId);
        }
    }

    private void CleanupOldLocks()
    {
        var cutoff = DateTime.UtcNow.AddMinutes(-10);
        var oldLocks = _lockLastUsed.Where(x => x.Value < cutoff).ToList();

        foreach (var oldLock in oldLocks)
        {
            if (_lockLastUsed.TryRemove(oldLock.Key, out _))
            {
                _productLocks.TryRemove(oldLock.Key, out var semaphore);
                semaphore?.Dispose();
                _logger.LogInformation("Cleaned up unused lock for product {ProductId}", oldLock.Key);
            }
        }
    }

    public void Dispose()
    {
        _cleanupTimer?.Dispose();
        foreach (var semaphore in _productLocks.Values)
        {
            semaphore.Dispose();
        }
        _productLocks.Clear();
        _lockLastUsed.Clear();
    }
}