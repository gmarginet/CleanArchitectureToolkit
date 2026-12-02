using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cat.Demo.OrderService.Infrastructure.Migrations;

/// <inheritdoc />
public partial class AddInboxClaim : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "ClaimExpiresAt",
            table: "CatInbox",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ClaimedBy",
            table: "CatInbox",
            type: "nvarchar(64)",
            maxLength: 64,
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_CatInbox_HandledAt",
            table: "CatInbox",
            column: "HandledAt");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_CatInbox_HandledAt",
            table: "CatInbox");

        migrationBuilder.DropColumn(
            name: "ClaimExpiresAt",
            table: "CatInbox");

        migrationBuilder.DropColumn(
            name: "ClaimedBy",
            table: "CatInbox");
    }
}
