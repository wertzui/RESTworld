using MyRestWorldApp.Business.Mapping;
using MyRestWorldApp.Common.Dtos;
using MyRestWorldApp.Data;
using MyRestWorldApp.Data.Models;
using RESTworld.AspNetCore.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Adds everything RESTworld needs: OData, HAL, API versioning, Swagger, health checks, OpenTelemetry, ...
// Configuration is read from the "RESTworld" section of appsettings.json.
var rwBuilder = builder.AddRestWorld();

// Registers the database as a pooled IDbContextFactory and adds health checks for it.
// The connection string is read from ConnectionStrings:AppDatabase (the name of the context class).
// The provider (SqlServer or PostgreSql) is read from RESTworld:DatabaseProvider.
rwBuilder.AddDbContextFactoryWithDefaults<AppDatabase>();

// Applies pending migrations in the background while the application starts.
// Remove this line if you apply migrations differently, for example with a migration bundle.
rwBuilder.MigrateDatabaseDuringStartup<AppDatabase>();

// ADDING A NEW ENDPOINT (everything below is repeated per resource)
// ------------------------------------------------------------------
// 1. Entity:     MyRestWorldApp.Data/Models, add a DbSet<T> to AppDatabase and create a migration (see AppDatabase.cs).
// 2. DTOs:       MyRestWorldApp.Common/Dtos (see TodoItemDtos.cs).
// 3. Mapper:     MyRestWorldApp.Business/Mapping (see TodoItemMapper.cs).
// 4. Register:   a pipeline and its mapper in this file (see below). The pipeline adds the controller and service for you.
// 5. Frontend:   a menu entry in MyRestWorldApp.Client.Angular/src/app/app.routes.ts.
//
// Choosing a pipeline:
//   AddCrudPipeline            Create, read, update and delete for an entity. Use it for most resources.
//   AddReadPipeline            Read only (list and single). Use it for views, statistics, ... .
//   AddCrudPipelineWithCustomService / AddReadPipelineWithCustomService
//                              Same, but with your own service class (derived from CrudServiceBase / ReadServiceBase) to
//                              run code before/after the database access, e.g. to fill properties that are not stored in the database.
//   AddCrudPipelineWithAuthorization / AddCrudPipelineWithCustomServiceAndAuthorization
//                              Same, with an authorization handler which can filter rows and deny requests.
//   Custom controllers         For anything that does not fit into CRUD: derive from RestControllerBase / HalControllerBase.
//                              Controllers are discovered automatically, you only register their service.
//   AddValidator               Business rule validation before/after create and update.
//   API versions               Pass new ApiVersion(2, 0) as the last parameter of the pipeline and register a second pipeline
//                              with other DTOs for the new version.
//
// See https://github.com/wertzui/RESTworld/blob/main/doc/choosing_a_pipeline.md and
//     https://github.com/wertzui/RESTworld/blob/main/doc/how-to.md

// The pipeline for the TodoItem example. The generic parameters are the DbContext, the entity and the five DTOs.
rwBuilder.AddCrudPipeline<AppDatabase, TodoItem, TodoItemCreateDto, TodoItemQueryDto, TodoItemGetListDto, TodoItemGetFullDto, TodoItemUpdateDto>();
rwBuilder.AddCrudMapper<TodoItem, TodoItemCreateDto, TodoItemQueryDto, TodoItemGetListDto, TodoItemGetFullDto, TodoItemUpdateDto, TodoItemMapper>();

// Authorization is switched off in appsettings.json (RESTworld:DisableAuthorization) so you can try out everything.
// Before going to production, add authentication (builder.Services.AddAuthentication()...),
// write authorization handlers and set DisableAuthorization to false.
// See https://github.com/wertzui/RESTworld/blob/main/doc/authorization.md

var app = builder.Build();

// Adds the RESTworld middleware, Swagger UI (/swagger), the health endpoints (/health/startup, /health/live, /health/ready)
// and maps the controllers.
app.UseRestWorld();

await app.RunAsync();
