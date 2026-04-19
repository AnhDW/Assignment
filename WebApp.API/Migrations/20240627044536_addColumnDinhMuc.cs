using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApp.API.Migrations
{
    /// <inheritdoc />
    public partial class addColumnDinhMuc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DinhMucSL",
                table: "PhanCong1",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SanLuongSauTach",
                table: "PhanCong1",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DinhMucSL",
                table: "PhanCong1");

            migrationBuilder.DropColumn(
                name: "SanLuongSauTach",
                table: "PhanCong1");
        }
    }
}
