using Projects;

// The Aspire AppHost starts everything you need for local development with one click:
// the database, the API and (if included) the frontend host and the Angular development server.
// Aspire injects the connection string and the URLs, so no ports have to be configured by hand.
// Open the Aspire dashboard to see all resources, their logs and traces.

var builder = DistributedApplication.CreateBuilder(args);

//#if (Database == "PostgreSql")
// A PostgreSQL database in a container. The collation which makes strings case insensitive (like on SQL Server)
// requires PostgreSQL 18 or later, so the image tag is set explicitly.
// To keep your data between runs, add .WithDataVolume() (check the data directory of the PostgreSQL image you use).
var database = builder.AddPostgres("postgres")
    .WithImageTag("18")
    .AddDatabase("AppDatabase");

// Instead of a container you can use any PostgreSQL server. The connection string is read from the
// ConnectionStrings section of the appsettings.json of this project, user secrets or an environment variable.
//var database = builder.AddConnectionString("AppDatabase");
//#else
// A SQL Server database in a container.
// To keep your data between runs, add .WithDataVolume().
var database = builder.AddSqlServer("sql")
    .AddDatabase("AppDatabase");

// Instead of a container you can use the LocalDB of Visual Studio (or any other SQL Server). The connection string
// is read from the ConnectionStrings section of the appsettings.json of this project, user secrets or an environment variable.
//var database = builder.AddConnectionString("AppDatabase");
//#endif

// The API.
var api = builder.AddProject<RESTWORLD_SAFE_NAME>("RESTWORLD_RESOURCE_NAME")
    // Injects the environment variable ConnectionStrings__AppDatabase, which is the name of the DbContext class.
    .WithReference(database)
    .WaitFor(database)
    // Every RESTworld project exposes the health checks /health/startup, /health/live and /health/ready.
    .WithKubernetesHealthProbes()
    // Adds links to HAL-Explorer and Swagger to the dashboard.
    .WithUrls(context =>
    {
        if (!context.Resource.TryGetEndpoints(out var endpoints))
            return;

        foreach (var endpoint in endpoints)
        {
            var uri = endpoint.AllocatedEndpoint?.UriString;
            if (uri is null)
                continue;

            context.Urls.Add(new ResourceUrlAnnotation { Url = $"https://hal-explorer.com/#uri={uri}", DisplayText = $"HAL-Explorer ({endpoint.Name})" });
            context.Urls.Add(new ResourceUrlAnnotation { Url = $"{uri}/swagger", DisplayText = $"Swagger ({endpoint.Name})" });
        }
    });
//#if (Frontend)

// The ASP.NET Core host of the frontend. It serves the compiled Angular application and the /settings endpoint.
var frontend = builder.AddProject<RESTWORLD_SAFE_NAME_Client>("RESTWORLD_RESOURCE_NAME-Client")
    // Injects services__RESTWORLD_RESOURCE_NAME__https__0. The SettingsController of RESTworld.Client.AspNetCore uses it
    // to replace the API URLs for the Angular application.
    .WithReference(api)
    .WithKubernetesHealthProbes()
    .WithIconName("TabDesktop");

// The Angular development server (runs "npm start", see package.json of the Angular project).
builder.AddJavaScriptApp("RESTWORLD_RESOURCE_NAME-Client-Angular", "../MyRestWorldApp.Client.Angular")
    // Use .WithNpm(installCommand: "ci") once you have a package-lock.json, it is faster and installs the exact versions.
    .WithNpm()
    .WithRunScript("start")
    // Injects services__RESTWORLD_RESOURCE_NAME-Client__https__0, which proxy.conf.js uses to forward /settings.
    .WithReference(frontend)
    .WithParentRelationship(frontend)
    // The port of the Angular development server. It is referenced as PORT in the package.json.
    .WithHttpsEndpoint(env: "PORT")
    .WithHttpHealthCheck()
    .WithUrlForEndpoint("https", r => r.DisplayText = "Angular Frontend");
//#endif

var app = builder.Build();

await app.RunAsync();
