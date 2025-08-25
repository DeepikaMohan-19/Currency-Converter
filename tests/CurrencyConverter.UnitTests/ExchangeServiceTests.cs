using CurrencyConverter.Application.Abstractions;
using CurrencyConverter.Application.DTOs;
using CurrencyConverter.Application.Services;
using FluentAssertions;
using NSubstitute;
using Xunit;

public class ExchangeServiceTests
{
    [Fact]
    public async Task Latest_ValidBase_Returns()
    {
        var provider = Substitute.For<IExchangeRateProvider>();
        provider.GetLatestAsync("EUR", Arg.Any<CancellationToken>())
            .Returns(new LatestRatesResponse("EUR", new DateOnly(2025,1,1), new Dictionary<string, decimal>{{"USD",1.1m}}));
        var svc = new ExchangeService(provider);
        var res = await svc.Latest("EUR", default);
        res.Rates["USD"].Should().Be(1.1m);
    }
}
