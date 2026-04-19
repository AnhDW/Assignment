using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProNsclLuyke
{
    public string TenChuyen { get; set; } = null!;

    public string MaHang { get; set; } = null!;

    public string CumPo { get; set; } = null!;

    public int? LuyKeMayRa { get; set; }
}
