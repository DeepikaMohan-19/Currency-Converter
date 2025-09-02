using System.Net.Http.Json;

namespace CurrencyConverter.Infrastructure.Providers.Frankfurter;

public sealed class FrankfurterClient(HttpClient http)
{
    public async Task<LatestDto> Latest(string @base, CancellationToken ct)
        => await http.GetFromJsonAsync<LatestDto>($"/latest?from={@base}", ct) ?? throw new InvalidOperationException("Empty latest");

    public async Task<LatestDto> Convert(string @base, string to, decimal amount, CancellationToken ct)
        => await http.GetFromJsonAsync<LatestDto>($"/latest?amount={amount}&from={@base}&to={to}", ct) ?? throw new InvalidOperationException("Empty convert");

    public async Task<TimeSeriesDto> History(DateOnly from, DateOnly to, string @base, CancellationToken ct)
       => await http.GetFromJsonAsync<TimeSeriesDto>($"/{from:yyyy-MM-dd}..{to:yyyy-MM-dd}?from={@base}", ct)
          ?? throw new InvalidOperationException("Empty history");

}
