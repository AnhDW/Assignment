using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApp.API.Migrations.HiTimeSheet
{
    /// <inheritdoc />
    public partial class AddTblVt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HrNhanVienChamCongHangNgays",
                columns: table => new
                {
                    SoThe = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NgayThang = table.Column<DateOnly>(type: "date", nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GioVao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GioRa = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LeaveCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GioVaoChuan = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GioRaChuan = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VaoTre = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    RaSom = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TinhTrangXetDuyet = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DaNopGiay = table.Column<bool>(type: "bit", nullable: true),
                    LinkGiay = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhongBanId = table.Column<int>(type: "int", nullable: true),
                    TangCa = table.Column<int>(type: "int", nullable: true),
                    Ncn = table.Column<double>(type: "float", nullable: true),
                    Tt7 = table.Column<double>(type: "float", nullable: true),
                    SoPhutNghiGiaiLao = table.Column<int>(type: "int", nullable: true),
                    NgayXacNhan = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsXacNhan = table.Column<bool>(type: "bit", nullable: true),
                    PhanHoi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsYeuCauPhanHoi = table.Column<bool>(type: "bit", nullable: true),
                    IsBaoVe = table.Column<bool>(type: "bit", nullable: true),
                    IsCa3 = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HrNhanVienChamCongHangNgays", x => new { x.SoThe, x.NgayThang });
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HrNhanVienChamCongHangNgays");

        }
    }
}
