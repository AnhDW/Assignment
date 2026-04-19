using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class RdChiTietPhieuDieuTiet
{
    public long ChiTietPhieuDieuTietId { get; set; }

    public long PhieuDieuTietId { get; set; }

    public long? Vtid { get; set; }

    public string? KiHieu { get; set; }

    public string? TenChiTiet { get; set; }

    public int? SoLuong { get; set; }

    public string? GhiChu { get; set; }

    public string? TenChungLoai { get; set; }

    public string? Item { get; set; }

    public string? DienGiai { get; set; }

    public string? MatVatTuGhep { get; set; }

    public string? QuyCach { get; set; }

    public string? CumChiTiet { get; set; }

    public bool? IsCatVien { get; set; }

    public int? Stt { get; set; }

    public string? CumCatVien { get; set; }

    public bool? IsGiaCongNgoai { get; set; }

    public bool? IsXaVai { get; set; }

    public string? MaChungLoaiTp { get; set; }

    public bool? ChiTietKiemThan { get; set; }

    public long? ChiTietPhieuDieuTietIdLocal { get; set; }

    public string? NhaMay { get; set; }

    public string? ChiTietKiemBtp { get; set; }

    public virtual RdPhieuDieuTiet PhieuDieuTiet { get; set; } = null!;
}
