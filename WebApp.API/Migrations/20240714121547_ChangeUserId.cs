using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApp.API.Migrations
{
    /// <inheritdoc />
    public partial class ChangeUserId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserLines_AspNetUsers_UserId",
                table: "UserLines");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "UserLines",
                newName: "UserCode");

            migrationBuilder.RenameColumn(
                name: "LineId",
                table: "UserLines",
                newName: "LineCode");

            migrationBuilder.RenameIndex(
                name: "IX_UserLines_UserId",
                table: "UserLines",
                newName: "IX_UserLines_UserCode");

            migrationBuilder.AddForeignKey(
                name: "FK_UserLines_AspNetUsers_UserCode",
                table: "UserLines",
                column: "UserCode",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserLines_AspNetUsers_UserCode",
                table: "UserLines");

            migrationBuilder.RenameColumn(
                name: "UserCode",
                table: "UserLines",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "LineCode",
                table: "UserLines",
                newName: "LineId");

            migrationBuilder.RenameIndex(
                name: "IX_UserLines_UserCode",
                table: "UserLines",
                newName: "IX_UserLines_UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserLines_AspNetUsers_UserId",
                table: "UserLines",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
