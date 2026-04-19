using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApp.API.Migrations
{
    /// <inheritdoc />
    public partial class AddIpLineTbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.CreateTable(
                name: "IpLines",
                columns: table => new
                {
                    Ip = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LineCode = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IpLines", x => new { x.Ip, x.LineCode });
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IpLines");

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
    }
}
