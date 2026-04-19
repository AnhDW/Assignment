using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApp.API.Migrations
{
    /// <inheritdoc />
    public partial class editAdditionalOutputRenameColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SAM",
                table: "SanLuongBoSung");

            migrationBuilder.AlterColumn<int>(
                name: "ThoiGianCheTao",
                table: "SanLuongBoSung",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QuiTrinhCongNgheId",
                table: "SanLuongBoSung",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QuiTrinhCongNgheId",
                table: "SanLuongBoSung");

            migrationBuilder.AlterColumn<string>(
                name: "ThoiGianCheTao",
                table: "SanLuongBoSung",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SAM",
                table: "SanLuongBoSung",
                type: "int",
                nullable: true);
        }
    }
}
