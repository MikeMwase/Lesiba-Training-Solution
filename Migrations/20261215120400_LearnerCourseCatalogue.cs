using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Lesiba.TrainingSolution.Data;

#nullable disable

namespace Lesiba.TrainingSolution.Migrations;

[DbContext(typeof(LesibaDbContext))]
[Migration("20261215120400_LearnerCourseCatalogue")]
public partial class LearnerCourseCatalogue : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "FieldOfStudy", table: "Learners");
        migrationBuilder.DropColumn(name: "PaymentMethod", table: "Learners");
        migrationBuilder.DropColumn(name: "GrantProviderName", table: "Learners");
        migrationBuilder.DropColumn(name: "ReferredBy", table: "Learners");
        migrationBuilder.DropColumn(name: "HowDidYouHearAboutUs", table: "Learners");

        migrationBuilder.DropIndex(name: "IX_Courses_SaqaId", table: "Courses");

        migrationBuilder.AddColumn<string>(
            name: "ProgrammeCode", table: "Courses", type: "nvarchar(30)",
            maxLength: 30, nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "Credits", table: "Courses", type: "int",
            nullable: false, defaultValue: 0);

        migrationBuilder.Sql(
            "UPDATE [Courses] SET [ProgrammeCode] = CONCAT('LEGACY-', [Id]) WHERE [ProgrammeCode] IS NULL;");

        migrationBuilder.AlterColumn<string>(
            name: "ProgrammeCode", table: "Courses", type: "nvarchar(30)",
            maxLength: 30, nullable: false,
            oldClrType: typeof(string), oldType: "nvarchar(30)",
            oldMaxLength: 30, oldNullable: true);

        migrationBuilder.AlterColumn<int>(
            name: "SaqaId", table: "Courses", type: "int",
            nullable: true, oldClrType: typeof(int), oldType: "int");

        migrationBuilder.AddColumn<int>(
            name: "CourseId", table: "Learners", type: "int",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Courses_ProgrammeCode", table: "Courses",
            column: "ProgrammeCode", unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Courses_SaqaId", table: "Courses",
            column: "SaqaId", unique: true,
            filter: "[SaqaId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Learners_CourseId", table: "Learners",
            column: "CourseId");

        migrationBuilder.AddForeignKey(
            name: "FK_Learners_Courses_CourseId", table: "Learners",
            column: "CourseId", principalTable: "Courses",
            principalColumn: "Id", onDelete: ReferentialAction.SetNull);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(name: "FK_Learners_Courses_CourseId", table: "Learners");
        migrationBuilder.DropIndex(name: "IX_Learners_CourseId", table: "Learners");
        migrationBuilder.DropIndex(name: "IX_Courses_ProgrammeCode", table: "Courses");
        migrationBuilder.DropIndex(name: "IX_Courses_SaqaId", table: "Courses");

        migrationBuilder.DropColumn(name: "CourseId", table: "Learners");
        migrationBuilder.DropColumn(name: "ProgrammeCode", table: "Courses");
        migrationBuilder.DropColumn(name: "Credits", table: "Courses");

        migrationBuilder.Sql(
            "UPDATE [Courses] SET [SaqaId] = -[Id] WHERE [SaqaId] IS NULL;");

        migrationBuilder.AlterColumn<int>(
            name: "SaqaId", table: "Courses", type: "int",
            nullable: false,
            oldClrType: typeof(int), oldType: "int", oldNullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Courses_SaqaId", table: "Courses",
            column: "SaqaId", unique: true);

        migrationBuilder.AddColumn<string>(name: "FieldOfStudy", table: "Learners", type: "nvarchar(150)", maxLength: 150, nullable: false, defaultValue: "");
        migrationBuilder.AddColumn<int>(name: "PaymentMethod", table: "Learners", type: "int", nullable: false, defaultValue: 0);
        migrationBuilder.AddColumn<string>(name: "GrantProviderName", table: "Learners", type: "nvarchar(150)", maxLength: 150, nullable: true);
        migrationBuilder.AddColumn<string>(name: "ReferredBy", table: "Learners", type: "nvarchar(150)", maxLength: 150, nullable: true);
        migrationBuilder.AddColumn<string>(name: "HowDidYouHearAboutUs", table: "Learners", type: "nvarchar(100)", maxLength: 100, nullable: true);
    }
}