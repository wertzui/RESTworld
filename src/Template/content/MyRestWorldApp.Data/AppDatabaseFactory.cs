using RESTworld.EntityFrameworkCore;

namespace MyRestWorldApp.Data;

/// <summary>
/// Used by the EF Core tools (<c>dotnet ef migrations add ...</c>) to create the context without starting the API.
/// </summary>
//#if (Database == "PostgreSql")
public class AppDatabaseFactory : NpgsqlDesignTimeDbContextFactory<AppDatabase>
//#else
public class AppDatabaseFactory : SqlServerDesignTimeDbContextFactory<AppDatabase>
//#endif
{
}
