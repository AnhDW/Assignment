using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibThanhPhan
{
    public long Tpid { get; set; }

    public string? ThanhPhan { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public string? Mvt { get; set; }

    public string? Tvt { get; set; }
}
