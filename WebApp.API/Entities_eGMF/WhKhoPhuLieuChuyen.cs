using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhKhoPhuLieuChuyen
{
    public long Id { get; set; }

    public long CayId { get; set; }

    public long? Ctpgdid { get; set; }

    public long? ChiTietPhieuSoanHangId { get; set; }

    public string? MaCay { get; set; }

    public float? Sl { get; set; }

    public long? Tkid { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? NguoiTao { get; set; }

    public string? MaHangPo { get; set; }

    public string? MaRo { get; set; }

    public double? SoLuongXuat { get; set; }

    public string? MaSoKien { get; set; }

    public string? MaCayCu { get; set; }

    public float? SoLuongHachToan { get; set; }

    public double? PhanTram { get; set; }

    public long? DhidGoc { get; set; }

    public string? NhomPogoc { get; set; }

    public string? MaHangGoc { get; set; }

    public string? TenNplgoc { get; set; }
}
