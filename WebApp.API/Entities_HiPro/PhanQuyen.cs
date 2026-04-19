using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class PhanQuyen
{
    public int Id { get; set; }

    public string? TenNut { get; set; }

    public string? TaiKhoan { get; set; }

    public string? GhiChu { get; set; }
}
