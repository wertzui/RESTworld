using MyRestWorldApp.Business.Mapping;
using MyRestWorldApp.Common.Dtos;
using MyRestWorldApp.Data;
using MyRestWorldApp.Data.Models;
using RESTworld.Testing;
using System.Net;

namespace MyRestWorldApp.Tests;

// Example tests for the TodoItem endpoint. Copy this file for every new entity.
//
// RESTworld.Testing builds a small dependency injection container per test (TestBuilder), wires the usual RESTworld
// dependencies and returns the class under test. The real service, mapper and an in-memory database are used, so these
// tests run fast and without any external database.
//
// The in-memory provider is not your production database: it does not generate Timestamp values and does not enforce
// foreign keys. Use WithSqliteDatabase<T>() if you need foreign keys, and test provider specific behavior against the real database.
//
// See https://github.com/wertzui/RESTworld/blob/main/doc/testing.md
[TestClass]
public class TodoItemTests
{
    [TestMethod]
    public async Task Create_then_get_returns_the_todo_item()
    {
        using var environment = new TestBuilder()
            .WithInMemoryDatabase<AppDatabase>()
            .WithoutUser()
            .WithValidation()
            .WithCrudMapper<TodoItem, TodoItemCreateDto, TodoItemQueryDto, TodoItemGetListDto, TodoItemGetFullDto, TodoItemUpdateDto, TodoItemMapper>()
            .WithCrudService<AppDatabase, TodoItem, TodoItemCreateDto, TodoItemQueryDto, TodoItemGetListDto, TodoItemGetFullDto, TodoItemUpdateDto>()
            .BuildWithServiceAsSut();
        var service = environment.GetSut();

        var created = await service.CreateAsync(new TodoItemCreateDto { Title = "Write tests" }, CancellationToken.None);
        var loaded = await service.GetSingleAsync(created.ResponseObject!.Id, CancellationToken.None);

        Assert.IsTrue(created.Succeeded, created.ProblemDetails);
        Assert.IsTrue(loaded.Succeeded, loaded.ProblemDetails);
        Assert.AreEqual("Write tests", loaded.ResponseObject!.Title);
        Assert.IsFalse(loaded.ResponseObject.IsDone);
    }

    [TestMethod]
    public async Task Get_of_an_unknown_todo_item_returns_not_found()
    {
        using var environment = new TestBuilder()
            .WithInMemoryDatabase<AppDatabase>()
            .WithoutUser()
            .WithValidation()
            .WithCrudMapper<TodoItem, TodoItemCreateDto, TodoItemQueryDto, TodoItemGetListDto, TodoItemGetFullDto, TodoItemUpdateDto, TodoItemMapper>()
            .WithCrudService<AppDatabase, TodoItem, TodoItemCreateDto, TodoItemQueryDto, TodoItemGetListDto, TodoItemGetFullDto, TodoItemUpdateDto>()
            .BuildWithServiceAsSut();

        var result = await environment.GetSut().GetSingleAsync(999, CancellationToken.None);

        Assert.AreEqual(HttpStatusCode.NotFound, result.Status);
    }

    // Mapperly mappers need no container, you can just create them.
    [TestMethod]
    public void The_mapper_copies_the_properties_of_the_create_dto()
    {
        var mapper = new TodoItemMapper();

        var entity = mapper.MapCreateToEntity(new TodoItemCreateDto { Title = "Buy milk", IsDone = true });

        Assert.AreEqual("Buy milk", entity.Title);
        Assert.IsTrue(entity.IsDone);
    }
}
