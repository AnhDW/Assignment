using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApp.API.Migrations
{
    /// <inheritdoc />
    public partial class addDateColEmployeeScan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProductCode",
                table: "IpLines");

            migrationBuilder.AddColumn<DateTime>(
                name: "Date",
                table: "EmployeeScans",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Date",
                table: "EmployeeScans");

            migrationBuilder.AddColumn<string>(
                name: "ProductCode",
                table: "IpLines",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
