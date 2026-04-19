using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibNuocXuat
{
    public long Nxid { get; set; }

    public string? NuocXuat { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public string? KhuVuc { get; set; }

    public double? Lat { get; set; }

    public double? Lng { get; set; }
}
