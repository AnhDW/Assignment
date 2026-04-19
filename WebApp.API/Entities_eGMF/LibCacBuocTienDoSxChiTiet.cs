using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibCacBuocTienDoSxChiTiet
{
    public long Ctbid { get; set; }

    public string? TenChiTiet { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public long? Bcbid { get; set; }

    public virtual LibCacBuocTienDoSx? Bcb { get; set; }
}
