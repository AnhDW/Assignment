using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhChiTietPhieuGiamDinhCay
{
    public long CayId { get; set; }

    public long? Ctpgdid { get; set; }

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

    public bool? DuocCap { get; set; }

    public bool? XuLy { get; set; }

    public double? SoLuongXuatCu { get; set; }

    public decimal? SoYard { get; set; }

    public decimal? SoMet { get; set; }

    public string? SoToKhai { get; set; }

    public DateOnly? NgayToKhai { get; set; }

    public decimal? SoGross { get; set; }

    public virtual WhChiTietPhieuGiamDinh? Ctpgd { get; set; }
}
