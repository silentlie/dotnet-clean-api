using Domain.Entities;

namespace UnitTests;

public class TransactionTests
{
    private static readonly Currency Aud = new("AUD", "Australian Dollar", "$");
    private static readonly Currency Usd = new("USD", "US Dollar", "$");

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_rejects_non_positive_amount(long amount)
    {
        var source = CreateAccount(Aud, "SOURCE");
        var destination = CreateAccount(Aud, "DESTINATION");

        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => new Transaction(source, destination, amount));

        Assert.Equal("amountInMinorUnits", exception.ParamName);
    }

    [Fact]
    public void Constructor_rejects_same_source_and_destination_account()
    {
        var account = CreateAccount(Aud, "ACCOUNT");

        var exception = Assert.Throws<ArgumentException>(
            () => new Transaction(account, account, 1));

        Assert.Equal("toAccount", exception.ParamName);
    }

    [Fact]
    public void Constructor_rejects_accounts_with_different_currencies()
    {
        var source = CreateAccount(Aud, "SOURCE");
        var destination = CreateAccount(Usd, "DESTINATION");

        var exception = Assert.Throws<InvalidOperationException>(
            () => new Transaction(source, destination, 1));

        Assert.Equal("Source and destination accounts must use the same currency.", exception.Message);
    }

    [Fact]
    public void Constructor_uses_source_currency_when_account_currency_codes_match()
    {
        var sourceCurrency = new Currency("AUD", "Australian Dollar", "$");
        var destinationCurrency = new Currency("aud", "Australian Dollars", "A$");
        var source = CreateAccount(sourceCurrency, "SOURCE");
        var destination = CreateAccount(destinationCurrency, "DESTINATION");
        SetBalance(source, 100);

        var transaction = new Transaction(source, destination, 25);

        Assert.Equal(25, transaction.Amount);
        Assert.Equal("AUD", transaction.CurrencyCode);
        Assert.Same(sourceCurrency, transaction.Currency);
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
            () => new Transaction(source, destination, 1));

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
            () => new Transaction(source, destination, 1));

        Assert.Equal("The destination account must be active.", exception.Message);
    }

    [Fact]
    public void Constructor_rejects_insufficient_source_balance()
    {
        var source = CreateAccount(Aud, "SOURCE");
        var destination = CreateAccount(Aud, "DESTINATION");

        var exception = Assert.Throws<InvalidOperationException>(
            () => new Transaction(source, destination, 1));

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

    private static void SetBalance(Account account, long balance) =>
        typeof(Account).GetProperty(nameof(Account.Balance))!.SetValue(account, balance);
}
