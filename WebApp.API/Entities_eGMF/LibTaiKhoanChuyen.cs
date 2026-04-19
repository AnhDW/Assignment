using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibTaiKhoanChuyen
{
    public long Pqcid { get; set; }

    public long? ChuyenId { get; set; }

    public string? TenChuyen { get; set; }

    public long? TaiKhoanId { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public long? Tkid { get; set; }

    public bool? IsCheck { get; set; }

    public bool? ToTruong { get; set; }

    public bool? Qa { get; set; }

    public virtual LibCumChuyen? Chuyen { get; set; }
}
