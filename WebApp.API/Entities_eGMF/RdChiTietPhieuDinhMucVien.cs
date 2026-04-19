using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class RdChiTietPhieuDinhMucVien
{
    public long ChiTietDinhMucVienId { get; set; }

    public long PhieuDinhMucVienId { get; set; }

    public long? Vtid { get; set; }

    public string? TenChungLoai { get; set; }

    public string? Item { get; set; }

    public string? DienGiai { get; set; }

    public string? TenChiTiet { get; set; }

    public string QuiCach { get; set; } = null!;

    public string? Size { get; set; }

    public double? ChieuDaiChiTiet { get; set; }

    public double? DauRaVao { get; set; }

    public double? CongDauRaVao5cm { get; set; }

    public string? SizeBq { get; set; }

    public int? SoLuong { get; set; }

    public double? TongChieuDaicm { get; set; }

    public string? GhiChu { get; set; }

    public string? CanhSoi { get; set; }

    public double? ToBan { get; set; }

    public bool? SuDungMoiNoi { get; set; }

    public double? SuDungMoiNoiValue { get; set; }

    public double? KhoVai { get; set; }

    public double? KhongSuDungMoiNoiValueLonHon { get; set; }

    public double? KhongSuDungMoiNoiValueNhoHon { get; set; }

    public double? Tb { get; set; }

    public virtual RdPhieuDinhMucVien PhieuDinhMucVien { get; set; } = null!;
}
