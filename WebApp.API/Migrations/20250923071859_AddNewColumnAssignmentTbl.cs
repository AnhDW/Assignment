using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApp.API.Migrations
{
    /// <inheritdoc />
    public partial class AddNewColumnAssignmentTbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "TonChuDong",
                table: "PhanCong1",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TonToiDa",
                table: "PhanCong1",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TonChuDong",
                table: "PhanCong1");

            migrationBuilder.DropColumn(
                name: "TonToiDa",
                table: "PhanCong1");
        }
    }
}
