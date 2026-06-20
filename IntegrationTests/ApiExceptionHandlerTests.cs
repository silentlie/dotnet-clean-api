using System.Text.Json;
using API.Errors;
using Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace IntegrationTests;

public class ApiExceptionHandlerTests
{
    [Fact]
    public async Task Domain_validation_returns_bad_request_with_domain_code()
    {
        var response = await HandleAsync(
            new InvalidTransactionAmountException("amountInMinorUnits"));

        Assert.Equal(StatusCodes.Status400BadRequest, response.StatusCode);
        Assert.Equal(DomainErrorCodes.Transaction.AmountNotPositive, response.Code);
    }

    [Fact]
    public async Task Domain_conflict_returns_conflict_with_domain_code()
    {
        var response = await HandleAsync(new InsufficientFundsException("source"));

        Assert.Equal(StatusCodes.Status409Conflict, response.StatusCode);
        Assert.Equal(DomainErrorCodes.Account.InsufficientFunds, response.Code);
    }

    [Fact]
    public async Task Persistence_concurrency_returns_retryable_conflict()
    {
        var response = await HandleAsync(new DbUpdateConcurrencyException());

        Assert.Equal(StatusCodes.Status409Conflict, response.StatusCode);
        Assert.Equal("persistence.concurrency_conflict", response.Code);
    }

    [Fact]
    public async Task Unexpected_exception_returns_generic_server_error()
    {
        var response = await HandleAsync(new InvalidOperationException("Sensitive detail"));

        Assert.Equal(StatusCodes.Status500InternalServerError, response.StatusCode);
        Assert.Equal("server.error", response.Code);
        Assert.Equal("An unexpected error occurred.", response.Detail);
    }

    private static async Task<ErrorResponse> HandleAsync(Exception exception)
    {
        var services = new ServiceCollection()
            .AddLogging()
            .AddProblemDetails()
            .BuildServiceProvider();

        using (services)
        await using (var responseBody = new MemoryStream())
        {
            var context = new DefaultHttpContext
            {
                RequestServices = services,
                TraceIdentifier = "test-trace"
            };
            context.Request.Path = "/test";
            context.Response.Body = responseBody;

            var handler = new ApiExceptionHandler(NullLogger<ApiExceptionHandler>.Instance);
            var handled = await handler.TryHandleAsync(context, exception, CancellationToken.None);

            Assert.True(handled);

            responseBody.Position = 0;
            using var document = await JsonDocument.ParseAsync(responseBody);
            var root = document.RootElement;

            return new ErrorResponse(
                context.Response.StatusCode,
                root.GetProperty("code").GetString()!,
                root.GetProperty("detail").GetString()!);
        }
    }

    private sealed record ErrorResponse(int StatusCode, string Code, string Detail);
}
