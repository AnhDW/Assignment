using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingKhoBtpNhapKhac
{
    public long Id { get; set; }

    public long? NhomCatId { get; set; }

    public long? Dhid { get; set; }

    public string? MaHang { get; set; }

    public string? Po { get; set; }

    public string? Poid { get; set; }

    public DateTime? NgayNhap { get; set; }

    public long? NhaMayKhacId { get; set; }

    public long? NhomCatKhacId { get; set; }

    public string? KyHieu { get; set; }

    public string? TenSize { get; set; }

    public int? SoLuong { get; set; }

    public string? Tone { get; set; }

    public string? MauSanPham { get; set; }

    public string? GhiChu { get; set; }

    public string? TenChungLoai { get; set; }
}
