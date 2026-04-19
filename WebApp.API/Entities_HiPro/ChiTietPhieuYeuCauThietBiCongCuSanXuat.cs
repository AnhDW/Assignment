using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ChiTietPhieuYeuCauThietBiCongCuSanXuat
{
    public long Id { get; set; }

    public long? IdPhieu { get; set; }

    public string? ThietBi { get; set; }

    public int? SoLuongTrenSdc { get; set; }

    public int? SoLuongXuongCo { get; set; }

    public int? SoLuongMayCap { get; set; }

    public int? SoLuongMayTra { get; set; }

    public DateTime? NgayKhoCdxacNhanCap { get; set; }

    public int? TongSoLuongKim { get; set; }

    public int? SoLuongKimTra { get; set; }

    public int? SoLuongKimNhan { get; set; }

    public string? CongCu { get; set; }

    public int? SoLuongCan { get; set; }

    public DateTime? NgayTao { get; set; }

    public string? NguoiTao { get; set; }

    public long? IdQuyCachThietBi { get; set; }

    public long? IdQuyCachCongCu { get; set; }

    public long? IdChiTietPhieuMaHangTruoc { get; set; }

    public int? SoLuongKimSize { get; set; }
}
