using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebApp.API.Migrations
{
    /// <inheritdoc />
    public partial class addColumnAssignment1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1b843244-dac5-47f8-a429-d43b8608e994");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "77f1b0ee-2484-4dad-8f3b-5623daecb181");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "c1abc6bc-92a3-4282-b2ed-1af5198d7ea3");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "e4e2bdee-a3ed-4f4b-8ae0-e5e15c816bea");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "f9f40f78-774d-42ee-9a2a-1d0cbbc8678b");

            migrationBuilder.AlterColumn<string>(
                name: "SoThe",
                table: "PhanCong1",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<Guid>(
                name: "SdcId",
                table: "PhanCong1",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SoThe",
                table: "AspNetUsers",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddUniqueConstraint(
                name: "AK_AspNetUsers_SoThe",
                table: "AspNetUsers",
                column: "SoThe");

            migrationBuilder.CreateIndex(
                name: "IX_PhanCong1_SoThe",
                table: "PhanCong1",
                column: "SoThe");

            migrationBuilder.AddForeignKey(
                name: "FK_PhanCong1_AspNetUsers_SoThe",
                table: "PhanCong1",
                column: "SoThe",
                principalTable: "AspNetUsers",
                principalColumn: "SoThe",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PhanCong1_AspNetUsers_SoThe",
                table: "PhanCong1");

            migrationBuilder.DropIndex(
                name: "IX_PhanCong1_SoThe",
                table: "PhanCong1");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_AspNetUsers_SoThe",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "SdcId",
                table: "PhanCong1");

            migrationBuilder.AlterColumn<string>(
                name: "SoThe",
                table: "PhanCong1",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "SoThe",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "AnhDaiDien", "SoThe", "ConcurrencyStamp", "Email", "EmailConfirmed", "HoTen", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "1b843244-dac5-47f8-a429-d43b8608e994", 0, "/images/05b96994-849f-4c8e-ba66-1617471b120e.png", "111111", "6da3d7a8-8121-4a37-a6f5-0e5223f1f93f", "hntan2000@gmail.com", false, "Tan Huynh", false, null, null, null, null, "123456789", false, "741582d6-905e-41f8-8f74-5208468bed12", false, null },
                    { "77f1b0ee-2484-4dad-8f3b-5623daecb181", 0, "/images/05b96994-849f-4c8e-ba66-1617471b120e.png", "222222", "e31072fc-d5d1-449c-a6f0-57e10cfc6a1a", "nvti@gmail.com", false, "Nguyễn Văn Tí", false, null, null, null, null, "987654321", false, "70ce0f58-fc92-4fa7-8eb6-e17c1cba63e5", false, null },
                    { "c1abc6bc-92a3-4282-b2ed-1af5198d7ea3", 0, "/images/05b96994-849f-4c8e-ba66-1617471b120e.png", "444444", "eb361767-008f-4f88-95ca-8339f03568bd", "dvan@gmail.com", false, "Đinh Văn An", false, null, null, null, null, "987654321", false, "fcff04ae-0b6e-40f1-ac4c-35de26618490", false, null },
                    { "e4e2bdee-a3ed-4f4b-8ae0-e5e15c816bea", 0, "/images/05b96994-849f-4c8e-ba66-1617471b120e.png", "333333", "0a33ad23-ec9c-4346-8a6f-3b9cd5093f2a", "nvteo@gmail.com", false, "Nguyễn Văn Tèo", false, null, null, null, null, "987654321", false, "b0185392-c450-4981-be2a-05809e4cf59e", false, null },
                    { "f9f40f78-774d-42ee-9a2a-1d0cbbc8678b", 0, "/images/05b96994-849f-4c8e-ba66-1617471b120e.png", "555555", "783cd24b-c8c5-4d59-a483-b4f7f7858de9", "nvthanh@gmail.com", false, "Nguyễn Văn Thành", false, null, null, null, null, "987654321", false, "391b0e2e-adc0-40db-aeb5-ea484db1f14b", false, null }
                });
        }
    }
}
