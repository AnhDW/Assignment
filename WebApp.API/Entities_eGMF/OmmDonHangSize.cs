using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmDonHangSize
{
    public long Sid { get; set; }

    public int? Stt { get; set; }

    public string? TenSize { get; set; }

    public long? Dhid { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public double? SoKg { get; set; }

    public long? SidLocal { get; set; }

    public string? NhaMay { get; set; }

    public virtual OmmDonHang? Dh { get; set; }
}
