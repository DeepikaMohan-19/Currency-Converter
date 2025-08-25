using CurrencyConverter.Infrastructure.Cache;
using CurrencyConverter.Infrastructure.Providers.Frankfurter;
using CurrencyConverter.UnitTests.Helpers;
using FluentAssertions;
using Xunit;

public class FrankfurterProviderTests
{
    [Fact]
    public async Task Latest_UsesCache()
    {
        var http = FakeHttpMessageHandler.CreateClient(
            _ => FakeHttpMessageHandler.Json(System.Net.HttpStatusCode.OK, """{"base":"EUR","date":"2024-01-01","rates":{"USD":1.1}}"""),
            "https://api.frankfurter.dev/v1/");
        var client = new FrankfurterClient(http);
        IExchangeRateCache cache = new InMemoryCache();
        var provider = new FrankfurterProvider(client, cache);

        var a = await provider.GetLatestAsync("EUR", default);
        var b = await provider.GetLatestAsync("EUR", default);
        a.Rates["USD"].Should().Be(1.1m);
        b.Rates["USD"].Should().Be(1.1m);
    }

    [Fact]
    public async Task Convert_ComputesAmount()
    {
        var http = FakeHttpMessageHandler.CreateClient(
            _ => FakeHttpMessageHandler.Json(System.Net.HttpStatusCode.OK, """{"base":"EUR","date":"2024-01-01","rates":{"USD":2.0}}"""),
            "https://api.frankfurter.dev/v1/");
        var client = new FrankfurterClient(http);
        var cache = new InMemoryCache();
        var provider = new FrankfurterProvider(client, cache);

        var res = await provider.ConvertAsync("EUR", "USD", 12.5m, default);
        res.Rate.Should().Be(2.0m);
        res.Converted.Should().Be(25.0m);
    }
}
