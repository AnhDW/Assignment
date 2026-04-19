using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibViTriKiemVai
{
    public long Vtid { get; set; }

    public string? MaViTri { get; set; }

    public string? TenViTri { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public bool? IsActive { get; set; }
}
