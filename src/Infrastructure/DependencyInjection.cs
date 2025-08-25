using Amazon.DynamoDBv2;
using CurrencyConverter.Infrastructure.Cache;
using CurrencyConverter.Infrastructure.Providers;
using CurrencyConverter.Infrastructure.Providers.Frankfurter;
using CurrencyConverter.Infrastructure.Time;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using CurrencyConverter.Application.Abstractions;

namespace CurrencyConverter.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddSingleton<IClock, SystemClock>();

        var useDdb = config.GetValue("Cache:UseDynamoDb", false);
        if (useDdb)
        {
            services.AddAWSService<IAmazonDynamoDB>();
            services.AddSingleton<IExchangeRateCache>(sp => new DynamoDbExchangeRateCache(
                sp.GetRequiredService<IAmazonDynamoDB>(),
                config["Cache:DynamoDb:TableName"]!));
        }
        else
        {
            services.AddMemoryCache();
            services.AddSingleton<IExchangeRateCache, MemoryExchangeRateCache>();
        }

        services.AddHttpClient<FrankfurterClient>(c =>
        {
            c.BaseAddress = new Uri(config["Providers:Frankfurter:BaseUrl"] ?? "https://api.frankfurter.app");
            c.Timeout = TimeSpan.FromSeconds(10);
        });
        services.AddScoped<FrankfurterProvider>();
        services.AddScoped<ProviderFactory>();

        return services;
    }
}
