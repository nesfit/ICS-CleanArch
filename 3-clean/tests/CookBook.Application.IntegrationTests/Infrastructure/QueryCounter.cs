using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CookBook.Application.IntegrationTests.Infrastructure;

/// <summary>
/// Counts the queries sent to the database, so that a test can find a query in a loop.
/// </summary>
public sealed class QueryCounter : DbCommandInterceptor
{
    public int Count { get; private set; }

    public void Reset() => Count = 0;

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<DbDataReader> result,
        CancellationToken cancellationToken = default)
    {
        Count++;
        return base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
    }
}
