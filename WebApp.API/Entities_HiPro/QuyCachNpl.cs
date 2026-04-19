using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class QuyCachNpl
{
    public long Id { get; set; }

    public string? TenNpl { get; set; }

    public string? MaNpl { get; set; }

    public string? NguoiTao { get; set; }

    public string? NgayTao { get; set; }

    public int? UserId { get; set; }
}
