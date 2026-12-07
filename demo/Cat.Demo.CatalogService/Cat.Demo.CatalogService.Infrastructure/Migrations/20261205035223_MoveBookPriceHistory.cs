using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cat.Demo.CatalogService.Infrastructure.Migrations;

/// <inheritdoc />
public partial class MoveBookPriceHistory : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterTable(
            name: "BookPrice",
            schema: "dbo")
            .Annotation("SqlServer:IsTemporal", true)
            .Annotation("SqlServer:TemporalHistoryTableName", "BookPrice")
            .Annotation("SqlServer:TemporalHistoryTableSchema", "dbo_history")
            .Annotation("SqlServer:TemporalPeriodEndColumnName", "ValidUntil")
            .Annotation("SqlServer:TemporalPeriodStartColumnName", "ValidFrom")
            .OldAnnotation("SqlServer:IsTemporal", true)
            .OldAnnotation("SqlServer:TemporalHistoryTableName", "BookPrice")
            .OldAnnotation("SqlServer:TemporalHistoryTableSchema", "History")
            .OldAnnotation("SqlServer:TemporalPeriodEndColumnName", "ValidUntil")
            .OldAnnotation("SqlServer:TemporalPeriodStartColumnName", "ValidFrom");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterTable(
            name: "BookPrice",
            schema: "dbo")
            .Annotation("SqlServer:IsTemporal", true)
            .Annotation("SqlServer:TemporalHistoryTableName", "BookPrice")
            .Annotation("SqlServer:TemporalHistoryTableSchema", "History")
            .Annotation("SqlServer:TemporalPeriodEndColumnName", "ValidUntil")
            .Annotation("SqlServer:TemporalPeriodStartColumnName", "ValidFrom")
            .OldAnnotation("SqlServer:IsTemporal", true)
            .OldAnnotation("SqlServer:TemporalHistoryTableName", "BookPrice")
            .OldAnnotation("SqlServer:TemporalHistoryTableSchema", "dbo_history")
            .OldAnnotation("SqlServer:TemporalPeriodEndColumnName", "ValidUntil")
            .OldAnnotation("SqlServer:TemporalPeriodStartColumnName", "ValidFrom");
    }
}
