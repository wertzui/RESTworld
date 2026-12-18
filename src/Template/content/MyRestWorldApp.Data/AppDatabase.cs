using Microsoft.EntityFrameworkCore;
using MyRestWorldApp.Data.Models;
using RESTworld.EntityFrameworkCore;

namespace MyRestWorldApp.Data;

// The Entity Framework Core DbContext of your application.
//
// Deriving from DbContextBase makes RESTworld fill the audit columns (CreatedAt, LastChangedBy, ...), apply the
// optimistic concurrency check on the Timestamp and, on PostgreSQL, apply the conventions that make PostgreSQL
// behave like SQL Server (xmin as Timestamp, UTC DateTimeOffset, case insensitive strings).
//
// The name of this class is also the name of the connection string in appsettings.json (ConnectionStrings:AppDatabase)
// and of the database resource in the Aspire AppHost.
//
// MIGRATIONS
// ----------
// The tables are created by EF Core migrations, which are applied automatically when the API starts
// (MigrateDatabaseDuringStartup in Program.cs). The template contains the initial migration for the database you chose.
// Whenever you add or change an entity, create a new migration from the solution folder:
//
//   dotnet tool install --global dotnet-ef          (once)
//   dotnet ef migrations add AddMyEntity --project MyRestWorldApp.Data
//
// The design-time factory (AppDatabaseFactory) is used by this command, so you do not need to start the API.
// Always review the generated migration. A renamed property is generated as "drop column + add column" which loses data.
//
// See https://github.com/wertzui/RESTworld/blob/main/doc/entities-and-database.md
public class AppDatabase : DbContextBase
{
    public AppDatabase(DbContextOptions<AppDatabase> options)
        : base(options)
    {
    }

    // Add one DbSet per entity.
    public DbSet<TodoItem> TodoItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Use the model builder for everything that cannot be expressed with attributes, for example:
        //
        // Seed data (HasData does not go through SaveChanges, so you have to set Id and the audit columns yourself):
        //   modelBuilder.Entity<TodoItem>().HasData(new TodoItem { Id = 1, Title = "First", CreatedAt = ..., CreatedBy = "me", LastChangedAt = ..., LastChangedBy = "me" });
        //
        // Unique indexes:
        //   modelBuilder.Entity<TodoItem>().HasIndex(t => t.Title).IsUnique();
        //
        // History of every change (SQL Server only, enables the "history" endpoint when the entity is marked with [HasHistory]):
        //   if (Database.IsSqlServer())
        //       modelBuilder.Entity<TodoItem>().ToTable(b => b.IsTemporal());
    }
}
