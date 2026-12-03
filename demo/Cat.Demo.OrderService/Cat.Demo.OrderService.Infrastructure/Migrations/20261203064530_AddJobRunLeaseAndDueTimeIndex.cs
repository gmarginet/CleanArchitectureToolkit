using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cat.Demo.OrderService.Infrastructure.Migrations;

/// <inheritdoc />
public partial class AddJobRunLeaseAndDueTimeIndex : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "LeaseUntil",
            table: "CatJobRun",
            type: "datetime2",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_CatJobRun_DueTime",
            table: "CatJobRun",
            column: "DueTime");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_CatJobRun_DueTime",
            table: "CatJobRun");

        migrationBuilder.DropColumn(
            name: "LeaseUntil",
            table: "CatJobRun");
    }
}
