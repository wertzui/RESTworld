using HAL.AspNetCore.Forms.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.SqlServer.Query;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;
using RESTworld.AspNetCore.Authorization;
using RESTworld.AspNetCore.DependencyInjection;
using RESTworld.AspNetCore.Forms;
using RESTworld.AspNetCore.Health;
using RESTworld.AspNetCore.HostedServices;
using RESTworld.Business.Authorization.Abstractions;
using RESTworld.Business.Services.Abstractions;
using RESTworld.EntityFrameworkCore;
using RESTworld.EntityFrameworkCore.Models;
using System;
using System.Linq;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Contains extension methods for <see cref="IServiceCollection"/>.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds a custom service with basic authorization, using a custom <typeparamref
    /// name="TService"/> and the <typeparamref name="TAuthorizationhandler"/>. Note that you
    /// need to write the custom controller which will call your service yourself and put it
    /// into the /Controllers folder of your application so it gets automatically recognized.
    /// </summary>
    /// <typeparam name="TRequest">The type of the request.</typeparam>
    /// <typeparam name="TResponse">The type of the response.</typeparam>
    /// <typeparam name="TService">
    /// The type of the custom <see cref="ICrudServiceBase{TEntity, TCreateDto, TQueryDto, TGetListDto, TGetFullDto, TUpdateDto}"/> implementation.
    /// </typeparam>
    /// <typeparam name="TAuthorizationhandler">
    /// The type of the <see cref="ICrudAuthorizationHandler{TEntity, TCreateDto, TQueryDto, TGetListDto, TGetFullDto, TUpdateDto}"/>.
    /// </typeparam>
    /// <param name="services">The <see cref="IServiceCollection"/> to add services to.</param>
    /// <param name="configuration">
    /// The <see cref="IConfiguration"/> instance which holds the RESTWorld configuration.
    /// </param>
    /// <returns>A reference to this instance after the operation has completed.</returns>
    public static IServiceCollection AddCustomServiceAndAuthorization<TRequest, TResponse, TService, TAuthorizationhandler>(this IServiceCollection services, IConfiguration configuration)
        where TService : class
        where TAuthorizationhandler : class, IBasicAuthorizationHandler<TRequest, TResponse>
    {
        services.AddScoped<TService>();
        services.AddBasicAuthorizationHandler<TAuthorizationhandler, TRequest, TResponse>(configuration);

        return services;
    }

    /// <summary>
    /// Adds a custom service with basic authorization, using a custom <typeparamref
    /// name="TService"/> and the <typeparamref name="TAuthorizationhandler"/>. Note that you
    /// need to write the custom controller which will call your service yourself and put it
    /// into the /Controllers folder of your application so it gets automatically recognized.
    /// </summary>
    /// <typeparam name="TEntity">The type of the entity.</typeparam>
    /// <typeparam name="TRequest">The type of the request.</typeparam>
    /// <typeparam name="TResponse">The type of the response.</typeparam>
    /// <typeparam name="TService">
    /// The type of the custom <see cref="ICrudServiceBase{TEntity, TCreateDto, TQueryDto, TGetListDto, TGetFullDto, TUpdateDto}"/> implementation.
    /// </typeparam>
    /// <typeparam name="TAuthorizationhandler">
    /// The type of the <see cref="ICrudAuthorizationHandler{TEntity, TCreateDto, TQueryDto, TGetListDto, TGetFullDto, TUpdateDto}"/>.
    /// </typeparam>
    /// <param name="services">The <see cref="IServiceCollection"/> to add services to.</param>
    /// <param name="configuration">
    /// The <see cref="IConfiguration"/> instance which holds the RESTWorld configuration.
    /// </param>
    /// <returns>A reference to this instance after the operation has completed.</returns>
    public static IServiceCollection AddCustomServiceAndAuthorization<TEntity, TRequest, TResponse, TService, TAuthorizationhandler>(this IServiceCollection services, IConfiguration configuration)
        where TEntity : ConcurrentEntityBase
        where TService : class
        where TAuthorizationhandler : class, IBasicAuthorizationHandler<TEntity, TRequest, TResponse>
    {
        services.AddScoped<TService>();
        services.AddBasicAuthorizationHandler<TAuthorizationhandler, TEntity, TRequest, TResponse>(configuration);

        return services;
    }

    /// <summary>
    /// Adds a pooled <see cref="IDbContextFactory{TContext}"/> to the service collection. The
    /// connection string comes from the configuration section "ConnectionStrings" with the name
    /// of the context type. The database provider is selected with the configuration value
    /// "RESTworld:DatabaseProvider" (<see cref="DatabaseProvider.SqlServer"/> or <see cref="DatabaseProvider.PostgreSql"/>, defaults to SQL Server).
    /// </summary>
    /// <typeparam name="TContext">The type of the <see cref="DbContext"/>.</typeparam>
    /// <param name="services">The <see cref="IServiceCollection"/> to add services to.</param>
    /// <param name="configuration">
    /// The <see cref="IConfiguration"/> instance which holds the RESTWorld configuration.
    /// </param>
    /// <param name="optionsAction">An optional custom configuration. Is none is supplied, these are applied by default: <see cref="SqlServerDbContextOptionsExtensions.UseSqlServer(DbContextOptionsBuilder, Action{SqlServerDbContextOptionsBuilder}?)"/> or <see cref="NpgsqlDbContextOptionsBuilderExtensions.UseNpgsql(DbContextOptionsBuilder, Action{NpgsqlDbContextOptionsBuilder}?)"/> depending on the configured provider, <see cref="DbContextOptionsBuilder.EnableDetailedErrors(bool)"/>, <see cref="DbContextOptionsBuilder.EnableServiceProviderCaching(bool)"/></param>
    /// <param name="sqlServerOptionsAction">An optional custom configuration for the SQL server connection. If none is supplied, <see cref="SqlServerDbContextOptionsBuilder.EnableRetryOnFailure()"/> is added as default. If an <paramref name="optionsAction"/> is provided, that this is not called by default. Only used when the provider is <see cref="DatabaseProvider.SqlServer"/>.</param>
    /// <param name="npgsqlOptionsAction">An optional custom configuration for the PostgreSQL connection (for example to set the migrations assembly). If none is supplied, <see cref="NpgsqlDbContextOptionsBuilder.EnableRetryOnFailure()"/> is added as default. If an <paramref name="optionsAction"/> is provided, that this is not called by default. Only used when the provider is <see cref="DatabaseProvider.PostgreSql"/>.</param>
    /// <returns>A reference to this instance after the operation has completed.</returns>
    public static IServiceCollection AddDbContextFactoryWithDefaults<TContext>(
        this IServiceCollection services,
        IConfiguration configuration,
        Action<DbContextOptionsBuilder>? optionsAction = null,
        Action<SqlServerDbContextOptionsBuilder>? sqlServerOptionsAction = null,
        Action<NpgsqlDbContextOptionsBuilder>? npgsqlOptionsAction = null)
                where TContext : DbContext
    {
        ArgumentNullException.ThrowIfNull(services);

        ArgumentNullException.ThrowIfNull(configuration);

        sqlServerOptionsAction ??= optionsBuilder => optionsBuilder.EnableRetryOnFailure();
        npgsqlOptionsAction ??= optionsBuilder => optionsBuilder.EnableRetryOnFailure();

        var contextType = typeof(TContext);
        var contextName = contextType.Name;

        var provider = configuration.GetValue<DatabaseProvider>($"{nameof(RESTworld)}:{nameof(RestWorldOptions.DatabaseProvider)}");
        var connectionString = configuration.GetConnectionString(contextName);

        optionsAction ??= builder =>
        {
            if (provider == DatabaseProvider.PostgreSql)
            {
                builder.UseNpgsql(connectionString, npgsqlOptionsAction);
            }
            else
            {
                builder
                    .UseSqlServer(connectionString, sqlServerOptionsAction)
                    .ReplaceService<INavigationExpansionExtensibilityHelper, AllowAllTemporalSqlServerNavigationExpansionExtensibilityHelper>();
            }

            builder
                .EnableDetailedErrors()
                .EnableSensitiveDataLogging();
        };

        services.AddPooledDbContextFactory<TContext>(optionsAction);

        // Add health checks only if they do not already exist.
        // Fixes https://github.com/wertzui/RESTworld/issues/1
        var healthChecksBuilder = services.AddHealthChecks();
        var healthChecksServices = healthChecksBuilder.Services;
        healthChecksServices.Configure<HealthCheckServiceOptions>(o =>
        {
            var migrationCheckName = contextName + "Migration";
            var connectionCheckname = contextName + "Connection";

            if (!o.Registrations.Any(r => r.Name == migrationCheckName))
            {
                o.Registrations.Add(new HealthCheckRegistration(migrationCheckName, ActivatorUtilities.GetServiceOrCreateInstance<DbContextFactoryMigrationHealthCheck<TContext>>, null, ["startup"]));
            }

            if (!o.Registrations.Any(r => r.Name == connectionCheckname))
            {
                o.Registrations.Add(new HealthCheckRegistration(connectionCheckname, ActivatorUtilities.GetServiceOrCreateInstance<DbContextFactoryConnectionHealthCheck<TContext>>, null, ["ready"]));
            }
        });

        return services;
    }

    /// <summary>
    /// Adds a factory to generate foreign keys to the CRUD controller endpoint of the given
    /// List DTO.
    /// </summary>
    /// <typeparam name="TListDto">The type of the List DTO.</typeparam>
    /// <param name="services">The <see cref="IServiceCollection"/> to add services to.</param>
    /// <returns>A reference to this instance after the operation has completed.</returns>
    public static IServiceCollection AddForeignKeyForFormTo<TListDto>(this IServiceCollection services)
        => services.AddSingleton<IForeignKeyLinkFactory, CrudForeignKeyLinkFactory<TListDto>>();

    /// <summary>
    /// Adds and <see cref="IUserAccessor"/> to the services which can be used to retrieve the
    /// current user from the HttpContext.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to add services to.</param>
    /// <returns>A reference to this instance after the operation has completed.</returns>
    public static IServiceCollection AddUserAccessor(this IServiceCollection services) => services.AddSingleton<IUserAccessor, UserAccessor>();

    /// <summary>
    /// Adds the database to the list of databases to migrate to the latest version during startup.
    /// </summary>
    /// <typeparam name="TDbContext">The type of the database context.</typeparam>
    /// <param name="services">The services.</param>
    public static void MigrateDatabaseDuringStartup<TDbContext>(this IServiceCollection services)
        where TDbContext : DbContext
    {
        services.AddHostedService<DatabaseMigrationHostedService<TDbContext>>();
    }
}