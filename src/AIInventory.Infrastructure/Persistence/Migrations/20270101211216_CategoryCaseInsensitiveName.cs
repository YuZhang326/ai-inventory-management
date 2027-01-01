using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AIInventory.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20270101211216_CategoryCaseInsensitiveName : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterDatabase()
            .Annotation("Npgsql:PostgresExtension:citext", ",,");

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "categories",
            type: "citext",
            maxLength: 150,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(150)",
            oldMaxLength: 150);

        migrationBuilder.AddCheckConstraint(
            name: "ck_categories_name_length",
            table: "categories",
            sql: "char_length(\"Name\") BETWEEN 1 AND 150");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint(
            name: "ck_categories_name_length",
            table: "categories");

        migrationBuilder.AlterDatabase()
            .OldAnnotation("Npgsql:PostgresExtension:citext", ",,");

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "categories",
            type: "character varying(150)",
            maxLength: 150,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "citext",
            oldMaxLength: 150);
    }
}
