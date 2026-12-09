using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace University.DAL.Migrations;

/// <inheritdoc />
public partial class _20261209093524_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Courses",
            columns: table => new
            {
                CourseId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CourseCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                CourseName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Credits = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Courses", x => x.CourseId);
            });

        migrationBuilder.CreateTable(
            name: "Semesters",
            columns: table => new
            {
                SemesterId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                EndDate = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Semesters", x => x.SemesterId);
            });

        migrationBuilder.CreateTable(
            name: "Students",
            columns: table => new
            {
                StudentId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Students", x => x.StudentId);
            });

        migrationBuilder.CreateTable(
            name: "Registrations",
            columns: table => new
            {
                RegistrationId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                StudentId = table.Column<int>(type: "int", nullable: false),
                CourseId = table.Column<int>(type: "int", nullable: false),
                SemesterId = table.Column<int>(type: "int", nullable: false),
                RegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Registrations", x => x.RegistrationId);
                table.ForeignKey(
                    name: "FK_Registrations_Courses_CourseId",
                    column: x => x.CourseId,
                    principalTable: "Courses",
                    principalColumn: "CourseId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Registrations_Semesters_SemesterId",
                    column: x => x.SemesterId,
                    principalTable: "Semesters",
                    principalColumn: "SemesterId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Registrations_Students_StudentId",
                    column: x => x.StudentId,
                    principalTable: "Students",
                    principalColumn: "StudentId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Registrations_CourseId",
            table: "Registrations",
            column: "CourseId");

        migrationBuilder.CreateIndex(
            name: "IX_Registrations_SemesterId",
            table: "Registrations",
            column: "SemesterId");

        migrationBuilder.CreateIndex(
            name: "IX_Registrations_StudentId_CourseId_SemesterId",
            table: "Registrations",
            columns: new[] { "StudentId", "CourseId", "SemesterId" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Registrations");

        migrationBuilder.DropTable(
            name: "Courses");

        migrationBuilder.DropTable(
            name: "Semesters");

        migrationBuilder.DropTable(
            name: "Students");
    }
}
