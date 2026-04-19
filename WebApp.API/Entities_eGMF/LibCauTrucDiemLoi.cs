using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibCauTrucDiemLoi
{
    public long Did { get; set; }

    public string? DienGiai { get; set; }

    public int? SoDiem { get; set; }

    public string? MoTa { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }
}
