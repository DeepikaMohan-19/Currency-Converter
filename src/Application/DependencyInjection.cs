using Microsoft.Extensions.DependencyInjection;
using CurrencyConverter.Application.Abstractions;
using CurrencyConverter.Application.Services;

namespace CurrencyConverter.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
        => services.AddScoped<IExchangeService, ExchangeService>();
}
