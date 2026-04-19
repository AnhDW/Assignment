using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class SysModule
{
    public long Mid { get; set; }

    public string? TenModule { get; set; }

    public string? TenNut { get; set; }

    public virtual ICollection<LibTaiKhoanModule> LibTaiKhoanModules { get; set; } = new List<LibTaiKhoanModule>();
}
