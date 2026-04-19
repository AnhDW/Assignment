using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibThuVienLoi
{
    public long Lid { get; set; }

    public string? LoaiNpl { get; set; }

    public string? MaLoi { get; set; }

    public string? TenLoi { get; set; }

    public string? MoTa { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }
}
