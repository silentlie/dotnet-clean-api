using System;

namespace Domain.Exceptions;

/// <summary>
/// Base type for expected domain-rule failures that can be safely identified
/// outside the Domain layer by a stable error code.
/// </summary>
public abstract class DomainException(string code, string message, Exception? innerException = null) : Exception(message, innerException)
{
    public string Code { get; } = code;
}

/// <summary>
/// Base type for a domain failure caused by an invalid supplied value.
/// </summary>
public abstract class DomainValidationException(
    string code,
    string message,
    string? parameterName = null) : DomainException(code, message)
{

    public string? ParameterName { get; } = parameterName;
}
