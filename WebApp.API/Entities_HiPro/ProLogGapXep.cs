using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProLogGapXep
{
    public long Id { get; set; }

    public string? TenChuyen { get; set; }

    public int? SoLuong { get; set; }

    public DateTime? ThoiDiem { get; set; }

    public string? Caption { get; set; }

    public long? IdNscl { get; set; }
}
