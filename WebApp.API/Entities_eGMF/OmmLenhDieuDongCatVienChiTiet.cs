using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmLenhDieuDongCatVienChiTiet
{
    public long ChiTietId { get; set; }

    public long? LenhDieuDongVienId { get; set; }

    public long? Vtid { get; set; }

    public string? Item { get; set; }

    public string? DienGiai { get; set; }

    public string? Dvt { get; set; }

    public double? DinhMucVien { get; set; }

    public int? SoLuongSanPham { get; set; }

    public double? SoLuongVatTu { get; set; }

    public string? GhiChu { get; set; }

    public string? CanhSoi { get; set; }

    public double? ToBan { get; set; }

    public bool? SuDungMoiNoi { get; set; }

    public string? Lot { get; set; }

    public string? TenChungLoai { get; set; }

    public double? PhanTram { get; set; }

    public double? SoLuongVatTu2 { get; set; }

    public virtual OmmLenhDieuDongCatVien? LenhDieuDongVien { get; set; }
}
