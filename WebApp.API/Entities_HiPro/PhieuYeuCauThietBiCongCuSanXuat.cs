using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class PhieuYeuCauThietBiCongCuSanXuat
{
    public long Id { get; set; }

    public Guid? OidSoDoChuyen { get; set; }

    public DateTime? NgayDat { get; set; }

    public string? MaHang { get; set; }

    public string? Chuyen { get; set; }

    public string? GhiChu { get; set; }

    public DateTime? NgayTao { get; set; }

    public string? NguoiTao { get; set; }

    public string? CoDien { get; set; }

    public DateTime? NgayGiao { get; set; }

    public string? NguoiLamSdc { get; set; }

    public int? KhoaPhieu { get; set; }

    public DateTime? NgayCdxacNhan { get; set; }

    public string? TenCdxacNhan { get; set; }

    public long? IdPhieuMaHangTruoc { get; set; }

    public DateTime? NgayKhoaPhieu { get; set; }
}
