using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmLenhCapPhat
{
    public long Lcpid { get; set; }

    public string? SoLcp { get; set; }

    public long? Dhid { get; set; }

    public string? GhiChu { get; set; }

    public int? SoLuong { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public bool? TinhTrang { get; set; }

    public virtual OmmDonHang? Dh { get; set; }
}
