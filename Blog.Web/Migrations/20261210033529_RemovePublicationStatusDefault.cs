using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Blog.Web.Migrations;

/// <inheritdoc />
public partial class _20261210033529_RemovePublicationStatusDefault : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<int>(
            name: "PublicationStatus",
            table: "BlogPosts",
            type: "int",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int",
            oldDefaultValue: 2);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<int>(
            name: "PublicationStatus",
            table: "BlogPosts",
            type: "int",
            nullable: false,
            defaultValue: 2,
            oldClrType: typeof(int),
            oldType: "int");
    }
}
