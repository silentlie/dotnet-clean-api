using Domain.Entities;
using Domain.Exceptions;

namespace UnitTests;

public class AccountTests
{
    private static readonly Currency Aud = new("AUD", "Australian Dollar", "$");

    [Fact]
    public void Credit_and_debit_mutate_balance_in_minor_units()
    {
        var account = CreateAccount();

        account.Credit(100);
        account.Debit(40);

        Assert.Equal(60, account.Balance);
    }

    [Fact]
    public void Debit_rejects_insufficient_funds_without_mutating_balance()
    {
        var account = CreateAccount();
        account.Credit(50);

        var exception = Assert.Throws<InsufficientFundsException>(() => account.Debit(51));

        Assert.Equal(DomainErrorCodes.Account.InsufficientFunds, exception.Code);
        Assert.Equal(50, account.Balance);
    }

    [Fact]
    public void Credit_rejects_overflow_without_mutating_balance()
    {
        var account = CreateAccount();
        account.Credit(long.MaxValue);

        var exception = Assert.Throws<AccountBalanceLimitExceededException>(() => account.Credit(1));

        Assert.Equal(DomainErrorCodes.Account.BalanceLimitExceeded, exception.Code);
        Assert.Equal(long.MaxValue, account.Balance);
    }

    [Fact]
    public void Balance_mutations_require_an_active_account()
    {
        var account = CreateAccount();
        account.Freeze();

        Assert.Throws<AccountNotActiveException>(() => account.Credit(1));
        Assert.Throws<AccountNotActiveException>(() => account.Debit(1));
    }

    [Fact]
    public void Lifecycle_methods_change_status_and_closed_is_terminal()
    {
        var account = CreateAccount();

        account.MarkPending();
        Assert.Equal(AccountStatus.Pending, account.Status);

        account.Activate();
        account.Freeze();
        Assert.Equal(AccountStatus.Frozen, account.Status);

        account.Close();
        Assert.Equal(AccountStatus.Closed, account.Status);
        Assert.Throws<ClosedAccountStatusChangeException>(() => account.Activate());
    }

    [Fact]
    public void Close_requires_zero_balance()
    {
        var account = CreateAccount();
        account.Credit(1);

        Assert.Throws<AccountBalanceNotZeroException>(() => account.Close());

        Assert.Equal(AccountStatus.Active, account.Status);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Balance_mutations_reject_non_positive_amounts(long amount)
    {
        var account = CreateAccount();

        var creditException = Assert.Throws<InvalidAccountAmountException>(() => account.Credit(amount));
        var debitException = Assert.Throws<InvalidAccountAmountException>(() => account.Debit(amount));

        Assert.Equal(DomainErrorCodes.Account.AmountNotPositive, creditException.Code);
        Assert.Equal("amountInMinorUnits", creditException.ParameterName);
        Assert.Equal(DomainErrorCodes.Account.AmountNotPositive, debitException.Code);
    }

    private static Account CreateAccount()
    {
        var owner = new Person("Test", "Owner", $"{Guid.NewGuid()}@example.com", "0400000000");
        var product = new AccountProduct("AUD-ACCOUNT", "AUD account", Aud);
        return new Account(owner, product);
    }
}
