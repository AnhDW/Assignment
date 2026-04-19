using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProGioLamViec
{
    public long Id { get; set; }

    public DateTime GioBatDau { get; set; }

    public DateTime GioKetThuc { get; set; }

    public string? GioLam { get; set; }

    public int? ThoiGian { get; set; }

    public string? CaptionTv { get; set; }

    public Guid? OidMapping { get; set; }

    public string? ThoiGianBatDau { get; set; }

    public string? ThoiGianKetthuc { get; set; }

    public int? SoGiayLamViec { get; set; }

    public string? Chuyen { get; set; }

    public bool? ThuBay { get; set; }
}
