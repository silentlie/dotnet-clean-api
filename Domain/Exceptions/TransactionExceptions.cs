namespace Domain.Exceptions;

public sealed class InvalidTransactionAmountException(string parameterName)
    : DomainValidationException(
        DomainErrorCodes.Transaction.AmountNotPositive,
        "Transaction amount must be greater than zero.",
        parameterName);

public sealed class SameAccountTransferException(string parameterName)
    : DomainValidationException(
        DomainErrorCodes.Transaction.SameAccount,
        "Source and destination accounts must be different.",
        parameterName);

public sealed class TransactionCurrencyMismatchException()
    : DomainValidationException(
        DomainErrorCodes.Transaction.CurrencyMismatch,
        "Source and destination accounts must use the same currency.");
