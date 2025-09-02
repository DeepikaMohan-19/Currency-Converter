namespace CurrencyConverter.Application.DTOs;

public record LatestRatesResponse(string Base, DateOnly Date, IReadOnlyDictionary<string, decimal> Rates);
public record ConvertRequest(string Base, string To, decimal Amount);
public record ConvertResponse(string Base, string To, decimal Amount, decimal Rate, decimal Converted, DateOnly Date);
public record HistoricalRatesResponse(string Base, DateOnly From, DateOnly To, int Page, int PageSize, int TotalDays, IReadOnlyList<LatestRatesResponse> Days);
