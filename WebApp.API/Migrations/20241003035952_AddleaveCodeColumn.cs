using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApp.API.Migrations
{
    /// <inheritdoc />
    public partial class AddleaveCodeColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "PhanCong1");

            migrationBuilder.AddColumn<string>(
                name: "LeaveCode",
                table: "PhanCong1",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DinhMuc",
                table: "LineDiagramSchedules",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ProductCodeCluster",
                table: "LineDiagramSchedules",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LeaveCode",
                table: "PhanCong1");

            migrationBuilder.DropColumn(
                name: "DinhMuc",
                table: "LineDiagramSchedules");

            migrationBuilder.DropColumn(
                name: "ProductCodeCluster",
                table: "LineDiagramSchedules");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "PhanCong1",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
