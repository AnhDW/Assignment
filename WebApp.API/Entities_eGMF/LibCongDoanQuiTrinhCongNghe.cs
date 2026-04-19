using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibCongDoanQuiTrinhCongNghe
{
    public string MaCd { get; set; } = null!;

    public string? TenCongDoan { get; set; }

    public int? CapBacCongDoan { get; set; }

    public int? ThoiGianCongNghe { get; set; }

    public string? MaNhomCd { get; set; }
}
