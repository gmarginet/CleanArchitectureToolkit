using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cat.Demo.CatalogService.Infrastructure.Migrations;

/// <inheritdoc />
public partial class SequenceIdBigint : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<long>(
            name: "SequenceId",
            schema: "dbo",
            table: "Category",
            type: "bigint",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int")
            .Annotation("SqlServer:Identity", "1, 1")
            .OldAnnotation("SqlServer:Identity", "1, 1");

        migrationBuilder.AlterColumn<long>(
            name: "SequenceId",
            schema: "dbo",
            table: "BookPrice",
            type: "bigint",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int")
            .Annotation("SqlServer:Identity", "1, 1")
            .OldAnnotation("SqlServer:Identity", "1, 1");

        migrationBuilder.AlterColumn<long>(
            name: "SequenceId",
            schema: "dbo",
            table: "Book",
            type: "bigint",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int")
            .Annotation("SqlServer:Identity", "1, 1")
            .OldAnnotation("SqlServer:Identity", "1, 1");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<int>(
            name: "SequenceId",
            schema: "dbo",
            table: "Category",
            type: "int",
            nullable: false,
            oldClrType: typeof(long),
            oldType: "bigint")
            .Annotation("SqlServer:Identity", "1, 1")
            .OldAnnotation("SqlServer:Identity", "1, 1");

        migrationBuilder.AlterColumn<int>(
            name: "SequenceId",
            schema: "dbo",
            table: "BookPrice",
            type: "int",
            nullable: false,
            oldClrType: typeof(long),
            oldType: "bigint")
            .Annotation("SqlServer:Identity", "1, 1")
            .OldAnnotation("SqlServer:Identity", "1, 1");

        migrationBuilder.AlterColumn<int>(
            name: "SequenceId",
            schema: "dbo",
            table: "Book",
            type: "int",
            nullable: false,
            oldClrType: typeof(long),
            oldType: "bigint")
            .Annotation("SqlServer:Identity", "1, 1")
            .OldAnnotation("SqlServer:Identity", "1, 1");
    }
}
