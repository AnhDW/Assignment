using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class TcTieuChuan
{
    public long IdtieuChuan { get; set; }

    public string? NoiDung { get; set; }

    public float? Diem { get; set; }

    public string? MaTieuChuan { get; set; }

    public long? IdloaiTieuChuan { get; set; }
}
