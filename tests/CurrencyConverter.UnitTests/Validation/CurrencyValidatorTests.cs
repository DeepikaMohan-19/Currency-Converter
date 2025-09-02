using CurrencyConverter.Application.Validation;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace CurrencyConverter.UnitTests.Validation
{
    public class CurrencyValidatorTests
    {
        [Theory]
        [InlineData("USD")]
        [InlineData("EUR")]
        [InlineData("INR")]
        public void EnsureValid_ValidIso_DoesNotThrow(string ccy)
            => FluentActions.Invoking(() => CurrencyValidator.EnsureValid(ccy)).Should().NotThrow();

        [Theory]
        [InlineData("us")]
        [InlineData("123")]
        [InlineData("")]
        [InlineData("   ")]
        public void EnsureValid_InvalidIso_Throws(string ccy)
            => FluentActions.Invoking(() => CurrencyValidator.EnsureValid(ccy))
               .Should().Throw<ValidationException>()
               .Which.Code.Should().Be("ERR_INVALID_CCY");

        [Theory]
        [InlineData("TRY")]
        [InlineData("PLN")]
        [InlineData("THB")]
        [InlineData("MXN")]
        public void EnsureValid_Excluded_Throws(string ccy)
            => FluentActions.Invoking(() => CurrencyValidator.EnsureValid(ccy))
               .Should().Throw<ValidationException>()
               .Which.Code.Should().Be("ERR_EXCLUDED_CCY");

        [Fact]
        public void EnsureValidPair_Same_Throws()
            => FluentActions.Invoking(() => CurrencyValidator.EnsureValidPair("USD", "USD"))
               .Should().Throw<ValidationException>()
               .Which.Code.Should().Be("ERR_BAD_REQUEST");
    }
}
