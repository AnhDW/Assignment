using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibShippingMark
{
    public long Smid { get; set; }

    public string? MaShipping { get; set; }

    public string? MoTa { get; set; }

    public string? TenNuoc { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }
}
