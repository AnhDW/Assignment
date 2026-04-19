using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LogisticGiaonhanChitiet
{
    public long IdgiaoNhanCt { get; set; }

    public long? IdgiaoNhan { get; set; }

    public string? ChungTu { get; set; }

    public string? MaHang { get; set; }

    public int? SoCay { get; set; }

    public int? SoKien { get; set; }

    public string? GhiChu { get; set; }
}
