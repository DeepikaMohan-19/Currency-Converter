using CurrencyConverter.Application.Abstractions;
using CurrencyConverter.Application.DTOs;
using CurrencyConverter.Application.Services;
using CurrencyConverter.Application.Validation;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace CurrencyConverter.UnitTests.Application
{
    public class ExchangeServiceTests
    {
        [Fact]
        public async Task Latest_Delegates_To_Provider()
        {
            var provider = Substitute.For<IExchangeRateProvider>();
            provider.GetLatestAsync("EUR", Arg.Any<CancellationToken>())
                .Returns(new LatestRatesResponse(
                    "EUR",
                    new DateOnly(2025, 1, 1),
                    new Dictionary<string, decimal> { { "USD", 1.1m } }
                ));

            var svc = new ExchangeService(provider);

            var res = await svc.Latest("EUR", default);

            res.Base.Should().Be("EUR");
            res.Rates["USD"].Should().Be(1.1m);
            await provider.Received(1).GetLatestAsync("EUR", Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Convert_AmountLessOrEqualZero_Throws()
        {
            var provider = Substitute.For<IExchangeRateProvider>();
            var svc = new ExchangeService(provider);

            await FluentActions.Awaiting(() => svc.Convert("USD", "EUR", 0, default))
                .Should().ThrowAsync<ValidationException>()
                .WithMessage("*Amount must be > 0*");

            await provider.DidNotReceiveWithAnyArgs()
                .ConvertAsync(default!, default!, default, default);
        }

        [Fact]
        public async Task History_InvalidPagination_Throws()
        {
            var provider = Substitute.For<IExchangeRateProvider>();
            var svc = new ExchangeService(provider);

            await FluentActions.Awaiting(() =>
                    svc.History("USD",
                        new DateOnly(2024, 1, 2),  
                        new DateOnly(2024, 1, 1),
                        1, 7, default))
                .Should().ThrowAsync<ValidationException>();

            await FluentActions.Awaiting(() =>
                    svc.History("USD",
                        new DateOnly(2024, 1, 1),
                        new DateOnly(2024, 1, 2),
                        0, 7, default))          
                .Should().ThrowAsync<ValidationException>();

            await FluentActions.Awaiting(() =>
                    svc.History("USD",
                        new DateOnly(2024, 1, 1),
                        new DateOnly(2024, 1, 2),
                        1, 0, default))           
                .Should().ThrowAsync<ValidationException>();

            await provider.DidNotReceiveWithAnyArgs()
                .GetHistoricalAsync(default!, default, default, default, default, default);
        }
    }
}
