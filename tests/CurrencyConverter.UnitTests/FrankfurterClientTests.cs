using System.Net;
using CurrencyConverter.Infrastructure.Providers.Frankfurter;
using CurrencyConverter.UnitTests.Helpers;
using FluentAssertions;
using Xunit;

public class FrankfurterClientTests
{
    [Fact]
    public async Task Latest_ParsesJson()
    {
        var http = FakeHttpMessageHandler.CreateClient(
            _ => FakeHttpMessageHandler.Json(HttpStatusCode.OK, """
            {"base":"EUR","date":"2024-01-01","rates":{"USD":1.1}}
            """),
            "https://api.frankfurter.app");

        var sut = new FrankfurterClient(http);
        var dto = await sut.Latest("EUR", default);
        dto.@base.Should().Be("EUR");
        dto.rates["USD"].Should().Be(1.1m);
    }

    [Fact]
    public async Task History_ParsesTimeSeries()
    {
        var http = FakeHttpMessageHandler.CreateClient(
            _ => FakeHttpMessageHandler.Json(HttpStatusCode.OK, """
            {"base":"EUR","start_date":"2024-01-01","end_date":"2024-01-02","rates":{"2024-01-01":{"USD":1.1},"2024-01-02":{"USD":1.2}}}
            """),
            "https://api.frankfurter.app");

        var sut = new FrankfurterClient(http);
        var dto = await sut.History(new DateOnly(2024, 1, 1), new DateOnly(2024, 1, 2), "EUR", default);
        dto.rates["2024-01-02"]["USD"].Should().Be(1.2m);
    }
}
