using Domain.Entities;
using Domain.ValueObjects;

namespace UnitTests;

public class MoneyTests
{
    [Fact]
    public void Amount_uses_minor_units()
    {
        var aud = new Currency("AUD", "Australian Dollar", "$", 2);
        var money = new Money(1_234, aud);

        Assert.Equal(1_234, money.Amount);
        Assert.Equal(12.34m, money.ToDecimalAmount());
        Assert.Equal("12.34 AUD", money.ToString());
    }

    [Fact]
    public void Decimal_conversion_uses_currency_decimal_places()
    {
        var kwd = new Currency("KWD", "Kuwaiti Dinar", decimalPlaces: 3);
        var money = new Money(1_234, kwd);

        Assert.Equal(1.234m, money.ToDecimalAmount());
    }

    [Fact]
    public void Arithmetic_uses_checked_integer_operations()
    {
        var aud = new Currency("AUD", "Australian Dollar", "$", 2);
        var left = new Money(long.MaxValue, aud);
        var right = new Money(1, aud);

        Assert.Throws<OverflowException>(() => left + right);
    }
}
