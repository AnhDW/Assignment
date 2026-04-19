using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApp.API.Migrations
{
    /// <inheritdoc />
    public partial class clearTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LichSuPhanCong");

            migrationBuilder.DropTable(
                name: "PhanCong");

            migrationBuilder.DropTable(
                name: "CongDoan");

            migrationBuilder.DropTable(
                name: "Tram");

            migrationBuilder.DropTable(
                name: "Chuyen");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenCongDoan = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CongDoan", x => x.Id);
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
                    IdCongDoan = table.Column<long>(type: "bigint", nullable: true),
                    IdTram = table.Column<int>(type: "int", nullable: true),
                    IdLaoDong = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SoGiay = table.Column<int>(type: "int", nullable: false),
                    SoLuong = table.Column<int>(type: "int", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false)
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
                    IdCongDoan = table.Column<long>(type: "bigint", nullable: true),
                    IdTram = table.Column<int>(type: "int", nullable: true),
                    IdLaoDong = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SoGiay = table.Column<int>(type: "int", nullable: false),
                    SoLuong = table.Column<int>(type: "int", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false)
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
                name: "IX_Tram_IdChuyen",
                table: "Tram",
                column: "IdChuyen");
        }
    }
}
