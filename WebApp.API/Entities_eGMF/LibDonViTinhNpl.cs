using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibDonViTinhNpl
{
    public long Dvtid { get; set; }

    public string? TenDvt { get; set; }

    public string? MoTa { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public bool? IsCheckKt { get; set; }
}
