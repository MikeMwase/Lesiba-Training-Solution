using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lesiba.TrainingSolution.Migrations;

public partial class RemoveCoursePrice : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Price",
            table: "Courses");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<decimal>(
            name: "Price",
            table: "Courses",
            type: "decimal(18,2)",
            nullable: false,
            defaultValue: 0m);
    }
}
