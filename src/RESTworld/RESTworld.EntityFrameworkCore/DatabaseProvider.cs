namespace RESTworld.EntityFrameworkCore;

/// <summary>
/// The database providers that are supported by RESTworld out of the box.
/// </summary>
public enum DatabaseProvider
{
    /// <summary>
    /// Microsoft SQL Server. This is the default.
    /// </summary>
    SqlServer,

    /// <summary>
    /// PostgreSQL using the Npgsql provider.
    /// </summary>
    PostgreSql
}
