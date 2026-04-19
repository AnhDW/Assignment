using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingPhieuHachToanBangKhaiBao
{
    public long Id { get; set; }

    public long? Dhid { get; set; }

    public string? LoaiNguyenLieu { get; set; }

    public string? Size { get; set; }

    public int? Sttsize { get; set; }

    public int? SoLopTraiToiDa { get; set; }

    public string? MaHang { get; set; }

    public string? Ponos { get; set; }
}
