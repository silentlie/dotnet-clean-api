using System.Data;
using Application.Common.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public sealed class EfTransactionalExecutor(BankDbContext dbContext) : ITransactionalExecutor
{
    public async Task<T> ExecuteAsync<T>(
        Func<CancellationToken, Task<T>> operation,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(operation);

        if (dbContext.Database.CurrentTransaction is not null)
        {
            throw new InvalidOperationException("A database transaction is already active for this context.");
        }

        await using var dbTransaction = await dbContext.Database.BeginTransactionAsync(
            IsolationLevel.ReadCommitted,
            cancellationToken);

        try
        {
            var result = await operation(cancellationToken);

            await dbContext.SaveChangesAsync(cancellationToken);
            await dbTransaction.CommitAsync(cancellationToken);

            return result;
        }
        catch
        {
            await dbTransaction.RollbackAsync(CancellationToken.None);

            // A database rollback does not restore mutated tracked entities.
            // Clearing prevents the failed in-memory state from being reused.
            dbContext.ChangeTracker.Clear();
            throw;
        }
    }
}
