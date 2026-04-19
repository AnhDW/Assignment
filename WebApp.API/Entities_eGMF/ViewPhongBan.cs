using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class ViewPhongBan
{
    public long PhongBanId { get; set; }

    public string? MaPhongBan { get; set; }

    public string? TenPhongBan { get; set; }

    public long? PhuTrachId { get; set; }

    public string TenNguoiPhuTrach { get; set; } = null!;
}
