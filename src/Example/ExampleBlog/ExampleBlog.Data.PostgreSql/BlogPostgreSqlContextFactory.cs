using ExampleBlog.Data;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;
using RESTworld.EntityFrameworkCore;

namespace ExampleBlog.Data.PostgreSql;

/// <summary>
/// Used by the EF Core tools to create PostgreSQL migrations. The migrations live in this assembly, because migrations are specific to a database provider.
/// </summary>
public class BlogPostgreSqlContextFactory : NpgsqlDesignTimeDbContextFactory<BlogDatabase>
{
    public const string MigrationsAssembly = "ExampleBlog.Data.PostgreSql";

    protected override void ConfigureNpgsql(NpgsqlDbContextOptionsBuilder options)
        => options.MigrationsAssembly(MigrationsAssembly);
}
