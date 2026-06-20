using System.Diagnostics;
using Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace API.Errors;

public sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
        {
            return true;
        }

        var error = Map(exception);
        var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;

        Log(error, exception, traceId);

        await Results.Problem(
            statusCode: error.StatusCode,
            title: error.Title,
            detail: error.Detail,
            instance: httpContext.Request.Path,
            extensions: new Dictionary<string, object?>
            {
                ["code"] = error.Code,
                ["traceId"] = traceId
            }).ExecuteAsync(httpContext);

        return true;
    }

    private static ApiError Map(Exception exception) => exception switch
    {
        DomainValidationException validation => new(
            StatusCodes.Status400BadRequest,
            validation.Code,
            "Business validation failed",
            validation.Message),

        DomainException domain => new(
            StatusCodes.Status409Conflict,
            domain.Code,
            "Business rule rejected",
            domain.Message),

        KeyNotFoundException => new(
            StatusCodes.Status404NotFound,
            "resource.not_found",
            "Resource not found",
            "The requested resource was not found."),

        DbUpdateConcurrencyException => new(
            StatusCodes.Status409Conflict,
            "persistence.concurrency_conflict",
            "Concurrent update",
            "The resource changed while the request was being processed. Retry the operation."),

        ArgumentException argument => new(
            StatusCodes.Status400BadRequest,
            "request.invalid",
            "Invalid request",
            argument.Message),

        _ => new(
            StatusCodes.Status500InternalServerError,
            "server.error",
            "Unexpected error",
            "An unexpected error occurred.")
    };

    private void Log(ApiError error, Exception exception, string traceId)
    {
        if (error.StatusCode >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(
                exception,
                "Unhandled request failure. ErrorCode: {ErrorCode}; TraceId: {TraceId}",
                error.Code,
                traceId);
            return;
        }

        var logLevel = error.StatusCode == StatusCodes.Status409Conflict
            ? LogLevel.Warning
            : LogLevel.Information;

        logger.Log(
            logLevel,
            "Request rejected. StatusCode: {StatusCode}; ErrorCode: {ErrorCode}; TraceId: {TraceId}",
            error.StatusCode,
            error.Code,
            traceId);
    }

    private sealed record ApiError(
        int StatusCode,
        string Code,
        string Title,
        string Detail);
}
