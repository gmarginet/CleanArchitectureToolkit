using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cat.Demo.OrderService.Infrastructure.Migrations;

/// <inheritdoc />
public partial class AddSagaWaitsAndErrors : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_CatSagas_Status",
            table: "CatSagas");

        migrationBuilder.AddColumn<string>(
            name: "Errors",
            table: "CatSagas",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "CatSagaWaits",
            columns: table => new
            {
                WaitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                InstanceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CatSagaWaits", x => x.WaitId);
                table.ForeignKey(
                    name: "FK_CatSagaWaits_CatSagas_InstanceId",
                    column: x => x.InstanceId,
                    principalTable: "CatSagas",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_CatSagas_Status_UpdatedAt",
            table: "CatSagas",
            columns: new[] { "Status", "UpdatedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_CatSagaWaits_InstanceId",
            table: "CatSagaWaits",
            column: "InstanceId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CatSagaWaits");

        migrationBuilder.DropIndex(
            name: "IX_CatSagas_Status_UpdatedAt",
            table: "CatSagas");

        migrationBuilder.DropColumn(
            name: "Errors",
            table: "CatSagas");

        migrationBuilder.CreateIndex(
            name: "IX_CatSagas_Status",
            table: "CatSagas",
            column: "Status");
    }
}
