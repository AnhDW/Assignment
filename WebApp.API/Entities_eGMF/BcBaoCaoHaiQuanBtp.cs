using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class BcBaoCaoHaiQuanBtp
{
    public long Id { get; set; }

    public DateTime? ThangBaoCao { get; set; }

    public string? TenKh { get; set; }

    public string? TenSanPham { get; set; }

    public string? MaHang { get; set; }

    public string? CumPo { get; set; }

    public string? Dvt { get; set; }

    public int? SoLuong { get; set; }

    public double? Slmet { get; set; }

    public double? Slyard { get; set; }

    public string? HinhThuc { get; set; }

    public string? Dvsx { get; set; }

    public string? NoiTon { get; set; }
}
