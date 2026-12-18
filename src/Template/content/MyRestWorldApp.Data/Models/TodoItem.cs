using RESTworld.EntityFrameworkCore.Models;
using System.ComponentModel.DataAnnotations;

namespace MyRestWorldApp.Data.Models;

// STEP 1 of 5 when adding a new endpoint: the entity (a database table).
//
// Choose a base class:
//   EntityBase              Id only.
//   ConcurrentEntityBase    Id + Timestamp. The Timestamp is used for optimistic concurrency (HTTP 409 on conflicts).
//   ChangeTrackingEntityBase  Id + Timestamp + CreatedAt/CreatedBy/LastChangedAt/LastChangedBy. The audit columns are
//                           filled automatically by AppDatabase (DbContextBase) when saving.
//
// After adding or changing an entity:
//   1. Add a DbSet<T> to AppDatabase.
//   2. Create a migration (see the comments in AppDatabase.cs).
//
// Foreign keys: add the scalar key and a navigation property, e.g.
//   public long CategoryId { get; set; }
//   public virtual Category Category { get; set; } = default!;
//
// See https://github.com/wertzui/RESTworld/blob/main/doc/entities-and-database.md

/// <summary>
/// A thing that has to be done. This is the example entity of the template. Delete it and everything that
/// references it (DTOs, mapper, pipeline, tests, Angular menu entry) once you have added your own entities.
/// </summary>
public class TodoItem : ChangeTrackingEntityBase
{
    [MaxLength(200)]
    public required string Title { get; set; }

    public string? Description { get; set; }

    public DateTimeOffset? DueDate { get; set; }

    public bool IsDone { get; set; }
}
