using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingPhieuHoachToanMau
{
    public long IdMau { get; set; }

    public string? MauSanPham { get; set; }

    public int? SoLuong { get; set; }

    public long? PhieuHoachToanId { get; set; }

    public long? Poid { get; set; }

    public string? NuocXuat { get; set; }

    public int? SoLop { get; set; }

    public string? Poids { get; set; }

    public string? Ponos { get; set; }

    public bool? IsGop { get; set; }

    public string? ToneMau { get; set; }

    public virtual CuttingPhieuHoachToan? PhieuHoachToan { get; set; }
}
