using CurrencyConverter.Application.Abstractions;
using CurrencyConverter.Application.DTOs;
using CurrencyConverter.Application.Validation;

namespace CurrencyConverter.Application.Services;

public sealed class ExchangeService(IExchangeRateProvider provider) : IExchangeService
{
    public Task<LatestRatesResponse> Latest(string baseCcy, CancellationToken ct)
    {
        CurrencyValidator.EnsureValid(baseCcy);
        return provider.GetLatestAsync(baseCcy, ct);
    }

    public Task<ConvertResponse> Convert(string baseCcy, string toCcy, decimal amount, CancellationToken ct)
    {
        CurrencyValidator.EnsureValidPair(baseCcy, toCcy);
        if (amount <= 0) throw new ValidationException("ERR_AMOUNT", "Amount must be > 0");
        return provider.ConvertAsync(baseCcy, toCcy, amount, ct);
    }

    public Task<HistoricalRatesResponse> History(string baseCcy, DateOnly from, DateOnly to, int page, int pageSize, CancellationToken ct)
    {
        CurrencyValidator.EnsureValid(baseCcy);
        if (from > to) throw new ValidationException(CurrencyConverter.Contracts.Errors.ErrorCodes.BadRequest, "'from' must be <= 'to'");
        if (page < 1 || pageSize is < 1 or > 31) throw new ValidationException(CurrencyConverter.Contracts.Errors.ErrorCodes.BadRequest, "Invalid pagination");
        return provider.GetHistoricalAsync(baseCcy, from, to, page, pageSize, ct);
    }
}
