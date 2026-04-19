using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class FgPhieuXuatKhoLog
{
    public long Id { get; set; }

    public DateTime? ThoiGian { get; set; }

    public string? NoiDung { get; set; }

    public string? SoPhieuXuat { get; set; }

    public string? Barcode { get; set; }
}
