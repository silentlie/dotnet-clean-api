namespace Domain.Exceptions;

public sealed class InvalidProductAvailabilityWindowException(string parameterName)
    : DomainValidationException(
        DomainErrorCodes.AccountProduct.InvalidAvailabilityWindow,
        "Product availability start must not be after its end.",
        parameterName);
