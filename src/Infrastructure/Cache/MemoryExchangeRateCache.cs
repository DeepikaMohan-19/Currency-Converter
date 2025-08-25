using Microsoft.Extensions.Caching.Memory;

namespace CurrencyConverter.Infrastructure.Cache;

public sealed class MemoryExchangeRateCache(IMemoryCache cache) : IExchangeRateCache
{
    public Task<(bool Hit, T? Value)> TryGetAsync<T>(string key, CancellationToken ct)
        => Task.FromResult(cache.TryGetValue(key, out T? v) ? (true, v) : (false, default(T?)));

    public Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken ct)
    { cache.Set(key, value, ttl); return Task.CompletedTask; }
}
