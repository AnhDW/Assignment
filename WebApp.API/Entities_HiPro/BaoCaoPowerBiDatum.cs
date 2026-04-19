using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class BaoCaoPowerBiDatum
{
    public long Id { get; set; }

    public DateTime? NgayThang { get; set; }

    public string? Chuyen { get; set; }

    public int? KiHieu { get; set; }

    public int? LaoDongSdc { get; set; }

    public int? LaoDongGapUi { get; set; }

    public string? KhachHang { get; set; }

    public string? MaHang { get; set; }

    public double? FtySam { get; set; }

    public int? NangSuat { get; set; }

    public int? ThoiGianLamViec { get; set; }

    public double? CusSam { get; set; }

    public DateTime? BatDau { get; set; }

    public DateTime? KetThuc { get; set; }

    public double? DinhMuc { get; set; }

    public double? DonGia { get; set; }

    public double? Usdngay { get; set; }
}
