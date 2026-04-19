using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class RdBangmauFile
{
    public long BangMauId { get; set; }

    public string? SoPhieu { get; set; }

    public long? Dhid { get; set; }

    public string? CumPo { get; set; }

    public DateTime? NgayTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public string? LoaiBangMau { get; set; }
}
