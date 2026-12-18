# RESTworld Templates

A `dotnet new` / Visual Studio template which creates a [RESTworld](https://github.com/wertzui/RESTworld) solution with one complete example (`TodoItem`): entity, migration, DTOs, Mapperly mapper, pipeline registration, tests and an Angular page. Comments in the generated code guide you through adding your own endpoints.

## Install

```powershell
dotnet new install RESTworld.Templates
```

From a clone of this repository:

```powershell
dotnet new install .\src\Template\content
```

Visual Studio picks up templates installed with `dotnet new install` automatically (restart it once). The template then appears as **RESTworld Solution** in *Create a new project*.

## Use

```powershell
dotnet new restworld -n MyShop
```

| Option | Default | Description |
|---|---|---|
| `--database <SqlServer\|PostgreSql>` (`-db`) | `SqlServer` | Database provider. Selects the initial migration, the connection string and the database resource of the AppHost. PostgreSQL 18 or later is required. |
| `--frontend <true\|false>` | `true` | Adds the ASP.NET Core SPA host (`MyShop.Client`) and the Angular application (`MyShop.Client.Angular`). |
| `--aspire <true\|false>` | `true` | Adds an Aspire AppHost which starts the database, API and frontend. |

The solution always contains `MyShop` (API), `MyShop.Business`, `MyShop.Common`, `MyShop.Data` and `MyShop.Tests`.

Start it with `dotnet run --project MyShop.Aspire.AppHost` (needs Docker for the database container), or run `MyShop` directly after you have adjusted `ConnectionStrings:AppDatabase` in its `appsettings.json`.

## Maintaining the template

- The template lives in [`content`](content). It is a normal solution named `MyRestWorldApp`; the name is replaced by the name given to `dotnet new`. Tokens like `RESTWORLD_API_PORT` are replaced by generated values, see [`content/.template.config/template.json`](content/.template.config/template.json).
- The package versions are in `content/Directory.Packages.props`. Update them together with the RESTworld versions you release.
- The initial migrations in `MyRestWorldApp.Data/Migrations.SqlServer` and `Migrations.PostgreSql` are pre-generated. Regenerate them whenever `TodoItem` or `RESTworld.EntityFrameworkCore` changes the model (see [`Update-Migrations.ps1`](Update-Migrations.ps1)).
- The package is part of `src\RESTworld\RESTworld.slnx` with `GeneratePackageOnBuild`, so the CI builds it and publishes it to nuget.org together with the other packages. Increase `VersionPrefix` in `RESTworld.Templates.csproj` with every change of the content.
- Pack manually with `dotnet pack src\Template\RESTworld.Templates.csproj`.
