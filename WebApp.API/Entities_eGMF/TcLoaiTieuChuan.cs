using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class TcLoaiTieuChuan
{
    public long IdloaiTieuChuan { get; set; }

    public string? TenVietTat { get; set; }

    public string? TenDayDu { get; set; }

    public string? MaLoaiTieuChuan { get; set; }
}
