using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibViTriNpl
{
    public long Vtplid { get; set; }

    public string? TenViTri { get; set; }

    public string? TenTiengAnh { get; set; }

    public string? MaViTri { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public long? Tkid { get; set; }

    public long? Nvid { get; set; }
}
