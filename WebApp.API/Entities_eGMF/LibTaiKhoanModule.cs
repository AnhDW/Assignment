using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibTaiKhoanModule
{
    public long Mtkid { get; set; }

    public long? Tkid { get; set; }

    public long? Mid { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public virtual SysModule? MidNavigation { get; set; }

    public virtual LibTaiKhoan? Tk { get; set; }
}
