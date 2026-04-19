using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibXe
{
    public long Xid { get; set; }

    public string? SoXe { get; set; }

    public double? SoKhoiToiDa { get; set; }

    public string? DvtsoKhoi { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public double? SoKgToiDa { get; set; }
}
