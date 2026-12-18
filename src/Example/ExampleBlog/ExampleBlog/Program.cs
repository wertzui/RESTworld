using Asp.Versioning;
using ExampleBlog.Business.Authorization;
using ExampleBlog.Business.Mapping;
using ExampleBlog.Business.Services;
using ExampleBlog.Business.Validation;
using ExampleBlog.Common.Dtos;
using ExampleBlog.Data;
using ExampleBlog.Data.Models;
using ExampleBlog.Data.PostgreSql;
using ExampleBlog.HalFormsCustomizations;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using RESTworld.AspNetCore.DependencyInjection;
using System;


var builder = WebApplication.CreateBuilder(args);

var rwBuilder = builder.AddRestWorld();
var services = builder.Services;

services.AddAutoMapper(AutoMapperConfiguration.ConfigureAutomapper);

// Add the database to the services and create an OData context out of it which can be used for querying..
// The database provider (SqlServer or PostgreSql) is selected with "RESTworld:DatabaseProvider" in the configuration, so switching only needs a different setting and connection string.
// Migrations are specific to a provider, so the PostgreSQL migrations live in their own assembly.
rwBuilder.AddDbContextFactoryWithDefaults<BlogDatabase>(npgsqlOptionsAction: options => options.EnableRetryOnFailure().MigrationsAssembly(BlogPostgreSqlContextFactory.MigrationsAssembly));
rwBuilder.MigrateDatabaseDuringStartup<BlogDatabase>();

// Add a simple pipeline.
rwBuilder.AddCrudPipeline<BlogDatabase, Blog, BlogCreateDto, BlogQueryDto, BlogGetListDto, BlogGetFullDto, BlogUpdateDto>();
rwBuilder.AddCrudMapper<Blog, BlogCreateDto, BlogQueryDto, BlogGetListDto, BlogGetFullDto, BlogUpdateDto, BlogMapper>();

// Add a pipeline which is versioned.
// Have a look at the DTo, the AutomapperConfiguration and the database migration "AuthorV2" if you want to know more.
rwBuilder.AddCrudPipeline<BlogDatabase, Author, AuthorDtoV1, AuthorDtoV1, AuthorDtoV1, AuthorDtoV1, AuthorDtoV1>(new ApiVersion(1, 0), true);
rwBuilder.AddCrudAutoMapper<Author, AuthorDtoV1, AuthorDtoV1, AuthorDtoV1, AuthorDtoV1, AuthorDtoV1>();
rwBuilder.AddCrudPipeline<BlogDatabase, Author, AuthorDto, AuthorDto, AuthorDto, AuthorDto, AuthorDto>(new ApiVersion(2, 0));
rwBuilder.AddCrudAutoMapper<Author, AuthorDto, AuthorDto, AuthorDto, AuthorDto, AuthorDto>();

// We are using dedicated DTOs here to give the consumer a much better experience.
// We add our custom authorization too. Get Post 42, or any post with a valid HTTP status code as id to test it!
// We also add our own service to populate the Image and Attachment properties which do not come from the database.
rwBuilder.AddCrudPipelineWithCustomServiceAndAuthorization<BlogDatabase, Post, PostCreateDto, PostQueryDto, PostListDto, PostGetFullDto, PostUpdateDto, PostService, BlogpostAuthorizationHandler>();
rwBuilder.Services.AddCrudMapper<Post, PostCreateDto, PostQueryDto, PostListDto, PostGetFullDto, PostUpdateDto, PostMapper>();

// We also add some custom validation logic whenever a Post is created or updated
rwBuilder.AddValidator<PostValidatior, PostCreateDto, PostUpdateDto, Post>();

// Statistics can only be read, but not written so we use a read-only pipeline.
// Most times read-only will go hand in hand with a custom service.
rwBuilder.AddReadPipelineWithCustomService<BlogDatabase, Author, AuthorStatisticsListDto, AuthorStatisticsListDto, AuthorStatisticsFullDto, AuthorStatisticsService>();
rwBuilder.AddReadAutoMapper<Author, AuthorStatisticsListDto, AuthorStatisticsListDto, AuthorStatisticsFullDto>();

// For the MyCustomController we just need to add the service and the authorization handler,
// because ASP.Net Core automatically adds all Controllers
services.AddScoped<MyCustomService>();
rwBuilder.AddReadAutoMapper<Post, PostWithAuthorDto, PostWithAuthorDto, PostWithAuthorDto>();
rwBuilder.AddReadAutoMapper<Author, AuthorDto, AuthorDto, AuthorDto>();
services.AddScoped<MyCustomAuthorizationHandler>();
rwBuilder.AddFormsResourceGenerationCustomization<AuthorForPostCustomization>();

// The same goes for the deprecated V1
services.AddScoped<MyCustomServiceV1>();
rwBuilder.AddReadAutoMapper<Post, PostWithAuthorDtoV1, PostWithAuthorDtoV1, PostWithAuthorDtoV1>();
rwBuilder.AddReadAutoMapper<Author, AuthorDtoV1, AuthorDtoV1, AuthorDtoV1>();
services.AddScoped<MyCustomAuthorizationHandlerV1>();
rwBuilder.AddFormsResourceGenerationCustomization<AuthorForPostCustomizationV1>();

// A pipeline which uses a service that just generates random test data.
rwBuilder.AddCrudPipelineWithCustomService<BlogDatabase, TestEntity, TestDto, TestDto, TestDto, TestDto, TestDto, TestService>();
rwBuilder.AddCrudAutoMapper<TestEntity, TestDto, TestDto, TestDto, TestDto, TestDto>();

// A simple pipeline that will return a users photo which can then be displayed in the frontend in the list views
// The PhotoController is automatically added, we only need to add the service.
services.AddHttpClient();
services.AddScoped<IPhotoService, PhotoService>();

// RESTworld integrates with AutoMcp to provide an MCP interface for all APIs automatically.
builder.Services.AddMcpServer()
    .WithHttpTransport(o => o.Stateless = true)
    .WithOData()
    .WithAutoMcp();

var app = builder.Build();

app.UseRestWorld();
app.MapMcp("mcp");

try
{
    await app.RunAsync();
}
catch (Exception e)
{
    Console.WriteLine(e);
}