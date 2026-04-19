using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibNhomCat
{
    public long NhomCatId { get; set; }

    public string? TenNhom { get; set; }

    public long? XiNghiepId { get; set; }

    public string? MaKeToan { get; set; }
}
