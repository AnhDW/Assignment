using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingKhoBtp
{
    public long Id { get; set; }

    public DateTime? ThangBaoCao { get; set; }

    public string? TenChungLoai { get; set; }

    public string? Po { get; set; }

    public string? MaHang { get; set; }

    public string? Poid { get; set; }

    public long? Dhid { get; set; }

    public int? TonDau { get; set; }

    public int? NhapTk { get; set; }

    public int? NhapKhac { get; set; }

    public int? TongNhap { get; set; }

    public int? XuatMayRa { get; set; }

    public int? XuatKhac { get; set; }

    public int? TongXuat { get; set; }

    public int? TonCuoi { get; set; }

    public string? GhiChu { get; set; }

    public virtual OmmDonHang? Dh { get; set; }
}
