using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmLenhCapPhatChiTiet
{
    public long Lcpctid { get; set; }

    public long? Lcpid { get; set; }

    public string? MaVatTu { get; set; }

    public int? SoLuong { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public long? Tkid { get; set; }

    public DateTime? NgayTao { get; set; }
}
