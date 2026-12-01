using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cat.Demo.OrderService.Infrastructure.Migrations;

/// <inheritdoc />
public partial class AddOutboxFailedStateAndLease : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "AttemptCount",
            table: "CatOutbox",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "FailedAt",
            table: "CatOutbox",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "LastError",
            table: "CatOutbox",
            type: "nvarchar(2000)",
            maxLength: 2000,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "NextAttemptAt",
            table: "CatOutbox",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "CatOutboxLease",
            columns: table => new
            {
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Holder = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                ExpiresAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CatOutboxLease", x => x.Name);
            });

        migrationBuilder.CreateIndex(
            name: "IX_CatOutbox_EntityName_SessionId_CreatedAt",
            table: "CatOutbox",
            columns: new[] { "EntityName", "SessionId", "CreatedAt" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CatOutboxLease");

        migrationBuilder.DropIndex(
            name: "IX_CatOutbox_EntityName_SessionId_CreatedAt",
            table: "CatOutbox");

        migrationBuilder.DropColumn(
            name: "AttemptCount",
            table: "CatOutbox");

        migrationBuilder.DropColumn(
            name: "FailedAt",
            table: "CatOutbox");

        migrationBuilder.DropColumn(
            name: "LastError",
            table: "CatOutbox");

        migrationBuilder.DropColumn(
            name: "NextAttemptAt",
            table: "CatOutbox");
    }
}
