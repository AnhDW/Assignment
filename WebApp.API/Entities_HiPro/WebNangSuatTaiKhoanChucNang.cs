using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class WebNangSuatTaiKhoanChucNang
{
    public long Id { get; set; }

    public string? TaiKhoan { get; set; }

    public string? ChucNang { get; set; }
}
