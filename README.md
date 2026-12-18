<h1 align="center">
  <img src="logo/RESTworld.svg" alt="RESTworld logo" width="96" /><br />
  RESTworld
</h1>

<p align="center">
  <b>Your entities and DTOs go in. A self-describing API and its UI come out.</b><br />
  A request pipeline for ASP.NET Core and EF Core: HAL, HAL-FORMS, OData and an Angular client that renders itself.
</p>

<p align="center">
  <a href="https://wertzui.github.io/RESTworld/"><b>Project page</b></a> ·
  <a href="doc/getting-started.md">Getting started</a> ·
  <a href="doc/index.md">Documentation</a> ·
  <a href="src/Example/ExampleBlog">Example</a>
</p>

<p align="center">
  <img src="docs/assets/ui-list.png" alt="Angular client (Signal Forms) rendering a RESTworld list endpoint" width="760" />
</p>
[![License: Unlicense](https://img.shields.io/badge/License-Unlicense-blue.svg)
](LICENSE)

[![NuGet Version](https://img.shields.io/nuget/v/RESTworld.AspNetCore?logo=dotnet&label=RESTworld.AspNetCore)](https://www.nuget.org/packages/RESTworld.AspNetCore/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/RESTworld.AspNetCore?logo=&label=)](https://www.nuget.org/packages/RESTworld.AspNetCore/)

[![NuGet Version](https://img.shields.io/nuget/v/RESTworld.Business?logo=dotnet&label=RESTworld.Business)](https://www.nuget.org/packages/RESTworld.Business/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/RESTworld.Business?label=)](https://www.nuget.org/packages/RESTworld.Business/)

[![NuGet Version](https://img.shields.io/nuget/v/RESTworld.Client.AspNetCore?logo=dotnet&label=RESTworld.Client.AspNetCore)](https://www.nuget.org/packages/RESTworld.Client.AspNetCore/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/RESTworld.Client.AspNetCore?label=)](https://www.nuget.org/packages/RESTworld.Client.AspNetCore/)

[![NuGet Version](https://img.shields.io/nuget/v/RESTworld.Client.Net?logo=dotnet&label=RESTworld.Client.Net)](https://www.nuget.org/packages/RESTworld.Client.Net/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/RESTworld.Client.Net?label=)](https://www.nuget.org/packages/RESTworld.Client.Net/)

[![NuGet Version](https://img.shields.io/nuget/v/RESTworld.Common?logo=dotnet&label=RESTworld.Common)](https://www.nuget.org/packages/RESTworld.Common/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/RESTworld.Common?label=)](https://www.nuget.org/packages/RESTworld.Common/)

[![NuGet Version](https://img.shields.io/nuget/v/RESTworld.EntityFrameworkCore?logo=dotnet&label=RESTworld.EntityFrameworkCore)](https://www.nuget.org/packages/RESTworld.EntityFrameworkCore/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/RESTworld.EntityFrameworkCore?label=)](https://www.nuget.org/packages/RESTworld.EntityFrameworkCore/)

[![NuGet Version](https://img.shields.io/nuget/v/RESTworld.Testing?logo=dotnet&label=RESTworld.Testing)](https://www.nuget.org/packages/RESTworld.Testing/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/RESTworld.Testing?label=)](https://www.nuget.org/packages/RESTworld.Testing/)

[![NPM Version](https://img.shields.io/npm/v/%40wertzui%2Fngx-restworld-client?logo=angular&label=%40wertzui%2Fngx-restworld-client)](https://www.npmjs.com/package/@wertzui/ngx-restworld-client)
[![NPM Downloads](https://img.shields.io/npm/d18m/%40wertzui%2Fngx-restworld-client?label=)](https://www.npmjs.com/package/@wertzui/ngx-restworld-client)

## Overview

RESTworld does not generate code into your project. It provides **generic controllers and services that become endpoints once registered with an entity and its DTOs**. OData query parsing, paging, optimistic concurrency, authorization hooks, HAL links and HAL-FORMS templates are part of the pipeline. You provide the entity, the DTOs and a Mapperly mapper.

```csharp
var builder = WebApplication.CreateBuilder(args);
var rw = builder.AddRestWorld();

rw.AddDbContextFactoryWithDefaults<BlogDatabase>();

// entity + DTOs + mapper = a complete CRUD resource
rw.AddCrudPipeline<BlogDatabase, Blog, BlogCreateDto, BlogQueryDto, BlogGetListDto, BlogGetFullDto, BlogUpdateDto>();
rw.AddCrudMapper<Blog, BlogCreateDto, BlogQueryDto, BlogGetListDto, BlogGetFullDto, BlogUpdateDto, BlogMapper>();

var app = builder.Build();
app.UseRestWorld();
await app.RunAsync();
```

That gives you `GET/POST/PUT/PATCH/DELETE`, `/new`, `$filter`/`$orderby`/`$top`/`$skip`, a HAL home resource, HAL-FORMS templates generated from your DTO annotations, optional `text/csv` output on list and history endpoints, and - with the Angular client - list and edit pages that need no model code.

## The pipeline

Every request travels the same ten stages: routing, controller selection (with media-type versioning), OData parsing, business service, **authorization (pre)**, EF Core data access, **mapping**, **authorization (post)**, HAL building and serialization. Four of them are extension points. Use a `ReadPipeline` or `CrudPipeline`; add a custom service for business logic and a custom controller for endpoints that do not fit CRUD. See [Pipeline Overview](doc/pipeline-overview.md) and [Choosing a Pipeline](doc/choosing_a_pipeline.md).

## Key capabilities

- **Hypermedia by default:** HAL, HAL-FORMS, curies, paging links and templated links.
- **OData that stays in the database:** a two-stage `TQueryDto` mapping lets filters and sorts run as SQL ([DTO types](doc/dto-types.md)).
- **Mapperly mapping**, resource-based **authorization**, **validation** and media-type **API versioning** baked into the request flow.
- **SQL Server and PostgreSQL** with the same entities and DTOs; switch with `RESTworld:DatabaseProvider` ([Entities and Database](doc/entities-and-database.md#switching-between-sql-server-and-postgresql)).
- **Optimistic concurrency** (rowversion / `xmin`, `If-Match`, `409`), **history** via temporal tables, **JSON Patch** batches, **CSV** output via `Accept: text/csv`, **caching** ([API extras](doc/api-extras.md)).
- **Operations:** OpenTelemetry, health endpoints for startup/live/ready, Swagger per version, optional MCP server and Aspire integration.
- **Angular client** (`@wertzui/ngx-restworld-client`) on PrimeNG with Signal Forms components (the Reactive Forms components are legacy but still supported), and a typed **.NET client** (`RESTworld.Client.Net`). Both discover your APIs through `appsettings.json` and start at each API's home endpoint.
- An [AI agent plugin](#ai-agent-plugin) with skills that help your coding agent build on RESTworld.

## Getting started

1. Follow the [Getting Started](doc/getting-started.md) guide to scaffold your solution and wire up RESTworld services.
2. Configure runtime behavior with [Configuration](doc/configuration.md), and review [Pipeline Overview](doc/pipeline-overview.md) to choose the right pipeline.
3. Secure your endpoints using [Authorization](doc/authorization.md) and fine-tune DTO mappings with [Mapping and Versioning](doc/mapping-and-versioning.md).

Need a reference implementation? Explore [`src/Example/ExampleBlog`](src/Example/ExampleBlog).

Using an AI coding agent? Install the [RESTworld plugin](#ai-agent-plugin) first, so it follows the framework conventions from the start.

## Documentation map

- [RESTworld documentation index](doc/index.md)
- [Using RESTworld with AI agents](doc/ai-agents.md)
- [How-To Cookbook](doc/how-to.md)
- [Choosing a Pipeline](doc/choosing_a_pipeline.md)
- [Health and Operations](doc/health-and-operations.md)
- [Angular Client Development](doc/client-development-angular.md)
- [.NET Client Development](doc/client-development-dotnet.md)

The documentation targets developers who build APIs and client applications on top of the RESTworld libraries. For a quick pitch, read [README-short](README-short.md).
## AI agent plugin

RESTworld ships a plugin with 17 skills for AI coding agents such as GitHub Copilot. The skills teach an agent how to build applications **with** RESTworld: adding an entity endpoint, DTOs, mappers, services, authorization, validation, API versions, tests, the .NET client and Angular pages. They are meant for developers who use the library, not for developers of the library itself.

Install it in Copilot CLI (the plugin has its own small repository, [RESTworld-AI-plugin](https://github.com/wertzui/RESTworld-AI-plugin), so you do not have to clone the whole source tree):

```shell
copilot plugin marketplace add wertzui/RESTworld-AI-plugin
copilot plugin install restworld@restworld
```

Or in Claude Code:

```shell
/plugin marketplace add wertzui/RESTworld-AI-plugin
/plugin install restworld@restworld
```

Then ask your agent for a task, for example "add a `Product` endpoint". If the agent does not pick a skill, name it: "use the `restworld-add-entity-endpoint` skill".

- The skills live in [`plugins/restworld/skills`](plugins/restworld/skills). You can also copy them into your own repository (for example `.github/skills/` or `.claude/skills/`) if your agent has no plugin support.
- Copy [`AGENTS.md`](src/Example/ExampleBlog/AGENTS.md) to the root of your solution so the agent knows the project layout and rules.
- See [Using RESTworld with AI agents](doc/ai-agents.md) for installation in VS Code (add `wertzui/RESTworld-AI-plugin` to the `chat.plugins.marketplaces` setting), for a team-wide setup and for tips, and the [How-To Cookbook](doc/how-to.md) for the full list of skills.

## Contributing and feedback

- File issues or feature requests via [GitHub Issues](https://github.com/wertzui/RESTworld/issues).
- Share ideas or improvements through pull requests—guided by the documentation above.

Enjoy building RESTful applications with RESTworld!
