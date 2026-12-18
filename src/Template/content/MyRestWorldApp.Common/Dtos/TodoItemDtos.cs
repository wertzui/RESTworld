using RESTworld.Common.Dtos;
using System.ComponentModel.DataAnnotations;

namespace MyRestWorldApp.Common.Dtos;

// STEP 2 of 5 when adding a new endpoint: DTOs (Data Transfer Objects).
//
// DTOs are the public contract of your API. They are the only types a client ever sees, so the entity can change
// without breaking your clients. RESTworld uses five DTO types per resource and generates HAL-FORMS templates
// (and with them the Angular forms) from their properties and attributes:
//
//   Create DTO     What a client sends to create a new item (POST). No base class.
//   Update DTO     What a client sends to change an item (PUT). Derives from ConcurrentDtoBase (Id + Timestamp).
//   Get full DTO   What a client receives when asking for a single item. Derives from ChangeTrackingDtoBase.
//   Get list DTO   What a client receives for every row of a list. Usually a subset of the full DTO.
//   Query DTO      The shape OData $filter / $orderby is applied to. It must contain everything you want to filter
//                  or sort by (also navigation properties to other entities).
//
// Hints:
//  - Always use DateTimeOffset, never DateTime.
//  - Data annotations ([Required], [Display], [MaxLength], [DataType], ...) are turned into HAL-FORMS property
//    metadata and are used by the generated forms in the frontend.
//  - For a foreign key (e.g. "long CategoryId") add a nullable navigation property named "Category" which is
//    marked with [JsonIgnore] (except in the Query DTO) and add the foreign key options via
//    rwBuilder.AddForeignKeyForFormTo<...>() in Program.cs, so the frontend renders a dropdown.
//  - You can put all DTOs of a resource into one file, as done here, or one file per DTO.
//
// See https://github.com/wertzui/RESTworld/blob/main/doc/dto-types.md

/// <summary>
/// Sent by the client to create a <c>TodoItem</c>. It contains only what the client is allowed to set.
/// </summary>
public class TodoItemCreateDto
{
    [Required]
    [MaxLength(200)]
    public required string Title { get; set; }

    [DataType(DataType.MultilineText)]
    public string? Description { get; set; }

    [Display(Name = "Due Date")]
    public DateTimeOffset? DueDate { get; set; }

    [Display(Name = "Is Done")]
    public bool IsDone { get; set; }
}

/// <summary>
/// Sent by the client to update a <c>TodoItem</c>. The base class adds the Id and the Timestamp (used for optimistic concurrency).
/// </summary>
public class TodoItemUpdateDto : ConcurrentDtoBase
{
    [Required]
    [MaxLength(200)]
    public required string Title { get; set; }

    [DataType(DataType.MultilineText)]
    public string? Description { get; set; }

    [Display(Name = "Due Date")]
    public DateTimeOffset? DueDate { get; set; }

    [Display(Name = "Is Done")]
    public bool IsDone { get; set; }
}

/// <summary>
/// Returned when a single <c>TodoItem</c> is requested.
/// The base class adds Id, Timestamp, CreatedAt, CreatedBy, LastChangedAt and LastChangedBy.
/// </summary>
public class TodoItemGetFullDto : ChangeTrackingDtoBase
{
    [Required]
    public required string Title { get; set; }

    [DataType(DataType.MultilineText)]
    public string? Description { get; set; }

    [Display(Name = "Due Date")]
    public DateTimeOffset? DueDate { get; set; }

    [Display(Name = "Is Done")]
    public bool IsDone { get; set; }
}

/// <summary>
/// Returned for every row in the list of <c>TodoItem</c>s. Every property here becomes a column in the frontend table.
/// Leave out long texts like the description to keep lists small.
/// </summary>
public class TodoItemGetListDto : ChangeTrackingDtoBase
{
    [Required]
    public required string Title { get; set; }

    [Display(Name = "Due Date")]
    public DateTimeOffset? DueDate { get; set; }

    [Display(Name = "Is Done")]
    public bool IsDone { get; set; }
}

/// <summary>
/// The shape used for OData queries (<c>$filter</c>, <c>$orderby</c>). Include every property you want clients to filter or sort by.
/// </summary>
public class TodoItemQueryDto : ChangeTrackingDtoBase
{
    public required string Title { get; set; }

    public string? Description { get; set; }

    public DateTimeOffset? DueDate { get; set; }

    public bool IsDone { get; set; }
}
