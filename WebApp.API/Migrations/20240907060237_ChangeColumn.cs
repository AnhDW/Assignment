using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApp.API.Migrations
{
    /// <inheritdoc />
    public partial class ChangeColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LineCode",
                table: "EmployeeScans");

            migrationBuilder.AddColumn<string>(
                name: "Ip",
                table: "EmployeeScans",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Ip",
                table: "EmployeeScans");

            migrationBuilder.AddColumn<int>(
                name: "LineCode",
                table: "EmployeeScans",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
