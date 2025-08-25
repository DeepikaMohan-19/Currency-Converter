namespace CurrencyConverter.Infrastructure.Providers.Frankfurter;

public sealed class LatestDto
{
    public string @base { get; set; } = default!;
    public string date { get; set; } = default!;
    public Dictionary<string, decimal> rates { get; set; } = new();
}

public sealed class TimeSeriesDto
{
    public string @base { get; set; } = default!;
    public string start_date { get; set; } = default!;
    public string end_date { get; set; } = default!;
    public Dictionary<string, Dictionary<string, decimal>> rates { get; set; } = new();
}
