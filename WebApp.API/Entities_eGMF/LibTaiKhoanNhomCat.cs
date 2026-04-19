using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibTaiKhoanNhomCat
{
    public long Pncid { get; set; }

    public long? TaiKhoanId { get; set; }

    public long? NhomCatId { get; set; }

    public string? TenNhom { get; set; }

    public bool? IsCheck { get; set; }
}
