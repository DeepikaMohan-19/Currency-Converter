namespace CurrencyConverter.Infrastructure.Cache;

public interface IExchangeRateCache
{
    Task<(bool Hit, T? Value)> TryGetAsync<T>(string key, CancellationToken ct);
    Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken ct);
}
