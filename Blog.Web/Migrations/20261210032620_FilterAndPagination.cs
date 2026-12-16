using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Blog.Web.Migrations;

/// <inheritdoc />
public partial class _20261210032620_FilterAndPagination : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "AuthorUserId",
            table: "BlogPosts",
            type: "nvarchar(450)",
            maxLength: 450,
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "PublicationStatus",
            table: "BlogPosts",
            type: "int",
            nullable: false,
            defaultValue: 2);

        migrationBuilder.AddColumn<DateTime>(
            name: "ScheduledPublishUtc",
            table: "BlogPosts",
            type: "datetime2",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "ViewCount",
            table: "BlogPosts",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.CreateTable(
            name: "NewsletterSubscribers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                SubscriptionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                IsSubscribed = table.Column<bool>(type: "bit", nullable: false),
                UnsubscribeDate = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_NewsletterSubscribers", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_BlogPosts_PublicationStatus_ScheduledPublishUtc",
            table: "BlogPosts",
            columns: new[] { "PublicationStatus", "ScheduledPublishUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_NewsletterSubscribers_Email",
            table: "NewsletterSubscribers",
            column: "Email",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "NewsletterSubscribers");

        migrationBuilder.DropIndex(
            name: "IX_BlogPosts_PublicationStatus_ScheduledPublishUtc",
            table: "BlogPosts");

        migrationBuilder.DropColumn(
            name: "AuthorUserId",
            table: "BlogPosts");

        migrationBuilder.DropColumn(
            name: "PublicationStatus",
            table: "BlogPosts");

        migrationBuilder.DropColumn(
            name: "ScheduledPublishUtc",
            table: "BlogPosts");

        migrationBuilder.DropColumn(
            name: "ViewCount",
            table: "BlogPosts");
    }
}
