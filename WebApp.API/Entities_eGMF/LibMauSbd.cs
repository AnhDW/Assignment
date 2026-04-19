using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibMauSbd
{
    public long Mid { get; set; }

    public string? TenMau { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }
}
