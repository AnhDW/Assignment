using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApp.API.Migrations
{
    /// <inheritdoc />
    public partial class AddColumnSLCN : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "NangSuat",
                table: "PhanCong1",
                newName: "TachGhep");

            migrationBuilder.AddColumn<int>(
                name: "SanLuongCaNhan",
                table: "PhanCong1",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SanLuongCaNhan",
                table: "PhanCong1");

            migrationBuilder.RenameColumn(
                name: "TachGhep",
                table: "PhanCong1",
                newName: "NangSuat");
        }
    }
}
