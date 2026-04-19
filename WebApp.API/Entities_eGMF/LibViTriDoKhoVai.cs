using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibViTriDoKhoVai
{
    public long Id { get; set; }

    public string? TenViTri { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? NguoiTao { get; set; }

    public long? Tkid { get; set; }
}
