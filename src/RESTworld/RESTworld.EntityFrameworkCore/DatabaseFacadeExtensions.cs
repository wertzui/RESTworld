using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace RESTworld.EntityFrameworkCore;

/// <summary>
/// Extension methods for <see cref="DatabaseFacade"/>.
/// </summary>
public static class DatabaseFacadeExtensions
{
    /// <summary>
    /// Gets the command timeout in seconds which effectively disables the timeout during migrations.
    /// Npgsql cannot handle <see cref="int.MaxValue"/> seconds, but treats 0 as infinite.
    /// </summary>
    /// <param name="database">The database facade.</param>
    /// <returns>The command timeout in seconds.</returns>
    public static int GetMigrationCommandTimeout(this DatabaseFacade database)
        => database.IsNpgsql() ? 0 : int.MaxValue;
}