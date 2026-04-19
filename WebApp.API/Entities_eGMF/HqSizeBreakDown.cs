using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class HqSizeBreakDown
{
    public long Hqsid { get; set; }

    public long? Hqid { get; set; }

    public string? Size { get; set; }

    public int? SoLuong { get; set; }

    public long? NguoiTao { get; set; }

    public long? Tkid { get; set; }

    public string? TenNguoiTao { get; set; }

    public long? Nvid { get; set; }
}
