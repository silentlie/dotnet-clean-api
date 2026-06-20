namespace Domain.Exceptions;

public sealed class InvalidCurrencyCodeException(string parameterName)
    : DomainValidationException(
        DomainErrorCodes.Currency.InvalidCode,
        "Currency code must contain exactly three letters.",
        parameterName);
