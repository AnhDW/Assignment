using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApp.API.Migrations
{
    /// <inheritdoc />
    public partial class ChangePrincipalKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserLines_AspNetUsers_UserCode",
                table: "UserLines");

            migrationBuilder.AddForeignKey(
                name: "FK_UserLines_AspNetUsers_UserCode",
                table: "UserLines",
                column: "UserCode",
                principalTable: "AspNetUsers",
                principalColumn: "SoThe",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserLines_AspNetUsers_UserCode",
                table: "UserLines");

            migrationBuilder.AddForeignKey(
                name: "FK_UserLines_AspNetUsers_UserCode",
                table: "UserLines",
                column: "UserCode",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
