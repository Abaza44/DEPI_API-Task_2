using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Task_1.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDepartmen : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "Crs_name", "DepartmentID", "Duration", "crs_desc" },
                values: new object[] { "C#", 1, 60, "C# Basics" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "Crs_name", "DepartmentID", "Duration", "crs_desc" },
                values: new object[] { "Test Course", null, 10, "Seeding Data Example" });
        }
    }
}
