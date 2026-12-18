using MyRestWorldApp.Common.Dtos;
using MyRestWorldApp.Data.Models;
using RESTworld.Business.Mapping.Mapperly;
using Riok.Mapperly.Abstractions;
using System.Linq.Expressions;

namespace MyRestWorldApp.Business.Mapping;

// STEP 3 of 5 when adding a new endpoint: the mapper between the entity and its DTOs.
//
// RESTworld uses Mapperly (https://mapperly.riok.app), which generates the mapping code at compile time.
// You only declare the methods as "partial"; the generator fills them in. Mapperly reports a compiler warning or
// error when a property cannot be mapped, so mapping problems are found at build time.
//
// Derive from CrudMapperlyMapperBase<TEntity, TCreateDto, TQueryDto, TGetListDto, TGetFullDto, TUpdateDto> and
// declare every abstract method as "public override partial" (or "protected override partial" where the base
// class declares it protected). For a new entity copy this file, rename it and change the types.
//
// The [MapperRequiredMapping] attributes tell Mapperly what to check:
//   Source  Every property of the SOURCE must be consumed. Used when creating/updating, because every property the
//           client sends must end up on the entity. Properties of the target the client may not set (Id, Timestamp,
//           CreatedAt, ... ) are left alone.
//   Target  Every property of the TARGET must be filled. Used when reading, because the client must get every
//           property of the DTO. Properties of the source which are not part of the DTO (e.g. foreign key navigations)
//           are skipped.
//
// Methods which return Expression<Func<..>> or IQueryable<..> are translated to SQL by EF Core, so they may only
// map properties and must not call your own C# code. Use them for everything that is read from the database.
//
// Register the mapper in Program.cs with rwBuilder.AddCrudMapper<...>().
// See https://github.com/wertzui/RESTworld/blob/main/doc/mapping-and-versioning.md
[Mapper]
public partial class TodoItemMapper : CrudMapperlyMapperBase<TodoItem, TodoItemCreateDto, TodoItemQueryDto, TodoItemGetListDto, TodoItemGetFullDto, TodoItemUpdateDto>
{
    // Create DTO -> new entity.
    [MapperRequiredMapping(RequiredMappingStrategy.Source)]
    public override partial TodoItem MapCreateToEntity(TodoItemCreateDto createDto);

    // Update DTO -> existing entity. The Id comes from the DTO, the audit columns are set by the DbContext.
    [MapperRequiredMapping(RequiredMappingStrategy.Source)]
    public override partial void MapUpdateToEntity(TodoItemUpdateDto updateDto, TodoItem entity);

    // Entity -> Update DTO. This is used to fill the edit form with the current values.
    [MapperRequiredMapping(RequiredMappingStrategy.Target)]
    public override partial TodoItemUpdateDto MapEntityToUpdate(TodoItem entity);

    // Entity -> Get full DTO, for a single entity (in memory) ...
    [MapperRequiredMapping(RequiredMappingStrategy.Target)]
    protected override partial TodoItemGetFullDto MapEntityToFull(TodoItem entity);

    // ... and for queries, where it is translated to SQL.
    public override partial Expression<Func<TodoItem, TodoItemGetFullDto>> MapEntityToFullExpression();

    public override partial IQueryable<TodoItemGetFullDto> MapEntityToFullQueryable(IQueryable<TodoItem> entities);

    // Entity -> Query DTO. OData $filter and $orderby are applied to the Query DTO.
    public override partial IQueryable<TodoItemQueryDto> MapEntityToQueryQueryable(IQueryable<TodoItem> entities);

    // Query DTO -> Get full DTO and Get list DTO. The filtered and sorted query is mapped to what the client receives.
    [MapperRequiredMapping(RequiredMappingStrategy.Target)]
    public override partial TodoItemGetFullDto MapQueryToFull(TodoItemQueryDto entity);

    public override partial IQueryable<TodoItemGetFullDto> MapQueryToFullQueryable(IQueryable<TodoItemQueryDto> entities);

    [MapperRequiredMapping(RequiredMappingStrategy.Target)]
    public override partial TodoItemGetListDto MapQueryToList(TodoItemQueryDto queryDto);

    public override partial IQueryable<TodoItemGetListDto> MapQueryToListQueryable(IQueryable<TodoItemQueryDto> queryDtos);
}
