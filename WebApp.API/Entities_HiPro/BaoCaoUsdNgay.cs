using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class BaoCaoUsdNgay
{
    public long Id { get; set; }

    public string? Chuyen { get; set; }

    public string? MaHang { get; set; }

    public int? MucTieu { get; set; }

    public int? MayTrongNgay { get; set; }

    public double? GiaTri { get; set; }

    public double? LuyKeNgay { get; set; }

    public double? PhanTramNgay { get; set; }

    public double? PhanTramLuyKeThang { get; set; }

    public int? Xuong { get; set; }

    public bool? IsActived { get; set; }

    public DateOnly? NgaySanXuat { get; set; }

    public long? IdKhsx { get; set; }
}
