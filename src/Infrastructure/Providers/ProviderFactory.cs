using CurrencyConverter.Application.Abstractions;
using CurrencyConverter.Infrastructure.Providers.Frankfurter;
using Microsoft.Extensions.DependencyInjection;

namespace CurrencyConverter.Infrastructure.Providers;

public sealed class ProviderFactory(IServiceProvider sp)
{
    public IExchangeRateProvider Resolve(string? name = null) => name?.ToLowerInvariant() switch
    {
        "frankfurter" or null => sp.GetRequiredService<FrankfurterProvider>(),
        _ => throw new NotSupportedException($"Unknown provider: {name}")
    };
}
