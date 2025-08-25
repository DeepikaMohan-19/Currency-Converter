using CurrencyConverter.Application.DTOs;

namespace CurrencyConverter.Application.Abstractions;

public interface IExchangeRateProvider
{
    Task<LatestRatesResponse> GetLatestAsync(string baseCcy, CancellationToken ct);
    Task<ConvertResponse> ConvertAsync(string baseCcy, string toCcy, decimal amount, CancellationToken ct);
    Task<HistoricalRatesResponse> GetHistoricalAsync(string baseCcy, DateOnly from, DateOnly to, int page, int pageSize, CancellationToken ct);
    string Name { get; }
}
