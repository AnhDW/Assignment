using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProMucTieuNgayCapNhatTay
{
    public long Id { get; set; }

    public string? Chuyen { get; set; }

    public DateOnly? Ngay { get; set; }

    public int? MucTieu { get; set; }
}
