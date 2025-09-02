using CurrencyConverter.Infrastructure.Cache;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter.UnitTests.Helpers
{
    public sealed class InMemoryCache : IExchangeRateCache
    {
        private readonly Dictionary<string, (DateTimeOffset Expiry, object? Value)> _store = new();

        public Task<(bool Hit, T? Value)> TryGetAsync<T>(string key, CancellationToken ct)
        {
            if (_store.TryGetValue(key, out var entry) && entry.Expiry > DateTimeOffset.UtcNow)
            {
                T? v = (T)entry.Value!;
                return Task.FromResult<(bool Hit, T? Value)>((true, v));
            }

            return Task.FromResult<(bool Hit, T? Value)>((false, default(T?)));
        }

        public Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken ct)
        {
            _store[key] = (DateTimeOffset.UtcNow.Add(ttl), value!);
            return Task.CompletedTask;
        }
    }

}
