using System;

namespace Domain.Exceptions;

public sealed class AccountProductUnavailableException()
    : DomainException(
        DomainErrorCodes.Account.ProductUnavailable,
        "The account product is not currently available.");

public sealed class AccountBalanceNotZeroException()
    : DomainException(
        DomainErrorCodes.Account.BalanceNotZero,
        "An account must have a zero balance before it can be closed.");

public sealed class InsufficientFundsException(string? accountRole = null)
    : DomainException(
        DomainErrorCodes.Account.InsufficientFunds,
        accountRole is null
            ? "The account has insufficient funds."
            : $"The {accountRole} account has insufficient funds.");

public sealed class InvalidAccountAmountException(string parameterName)
    : DomainValidationException(
        DomainErrorCodes.Account.AmountNotPositive,
        "Amount must be greater than zero.",
        parameterName);

public sealed class AccountNotActiveException(string? accountRole = null)
    : DomainException(
        DomainErrorCodes.Account.NotActive,
        accountRole is null
            ? "The account must be active."
            : $"The {accountRole} account must be active.");

public sealed class ClosedAccountStatusChangeException()
    : DomainException(
        DomainErrorCodes.Account.Closed,
        "A closed account cannot change status.");

public sealed class AccountBalanceLimitExceededException(Exception innerException)
    : DomainException(
        DomainErrorCodes.Account.BalanceLimitExceeded,
        "The account balance exceeds the supported limit.",
        innerException);
