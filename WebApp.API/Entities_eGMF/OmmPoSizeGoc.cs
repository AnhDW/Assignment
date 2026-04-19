using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmPoSizeGoc
{
    public long Tsid { get; set; }

    public string? TenSize { get; set; }

    public int? Stt { get; set; }

    public long? Poid { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }
}
