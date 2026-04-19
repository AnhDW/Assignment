using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingPhieuHachToanThayThan
{
    public long Id { get; set; }

    public long IdPhieuHachToan { get; set; }

    public string? SoPhieu { get; set; }

    public string? MaHang { get; set; }

    public string? Poids { get; set; }

    public string? Ponos { get; set; }

    public string? MauSanPham { get; set; }

    public long? Tkid { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }
}
