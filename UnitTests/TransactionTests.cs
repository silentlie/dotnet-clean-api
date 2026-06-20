using Domain.Entities;
using Domain.ValueObjects;

namespace UnitTests;

public class TransactionTests
{
    private static readonly Currency Aud = new("AUD", "Australian Dollar", "$");
    private static readonly Currency Usd = new("USD", "US Dollar", "$");

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_rejects_non_positive_amount(decimal amount)
    {
        var source = CreateAccount(Aud, "SOURCE");
        var destination = CreateAccount(Aud, "DESTINATION");

        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => new Transaction(source, destination, new Money(amount, Aud)));

        Assert.Equal("money", exception.ParamName);
    }

    [Fact]
    public void Constructor_rejects_same_source_and_destination_account()
    {
        var account = CreateAccount(Aud, "ACCOUNT");

        var exception = Assert.Throws<ArgumentException>(
            () => new Transaction(account, account, new Money(1, Aud)));

        Assert.Equal("toAccount", exception.ParamName);
    }

    [Fact]
    public void Constructor_rejects_currency_different_from_source_account()
    {
        var source = CreateAccount(Aud, "SOURCE");
        var destination = CreateAccount(Aud, "DESTINATION");

        var exception = Assert.Throws<InvalidOperationException>(
            () => new Transaction(source, destination, new Money(1, Usd)));

        Assert.Equal("Transaction currency must match the source account currency.", exception.Message);
    }

    [Fact]
    public void Constructor_rejects_currency_different_from_destination_account()
    {
        var source = CreateAccount(Aud, "SOURCE");
        var destination = CreateAccount(Usd, "DESTINATION");

        var exception = Assert.Throws<InvalidOperationException>(
            () => new Transaction(source, destination, new Money(1, Aud)));

        Assert.Equal("Transaction currency must match the destination account currency.", exception.Message);
    }

    [Theory]
    [InlineData(AccountStatus.Pending)]
    [InlineData(AccountStatus.Frozen)]
    [InlineData(AccountStatus.Closed)]
    public void Constructor_rejects_inactive_source_account(AccountStatus status)
    {
        var source = CreateAccount(Aud, "SOURCE");
        var destination = CreateAccount(Aud, "DESTINATION");
        SetStatus(source, status);

        var exception = Assert.Throws<InvalidOperationException>(
            () => new Transaction(source, destination, new Money(1, Aud)));

        Assert.Equal("The source account must be active.", exception.Message);
    }

    [Theory]
    [InlineData(AccountStatus.Pending)]
    [InlineData(AccountStatus.Frozen)]
    [InlineData(AccountStatus.Closed)]
    public void Constructor_rejects_inactive_destination_account(AccountStatus status)
    {
        var source = CreateAccount(Aud, "SOURCE");
        var destination = CreateAccount(Aud, "DESTINATION");
        SetStatus(destination, status);

        var exception = Assert.Throws<InvalidOperationException>(
            () => new Transaction(source, destination, new Money(1, Aud)));

        Assert.Equal("The destination account must be active.", exception.Message);
    }

    [Fact]
    public void Constructor_rejects_insufficient_source_balance()
    {
        var source = CreateAccount(Aud, "SOURCE");
        var destination = CreateAccount(Aud, "DESTINATION");

        var exception = Assert.Throws<InvalidOperationException>(
            () => new Transaction(source, destination, new Money(1, Aud)));

        Assert.Equal("The source account has insufficient funds.", exception.Message);
    }

    private static Account CreateAccount(Currency currency, string productCode)
    {
        var owner = new Person("Test", "Owner", $"{Guid.NewGuid()}@example.com", "0400000000");
        var product = new AccountProduct(productCode, $"{currency.Code} account", currency);
        return new Account(owner, product);
    }

    private static void SetStatus(Account account, AccountStatus status) =>
        typeof(Account).GetProperty(nameof(Account.Status))!.SetValue(account, status);
}
