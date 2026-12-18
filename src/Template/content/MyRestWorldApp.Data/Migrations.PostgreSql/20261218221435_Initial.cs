using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace MyRestWorldApp.Data.Migrations;

/// <inheritdoc />
public partial class _20261218221435_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterDatabase()
            .Annotation("Npgsql:CollationDefinition:restworld_ci_ai", "und-u-ks-level1,und-u-ks-level1,icu,False")
            .Annotation("Npgsql:CollationSchemasResolved", true);

        migrationBuilder.CreateTable(
            name: "TodoItems",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false, collation: "restworld_ci_ai"),
                Description = table.Column<string>(type: "text", nullable: true, collation: "restworld_ci_ai"),
                DueDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                IsDone = table.Column<bool>(type: "boolean", nullable: false),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                CreatedBy = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, collation: "restworld_ci_ai"),
                LastChangedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                LastChangedBy = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, collation: "restworld_ci_ai")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TodoItems", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "TodoItems");

        migrationBuilder.AlterDatabase()
            .OldAnnotation("Npgsql:CollationDefinition:restworld_ci_ai", "und-u-ks-level1,und-u-ks-level1,icu,False")
            .OldAnnotation("Npgsql:CollationSchemasResolved", true);
    }
}
