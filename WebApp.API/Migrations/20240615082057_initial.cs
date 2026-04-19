using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebApp.API.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SoThe = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HoTen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AnhDaiDien = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Chuyen",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenChuyen = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chuyen", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CongDoan",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenCongDoan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CongDoan", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PhanHoi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdNguoiGui = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenNguoiGui = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IdNguoiNhan = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenNguoiNhan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NoiDung = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SenderDeleted = table.Column<bool>(type: "bit", nullable: false),
                    RecipientDeleted = table.Column<bool>(type: "bit", nullable: false),
                    NgayDoc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhanHoi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PhanHoi_AspNetUsers_IdNguoiGui",
                        column: x => x.IdNguoiGui,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhanHoi_AspNetUsers_IdNguoiNhan",
                        column: x => x.IdNguoiNhan,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Tram",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdChuyen = table.Column<int>(type: "int", nullable: false),
                    TenTram = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tram", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tram_Chuyen_IdChuyen",
                        column: x => x.IdChuyen,
                        principalTable: "Chuyen",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LichSuPhanCong",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdTram = table.Column<int>(type: "int", nullable: true),
                    IdCongDoan = table.Column<long>(type: "bigint", nullable: true),
                    IdLaoDong = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    SoGiay = table.Column<int>(type: "int", nullable: false),
                    SoLuong = table.Column<int>(type: "int", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichSuPhanCong", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LichSuPhanCong_AspNetUsers_IdLaoDong",
                        column: x => x.IdLaoDong,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LichSuPhanCong_CongDoan_IdCongDoan",
                        column: x => x.IdCongDoan,
                        principalTable: "CongDoan",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LichSuPhanCong_Tram_IdTram",
                        column: x => x.IdTram,
                        principalTable: "Tram",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PhanCong",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdTram = table.Column<int>(type: "int", nullable: true),
                    IdCongDoan = table.Column<long>(type: "bigint", nullable: true),
                    IdLaoDong = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    SoGiay = table.Column<int>(type: "int", nullable: false),
                    SoLuong = table.Column<int>(type: "int", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhanCong", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PhanCong_AspNetUsers_IdLaoDong",
                        column: x => x.IdLaoDong,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PhanCong_CongDoan_IdCongDoan",
                        column: x => x.IdCongDoan,
                        principalTable: "CongDoan",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PhanCong_Tram_IdTram",
                        column: x => x.IdTram,
                        principalTable: "Tram",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "AnhDaiDien", "SoThe", "ConcurrencyStamp", "Email", "EmailConfirmed", "HoTen", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "1b843244-dac5-47f8-a429-d43b8608e994", 0, "/images/05b96994-849f-4c8e-ba66-1617471b120e.png", "111111", "cce5fc97-02bc-4033-8d5f-b6ddbe21e3af", "hntan2000@gmail.com", false, "Tan Huynh", false, null, null, null, null, "123456789", false, "67dc1743-1839-47c0-a4b0-d91bf52d452a", false, null },
                    { "77f1b0ee-2484-4dad-8f3b-5623daecb181", 0, "/images/05b96994-849f-4c8e-ba66-1617471b120e.png", "222222", "bd9fca71-91e2-4fd2-8ecd-a14e09450644", "nvti@gmail.com", false, "Nguyễn Văn Tí", false, null, null, null, null, "987654321", false, "eb4ba3b9-8036-4004-86bb-901d92d0651a", false, null },
                    { "c1abc6bc-92a3-4282-b2ed-1af5198d7ea3", 0, "/images/05b96994-849f-4c8e-ba66-1617471b120e.png", "444444", "1d8f0b49-cd17-4fea-aeae-2b7633c8c31a", "dvan@gmail.com", false, "Đinh Văn An", false, null, null, null, null, "987654321", false, "74c888bc-2002-49d8-8621-0ab2b16101c2", false, null },
                    { "e4e2bdee-a3ed-4f4b-8ae0-e5e15c816bea", 0, "/images/05b96994-849f-4c8e-ba66-1617471b120e.png", "333333", "f72ed44d-5866-439a-a75b-737a8d3c2cfc", "nvteo@gmail.com", false, "Nguyễn Văn Tèo", false, null, null, null, null, "987654321", false, "508f318b-7203-42fe-90a5-3660dd174da2", false, null },
                    { "f9f40f78-774d-42ee-9a2a-1d0cbbc8678b", 0, "/images/05b96994-849f-4c8e-ba66-1617471b120e.png", "555555", "550b2a67-6893-4bec-83d5-94700e1f0bce", "nvthanh@gmail.com", false, "Nguyễn Văn Thành", false, null, null, null, null, "987654321", false, "6c468795-1eba-422c-bace-9535c893c659", false, null }
                });

            migrationBuilder.InsertData(
                table: "Chuyen",
                columns: new[] { "Id", "TenChuyen" },
                values: new object[,]
                {
                    { 1, "Chuyền 01" },
                    { 2, "Chuyền 02" },
                    { 3, "Chuyền 03" },
                    { 4, "Chuyền 04" },
                    { 5, "Chuyền 05" },
                    { 6, "Chuyền 06" },
                    { 7, "Chuyền 07" },
                    { 8, "Chuyền 08" }
                });

            migrationBuilder.InsertData(
                table: "CongDoan",
                columns: new[] { "Id", "MoTa", "TenCongDoan" },
                values: new object[,]
                {
                    { 1L, null, "Công đoạn 1" },
                    { 2L, null, "Công đoạn 2" },
                    { 3L, null, "Công đoạn 3" },
                    { 4L, null, "Công đoạn 4" },
                    { 5L, null, "Công đoạn 5" }
                });

            migrationBuilder.InsertData(
                table: "Tram",
                columns: new[] { "Id", "IdChuyen", "TenTram" },
                values: new object[,]
                {
                    { 1, 8, "Trạm 01" },
                    { 2, 8, "Trạm 02" },
                    { 3, 8, "Trạm 03" },
                    { 4, 8, "Trạm 04" },
                    { 5, 8, "Trạm 05" },
                    { 6, 8, "Trạm 06" },
                    { 7, 8, "Trạm 07" },
                    { 8, 8, "Trạm 08" },
                    { 9, 8, "Trạm 09" },
                    { 10, 8, "Trạm 10" },
                    { 11, 8, "Trạm 11" },
                    { 12, 8, "Trạm 12" },
                    { 13, 8, "Trạm 13" },
                    { 14, 8, "Trạm 14" },
                    { 15, 8, "Trạm 15" },
                    { 16, 8, "Trạm 16" },
                    { 17, 8, "Trạm 17" },
                    { 18, 8, "Trạm 18" },
                    { 19, 8, "Trạm 19" },
                    { 20, 8, "Trạm 10" },
                    { 21, 8, "Trạm 21" },
                    { 22, 8, "Trạm 22" },
                    { 23, 8, "Trạm 23" },
                    { 24, 8, "Trạm 24" },
                    { 25, 8, "Trạm 25" },
                    { 26, 8, "Trạm 26" },
                    { 27, 8, "Trạm 27" },
                    { 28, 8, "Trạm 28" },
                    { 29, 8, "Trạm 29" },
                    { 30, 8, "Trạm 20" },
                    { 31, 8, "Trạm 31" },
                    { 32, 8, "Trạm 32" },
                    { 33, 8, "Trạm 33" },
                    { 34, 8, "Trạm 34" },
                    { 35, 8, "Trạm 35" },
                    { 36, 8, "Trạm 36" },
                    { 37, 8, "Trạm 37" },
                    { 38, 8, "Trạm 38" },
                    { 39, 8, "Trạm 39" },
                    { 40, 8, "Trạm 30" },
                    { 41, 8, "Trạm 41" },
                    { 42, 8, "Trạm 42" },
                    { 43, 8, "Trạm 43" },
                    { 44, 8, "Trạm 44" },
                    { 45, 8, "Trạm 45" }
                });

            migrationBuilder.InsertData(
                table: "PhanCong",
                columns: new[] { "Id", "EndTime", "SoGiay", "IdCongDoan", "SoLuong", "StartTime", "IdTram", "IdLaoDong" },
                values: new object[,]
                {
                    { 1L, new DateTime(2024, 6, 15, 17, 30, 0, 0, DateTimeKind.Local), 0, 1L, 0, new DateTime(2024, 6, 15, 7, 30, 0, 0, DateTimeKind.Local), 1, null },
                    { 2L, new DateTime(2024, 6, 15, 17, 30, 0, 0, DateTimeKind.Local), 0, 2L, 0, new DateTime(2024, 6, 15, 7, 30, 0, 0, DateTimeKind.Local), 2, null },
                    { 3L, new DateTime(2024, 6, 15, 17, 30, 0, 0, DateTimeKind.Local), 0, 3L, 0, new DateTime(2024, 6, 15, 7, 30, 0, 0, DateTimeKind.Local), 3, null },
                    { 4L, new DateTime(2024, 6, 15, 17, 30, 0, 0, DateTimeKind.Local), 0, 4L, 0, new DateTime(2024, 6, 15, 7, 30, 0, 0, DateTimeKind.Local), 4, null },
                    { 5L, new DateTime(2024, 6, 15, 17, 30, 0, 0, DateTimeKind.Local), 0, 5L, 0, new DateTime(2024, 6, 15, 7, 30, 0, 0, DateTimeKind.Local), 5, null },
                    { 6L, new DateTime(2024, 6, 15, 17, 30, 0, 0, DateTimeKind.Local), 0, 1L, 0, new DateTime(2024, 6, 15, 7, 30, 0, 0, DateTimeKind.Local), 6, null },
                    { 7L, new DateTime(2024, 6, 15, 17, 30, 0, 0, DateTimeKind.Local), 0, 2L, 0, new DateTime(2024, 6, 15, 7, 30, 0, 0, DateTimeKind.Local), 7, null },
                    { 8L, new DateTime(2024, 6, 15, 17, 30, 0, 0, DateTimeKind.Local), 0, 3L, 0, new DateTime(2024, 6, 15, 7, 30, 0, 0, DateTimeKind.Local), 8, null },
                    { 9L, new DateTime(2024, 6, 15, 17, 30, 0, 0, DateTimeKind.Local), 0, 4L, 0, new DateTime(2024, 6, 15, 7, 30, 0, 0, DateTimeKind.Local), 9, null },
                    { 10L, new DateTime(2024, 6, 15, 17, 30, 0, 0, DateTimeKind.Local), 0, 5L, 0, new DateTime(2024, 6, 15, 7, 30, 0, 0, DateTimeKind.Local), 10, null },
                    { 11L, new DateTime(2024, 6, 15, 17, 30, 0, 0, DateTimeKind.Local), 0, 1L, 0, new DateTime(2024, 6, 15, 7, 30, 0, 0, DateTimeKind.Local), 11, null },
                    { 12L, new DateTime(2024, 6, 15, 17, 30, 0, 0, DateTimeKind.Local), 0, 2L, 0, new DateTime(2024, 6, 15, 7, 30, 0, 0, DateTimeKind.Local), 12, null },
                    { 13L, new DateTime(2024, 6, 15, 17, 30, 0, 0, DateTimeKind.Local), 0, 3L, 0, new DateTime(2024, 6, 15, 7, 30, 0, 0, DateTimeKind.Local), 13, null },
                    { 14L, new DateTime(2024, 6, 15, 17, 30, 0, 0, DateTimeKind.Local), 0, 4L, 0, new DateTime(2024, 6, 15, 7, 30, 0, 0, DateTimeKind.Local), 14, null },
                    { 15L, new DateTime(2024, 6, 15, 17, 30, 0, 0, DateTimeKind.Local), 0, 5L, 0, new DateTime(2024, 6, 15, 7, 30, 0, 0, DateTimeKind.Local), 15, null },
                    { 16L, new DateTime(2024, 6, 15, 17, 30, 0, 0, DateTimeKind.Local), 0, 1L, 0, new DateTime(2024, 6, 15, 7, 30, 0, 0, DateTimeKind.Local), 16, null },
                    { 17L, new DateTime(2024, 6, 15, 17, 30, 0, 0, DateTimeKind.Local), 0, 2L, 0, new DateTime(2024, 6, 15, 7, 30, 0, 0, DateTimeKind.Local), 17, null },
                    { 18L, new DateTime(2024, 6, 15, 17, 30, 0, 0, DateTimeKind.Local), 0, 3L, 0, new DateTime(2024, 6, 15, 7, 30, 0, 0, DateTimeKind.Local), 18, null },
                    { 19L, new DateTime(2024, 6, 15, 17, 30, 0, 0, DateTimeKind.Local), 0, 4L, 0, new DateTime(2024, 6, 15, 7, 30, 0, 0, DateTimeKind.Local), 19, null },
                    { 20L, new DateTime(2024, 6, 15, 17, 30, 0, 0, DateTimeKind.Local), 0, 5L, 0, new DateTime(2024, 6, 15, 7, 30, 0, 0, DateTimeKind.Local), 20, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuPhanCong_IdCongDoan",
                table: "LichSuPhanCong",
                column: "IdCongDoan");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuPhanCong_IdLaoDong",
                table: "LichSuPhanCong",
                column: "IdLaoDong");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuPhanCong_IdTram",
                table: "LichSuPhanCong",
                column: "IdTram");

            migrationBuilder.CreateIndex(
                name: "IX_PhanCong_IdCongDoan",
                table: "PhanCong",
                column: "IdCongDoan");

            migrationBuilder.CreateIndex(
                name: "IX_PhanCong_IdLaoDong",
                table: "PhanCong",
                column: "IdLaoDong");

            migrationBuilder.CreateIndex(
                name: "IX_PhanCong_IdTram",
                table: "PhanCong",
                column: "IdTram");

            migrationBuilder.CreateIndex(
                name: "IX_PhanHoi_IdNguoiGui",
                table: "PhanHoi",
                column: "IdNguoiGui");

            migrationBuilder.CreateIndex(
                name: "IX_PhanHoi_IdNguoiNhan",
                table: "PhanHoi",
                column: "IdNguoiNhan");

            migrationBuilder.CreateIndex(
                name: "IX_Tram_IdChuyen",
                table: "Tram",
                column: "IdChuyen");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "LichSuPhanCong");

            migrationBuilder.DropTable(
                name: "PhanCong");

            migrationBuilder.DropTable(
                name: "PhanHoi");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "CongDoan");

            migrationBuilder.DropTable(
                name: "Tram");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Chuyen");
        }
    }
}
