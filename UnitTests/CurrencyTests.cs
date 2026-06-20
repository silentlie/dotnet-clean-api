using Domain.Entities;
using Domain.Exceptions;

namespace UnitTests;

public class CurrencyTests
{
    [Fact]
    public void Same_currency_uses_code_not_descriptive_metadata()
    {
        var firstCurrency = new Currency("usd", "US Dollar", "$", 2);
        var secondCurrency = new Currency("USD", "United States Dollar", "US$", 2);

        Assert.Equal("USD", firstCurrency.Code);
        Assert.True(firstCurrency.HasSameCodeAs(secondCurrency));
    }

    [Theory]
    [InlineData("US")]
    [InlineData("USDD")]
    [InlineData("U1D")]
    public void Constructor_rejects_invalid_iso_codes(string code)
    {
        var exception = Assert.Throws<InvalidCurrencyCodeException>(
            () => new Currency(code, "Test currency"));

        Assert.Equal(DomainErrorCodes.Currency.InvalidCode, exception.Code);
        Assert.Equal("code", exception.ParameterName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_uses_standard_argument_error_for_missing_code(string code)
    {
        Assert.Throws<ArgumentException>(() => new Currency(code, "Test currency"));
    }
}
