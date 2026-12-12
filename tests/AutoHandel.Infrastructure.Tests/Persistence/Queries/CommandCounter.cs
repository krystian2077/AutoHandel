using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace AutoHandel.Infrastructure.Tests.Persistence.Queries;

/// <summary>Counts SQL commands that read data, so a list test can prove it sends one query (no N+1).</summary>
public sealed class CommandCounter : DbCommandInterceptor
{
    public int Count { get; private set; }

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
        DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result,
        CancellationToken cancellationToken = default)
    {
        Count++;
        return base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
    }
}
