using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmPoChuanBiSanXuatCt
{
    public long Pobctid { get; set; }

    public long? Pobid { get; set; }

    public string? TenBuocCt { get; set; }

    public DateTime? NgayHoanThanh { get; set; }

    public bool? IsCheck { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public int? HoanThanh { get; set; }

    public long? Ctbid { get; set; }
}
