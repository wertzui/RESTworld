---
name: restworld-template
description: 'Create a new RESTworld solution from the official dotnet new template (RESTworld.Templates, short name restworld), also available in Visual Studio. Use when asked to start a new RESTworld project quickly with dotnet new, install or update the RESTworld template, choose the template options (--database SqlServer or PostgreSql, --frontend, --aspire), understand the generated solution (API, Business, Common, Data, Tests, Client, Client.Angular, Aspire.AppHost), remove the TodoItem example, add the first real endpoint to a generated solution, switch the database provider of a generated solution, or maintain the template itself in src/Template (template.json, ide.host.json, pre-generated migrations, Update-Migrations.ps1, packing).'
argument-hint: 'Give the solution name, the database (SqlServer or PostgreSql), and whether the Angular frontend and the Aspire AppHost are wanted. Or say that you maintain the template and what should change.'
---

# RESTworld: Start from the `dotnet new` Template

## When to Use
- Starting a new RESTworld solution. Prefer the template over [restworld-bootstrap-solution](../restworld-bootstrap-solution/SKILL.md), which builds the same layout by hand.
- Understanding or cleaning up a solution that was generated from the template
- Changing the template itself (repository maintainers)

After the solution exists, add your own resources with [restworld-add-entity-endpoint](../restworld-add-entity-endpoint/SKILL.md).

## Install and Create
```powershell
dotnet new install RESTworld.Templates                 # from NuGet
dotnet new install .\src\Template\content              # or from a clone of the RESTworld repository
dotnet new restworld -n MyShop                         # defaults: --database SqlServer --frontend true --aspire true
dotnet new restworld -n MyShop --database PostgreSql --frontend false --aspire false
```
Visual Studio lists the installed template as **RESTworld Solution** in *Create a new project* (restart it after installing). `dotnet new uninstall RESTworld.Templates` removes it.

| Option | Default | Effect |
|---|---|---|
| `--database` / `-db` `SqlServer` \| `PostgreSql` | `SqlServer` | Selects the pre-generated EF Core migration, the connection string, `RESTworld:DatabaseProvider`, the design-time factory and the database container in the AppHost. PostgreSQL needs version 18 or later. |
| `--frontend` `true` \| `false` | `true` | Includes `MyShop.Client` (SPA host) and `MyShop.Client.Angular`. |
| `--aspire` `true` \| `false` | `true` | Includes `MyShop.Aspire.AppHost`. |

Boolean options need a value to switch them off: `--frontend false`.

## What Is Generated (`MyShop` = the name you gave)
| Project | Contents |
|---|---|
| `MyShop` | API host: `Program.cs` (with guiding comments), `appsettings.json`, launch settings with a random port |
| `MyShop.Business` | `Mapping/TodoItemMapper.cs` (Mapperly) |
| `MyShop.Common` | `Dtos/TodoItemDtos.cs` (Create, Update, GetFull, GetList, Query DTO) |
| `MyShop.Data` | `AppDatabase` (`DbContextBase`), `AppDatabaseFactory` (design-time), `Models/TodoItem.cs`, `Migrations/` for the chosen provider only |
| `MyShop.Tests` | MSTest + `RESTworld.Testing` tests for the `TodoItem` service and mapper |
| `MyShop.Client` *(frontend)* | SPA host (`AddRestWorldWithSpaFrontend`), `ApiUrls` in `appsettings.json` |
| `MyShop.Client.Angular` *(frontend)* | Angular 22 app with Signal Forms views (`rw-signal-list`, `rw-signal-edit`), routes and menu in `src/app/app.routes.ts` |
| `MyShop.Aspire.AppHost` *(aspire)* | Database container (SQL Server or PostgreSQL 18), API, frontend host, Angular dev server |

Also at the root: `Directory.Packages.props` (central package versions), `Directory.Build.props` (`Nullable`, `ImplicitUsings`, analyzers), `.gitignore`.

Names to know:
- The connection string key and the AppHost database resource are `AppDatabase` (the `DbContext` class name). Keep them equal if you rename the context.
- The API resource name in the AppHost (`MyShop` with dots replaced by `-`) must equal the `Name` in `MyShop.Client/appsettings.json` `ApiUrls` and the `apiName` in the Angular routes. RESTworld's Aspire service discovery resolves the API URL by that name.
- The link relation prefix (`Curie`) is `app`, so the example list is `app:TodoItem`.

## Run
```powershell
dotnet run --project MyShop.Aspire.AppHost    # needs Docker for the database container
```
Without Aspire: set `ConnectionStrings:AppDatabase` in `MyShop/appsettings.json`, then `dotnet run --project MyShop` and open `/swagger`. The API applies the migration at startup (`MigrateDatabaseDuringStartup`). To use LocalDB with Aspire, swap in the commented `AddConnectionString("AppDatabase")` line of `AppHost.cs`.

## First Steps After Generating
1. Read the comments in `Program.cs`, `TodoItem.cs`, `AppDatabase.cs`, `TodoItemDtos.cs`, `TodoItemMapper.cs` and `app.routes.ts`. They describe the five steps of adding an endpoint (entity, DTOs, mapper, registration, frontend menu entry).
2. Add your first real entity by copying the `TodoItem` files, then follow [restworld-add-entity-endpoint](../restworld-add-entity-endpoint/SKILL.md). Add the migration with `dotnet ef migrations add <Name> --project MyShop.Data` (install `dotnet-ef` once).
3. Remove the example when you no longer need it: `Models/TodoItem.cs`, the `DbSet`, `TodoItemDtos.cs`, `TodoItemMapper.cs`, the two registration lines in `Program.cs`, `TodoItemTests.cs`, the menu entry, and the migrations (delete `Migrations/` and create a new `Initial` migration).
4. Before production set `RESTworld:DisableAuthorization` to `false` and add authentication and [authorization handlers](../restworld-authorization-handler/SKILL.md).

## Switching the Database Later
The generated solution contains migrations for one provider only, and migrations cannot be shared between providers. To switch: change `RESTworld:DatabaseProvider` and the connection string, change the base class of `AppDatabaseFactory` (`SqlServerDesignTimeDbContextFactory<>` or `NpgsqlDesignTimeDbContextFactory<>`), delete `Migrations/`, create a new `Initial` migration, and adapt the AppHost. Simpler: generate a new solution with the other `--database` and copy the pieces. See [Entities and Database](https://github.com/wertzui/RESTworld/blob/main/doc/entities-and-database.md#switching-between-sql-server-and-postgresql). Temporal tables and history endpoints are SQL Server only.

## Maintaining the Template (repository maintainers)
Location: `src/Template`. The project is part of `src/RESTworld/RESTworld.slnx` with `GeneratePackageOnBuild`, so CI packs and publishes it with the other packages; increase `VersionPrefix` in `RESTworld.Templates.csproj` with every change of `content/`.

| Path | Purpose |
|---|---|
| `src/Template/RESTworld.Templates.csproj` | Packs `content/` into the `RESTworld.Templates` NuGet package (`PackageType` Template). `dotnet pack src\Template\RESTworld.Templates.csproj` |
| `src/Template/content/` | A normal solution named `MyRestWorldApp`. The name is the `sourceName`, replaced by the name given to `dotnet new` |
| `content/.template.config/template.json` | Symbols (`Frontend`, `Aspire`, `Database`), generated ports/GUID, file exclusion per option, restore post action |
| `content/.template.config/dotnetcli.host.json` | CLI option names (`--database`/`-db`, `--frontend`, `--aspire`) |
| `content/.template.config/ide.host.json` | Visual Studio parameter UI and icon |
| `src/Template/Update-Migrations.ps1` | Regenerates the pre-generated migrations of both providers |

Rules:
- Conditional content uses `//#if (Database == "PostgreSql")` / `//#else` / `//#endif` in C# and JSON, and `<!--#if (Frontend)-->` / `<!--#endif-->` in XML (`.csproj`, `.slnx`). Files with such conditions contain both branches, so they are not valid in the template folder itself; always verify by generating.
- Placeholders replaced by `template.json` symbols: `RESTWORLD_DB_PROVIDER`, `RESTWORLD_SAFE_NAME` (C# identifier), `RESTWORLD_LOWER_NAME` (npm package and Angular project name), `RESTWORLD_RESOURCE_NAME` (AppHost resource name and `apiName`), `RESTWORLD_API_PORT`, `RESTWORLD_CLIENT_PORT`, `RESTWORLD_ASPIRE_*_PORT`, `00000000-0000-0000-0000-RESTWORLDAPP` (user secrets id).
- Migrations live in `MyRestWorldApp.Data/Migrations.SqlServer` and `Migrations.PostgreSql`. `template.json` excludes the folder of the other provider and renames the chosen one to `Migrations`. Run `Update-Migrations.ps1` whenever `TodoItem`, `AppDatabase` or `RESTworld.EntityFrameworkCore` change the model. Pass `-NuGetSource <folder>` while the required RESTworld packages are not yet on nuget.org.
- Package versions: `content/Directory.Packages.props` (NuGet) and `content/MyRestWorldApp.Client.Angular/package.json` (npm, includes `@wertzui/ngx-restworld-client`). Keep them aligned with `src/Directory.Packages.props` and the released RESTworld packages.
- The `content` folder is not built with the repository. To test a change, install it into a throw-away hive and build the result:

```powershell
dotnet new install .\src\Template\content --debug:custom-hive $env:TEMP\hive
dotnet new restworld -n Acme.Shop -o $env:TEMP\acme --debug:custom-hive $env:TEMP\hive
dotnet build $env:TEMP\acme\Acme.Shop.slnx; dotnet test $env:TEMP\acme\Acme.Shop.Tests
```
Test both `--database` values and `--frontend false --aspire false`.

## Verification Checklist
- [ ] `dotnet new restworld --help` lists `--database`, `--frontend`, `--aspire` with the defaults `SqlServer`, `true`, `true`
- [ ] The generated solution builds and `Tests` pass for every option combination
- [ ] The result contains exactly one `Migrations` folder, matching the selected provider
- [ ] `ApiUrls` name, AppHost API resource name and Angular `apiName` are identical
- [ ] No `RESTWORLD_` or `MyRestWorldApp` token is left in the generated files

## Related
[Getting Started](https://github.com/wertzui/RESTworld/blob/main/doc/getting-started.md) · [Entities and Database](https://github.com/wertzui/RESTworld/blob/main/doc/entities-and-database.md) · Skills: `restworld-bootstrap-solution`, `restworld-add-entity-endpoint`, `restworld-create-entity-and-dbcontext`, `restworld-angular-add-page`, `restworld-testing`
