using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApp.API.Migrations
{
    /// <inheritdoc />
    public partial class RenameTblChat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PhanHoi_AspNetUsers_IdNguoiGui",
                table: "PhanHoi");

            migrationBuilder.DropForeignKey(
                name: "FK_PhanHoi_AspNetUsers_IdNguoiNhan",
                table: "PhanHoi");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PhanHoi",
                table: "PhanHoi");

            migrationBuilder.RenameTable(
                name: "PhanHoi",
                newName: "TraoDoi");

            migrationBuilder.RenameIndex(
                name: "IX_PhanHoi_IdNguoiNhan",
                table: "TraoDoi",
                newName: "IX_TraoDoi_IdNguoiNhan");

            migrationBuilder.RenameIndex(
                name: "IX_PhanHoi_IdNguoiGui",
                table: "TraoDoi",
                newName: "IX_TraoDoi_IdNguoiGui");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TraoDoi",
                table: "TraoDoi",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TraoDoi_AspNetUsers_IdNguoiGui",
                table: "TraoDoi",
                column: "IdNguoiGui",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TraoDoi_AspNetUsers_IdNguoiNhan",
                table: "TraoDoi",
                column: "IdNguoiNhan",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TraoDoi_AspNetUsers_IdNguoiGui",
                table: "TraoDoi");

            migrationBuilder.DropForeignKey(
                name: "FK_TraoDoi_AspNetUsers_IdNguoiNhan",
                table: "TraoDoi");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TraoDoi",
                table: "TraoDoi");

            migrationBuilder.RenameTable(
                name: "TraoDoi",
                newName: "PhanHoi");

            migrationBuilder.RenameIndex(
                name: "IX_TraoDoi_IdNguoiNhan",
                table: "PhanHoi",
                newName: "IX_PhanHoi_IdNguoiNhan");

            migrationBuilder.RenameIndex(
                name: "IX_TraoDoi_IdNguoiGui",
                table: "PhanHoi",
                newName: "IX_PhanHoi_IdNguoiGui");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PhanHoi",
                table: "PhanHoi",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PhanHoi_AspNetUsers_IdNguoiGui",
                table: "PhanHoi",
                column: "IdNguoiGui",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PhanHoi_AspNetUsers_IdNguoiNhan",
                table: "PhanHoi",
                column: "IdNguoiNhan",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
