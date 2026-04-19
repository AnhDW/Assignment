using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibThungCarton
{
    public long Id { get; set; }

    public string? MaThung { get; set; }

    public double? SoKg { get; set; }

    public long? Khid { get; set; }

    public DateTime? NgayNhapHang { get; set; }
}
