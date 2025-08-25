using CurrencyConverter.Application.DTOs;

namespace CurrencyConverter.Application.Abstractions;

public interface IExchangeService
{
    Task<LatestRatesResponse> Latest(string baseCcy, CancellationToken ct);
    Task<ConvertResponse> Convert(string baseCcy, string toCcy, decimal amount, CancellationToken ct);
    Task<HistoricalRatesResponse> History(string baseCcy, DateOnly from, DateOnly to, int page, int pageSize, CancellationToken ct);
}
