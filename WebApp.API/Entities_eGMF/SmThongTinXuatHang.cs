using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class SmThongTinXuatHang
{
    public long Smid { get; set; }

    public string? MaHangXuat { get; set; }

    public string? MaHangPhu { get; set; }

    public string? Inv { get; set; }

    public string? Po { get; set; }

    public int? SoLuong { get; set; }

    public int? SoKien { get; set; }

    public double? SoKg { get; set; }

    public double? SoKhoi { get; set; }

    public string? ThiTruong { get; set; }

    public string? NoiDongHang { get; set; }

    public string? BookingNo { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public string? SoXe { get; set; }

    public DateOnly? NgayXuat { get; set; }

    public string? SoSeal { get; set; }

    public string? GhiChu { get; set; }

    public string? TinhTrang { get; set; }

    public string? GhiChuXe { get; set; }

    public int? Stt { get; set; }

    public string? SoPhieuXuat { get; set; }

    public int? Chuyen { get; set; }
}
