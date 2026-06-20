namespace Application.Common.Persistence;

/// <summary>
/// Executes an application operation inside one persistence transaction.
/// The implementation owns saving, committing, rolling back, and cleanup.
/// </summary>
public interface ITransactionalExecutor
{
    Task<T> ExecuteAsync<T>(
        Func<CancellationToken, Task<T>> operation,
        CancellationToken cancellationToken = default);
}
