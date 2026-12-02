using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cat.Demo.OrderService.Infrastructure.Migrations;

/// <inheritdoc />
public partial class AddOutboxPendingIndex : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_CatOutbox_SentAt_CreatedAt",
            table: "CatOutbox");

        migrationBuilder.CreateIndex(
            name: "IX_CatOutbox_SentAt_FailedAt_CreatedAt",
            table: "CatOutbox",
            columns: new[] { "SentAt", "FailedAt", "CreatedAt" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_CatOutbox_SentAt_FailedAt_CreatedAt",
            table: "CatOutbox");

        migrationBuilder.CreateIndex(
            name: "IX_CatOutbox_SentAt_CreatedAt",
            table: "CatOutbox",
            columns: new[] { "SentAt", "CreatedAt" });
    }
}
