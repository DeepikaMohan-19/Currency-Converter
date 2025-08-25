using CurrencyConverter.Application.Abstractions;
using CurrencyConverter.Application.DTOs;
using CurrencyConverter.Infrastructure.Cache;

namespace CurrencyConverter.Infrastructure.Providers.Frankfurter;

public sealed class FrankfurterProvider(FrankfurterClient client, IExchangeRateCache cache) : IExchangeRateProvider
{
    public string Name => "frankfurter";
    private static readonly TimeSpan LatestTtl = TimeSpan.FromMinutes(15);

    public async Task<LatestRatesResponse> GetLatestAsync(string baseCcy, CancellationToken ct)
    {
        var key = $"latest:{baseCcy}";
        var cached = await cache.TryGetAsync<LatestRatesResponse>(key, ct);
        if (cached.Hit) return cached.Value!;

        var dto = await client.Latest(baseCcy, ct);
        var res = new LatestRatesResponse(dto.@base, DateOnly.Parse(dto.date), dto.rates);
        await cache.SetAsync(key, res, LatestTtl, ct);
        return res;
    }

    public async Task<ConvertResponse> ConvertAsync(string baseCcy, string toCcy, decimal amount, CancellationToken ct)
    {
        var key = $"convert:{baseCcy}:{toCcy}:{Math.Round(amount,2)}";
        var cached = await cache.TryGetAsync<ConvertResponse>(key, ct);
        if (cached.Hit) return cached.Value!;

        var dto = await client.Convert(baseCcy, toCcy, amount, ct);
        var rate = dto.rates[toCcy];
        var res = new ConvertResponse(baseCcy, toCcy, amount, rate, Math.Round(amount * rate, 4), DateOnly.Parse(dto.date));
        await cache.SetAsync(key, res, TimeSpan.FromMinutes(5), ct);
        return res;
    }

    public async Task<HistoricalRatesResponse> GetHistoricalAsync(
    string baseCcy, DateOnly from, DateOnly to, int page, int pageSize, CancellationToken ct)
    {
        var totalDays = (to.ToDateTime(TimeOnly.MinValue) - from.ToDateTime(TimeOnly.MinValue)).Days + 1;
        var skip = (page - 1) * pageSize;
        var takeFrom = from.AddDays(skip);
        var takeTo = takeFrom.AddDays(Math.Min(pageSize, totalDays - skip) - 1);
        if (takeFrom > to)
            return new HistoricalRatesResponse(baseCcy, from, to, page, pageSize, totalDays, new List<LatestRatesResponse>());

        var key = $"history:{baseCcy}:{takeFrom}-{takeTo}";
        var cached = await cache.TryGetAsync<HistoricalRatesResponse>(key, ct);
        if (cached.Hit) return cached.Value!;

        var dto = await client.History(takeFrom, takeTo, baseCcy, ct);

        var list = dto.rates
            .OrderBy(kv => kv.Key)
            .Select(kv => new LatestRatesResponse(
                dto.@base,
                DateOnly.Parse(kv.Key),
                kv.Value))
            .ToList();

        var res = new HistoricalRatesResponse(baseCcy, from, to, page, pageSize, totalDays, list);
        await cache.SetAsync(key, res, TimeSpan.FromMinutes(15), ct);
        return res;
    }
}
