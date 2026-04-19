using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class ADanhmucnguyenlieuBchaiquanNew1
{
    public long Vtid { get; set; }

    public long? Dhid { get; set; }

    public string MaHang { get; set; } = null!;

    public string CumPo { get; set; } = null!;

    public string? LoaiHopDong { get; set; }

    public string? MaHhkeToan { get; set; }

    public string? DienGiai { get; set; }
}
