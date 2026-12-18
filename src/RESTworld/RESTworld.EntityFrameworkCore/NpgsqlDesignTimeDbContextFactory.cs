using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;
using System;

namespace RESTworld.EntityFrameworkCore;

/// <summary>
/// A simple implementation for <see cref="IDesignTimeDbContextFactory{TContext}"/> for PostgreSQL backed DbContext instances.
/// Saves you from having to manually implement the interface over and over.
/// </summary>
/// <typeparam name="TDbContext"></typeparam>
public class NpgsqlDesignTimeDbContextFactory<TDbContext> : IDesignTimeDbContextFactory<TDbContext>
    where TDbContext : DbContext
{
    /// <inheritdoc/>
    public TDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<TDbContext>();
        optionsBuilder.UseNpgsql(ConfigureNpgsql);
        if (Activator.CreateInstance(typeof(TDbContext), optionsBuilder.Options) is not TDbContext context)
            throw new Exception($"Unable to create an instance of {typeof(TDbContext).Name}");

        return context;
    }

    /// <summary>
    /// Override this method to configure the Npgsql options for design time, for example to set the migrations assembly.
    /// </summary>
    /// <param name="options">The Npgsql options builder.</param>
    protected virtual void ConfigureNpgsql(NpgsqlDbContextOptionsBuilder options)
    {
    }
}
