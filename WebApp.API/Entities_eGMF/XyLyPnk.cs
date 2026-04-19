using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class XyLyPnk
{
    public int Id { get; set; }

    public string? MaPhieu { get; set; }

    public DateOnly? NgayNhap { get; set; }

    public DateOnly? NgayChuyen { get; set; }
}
