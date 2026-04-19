using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibDvtthanhPham
{
    public long Dvttpid { get; set; }

    public string? Dvt { get; set; }

    public string? MoTa { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }
}
