using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibNguyenPhuLieuChiTiet
{
    public long Nplctid { get; set; }

    public long? Nplcha { get; set; }

    public long? Nplcon { get; set; }

    public long? Dhid { get; set; }

    public string? TenNplcha { get; set; }

    public bool? IsCheck { get; set; }
}
