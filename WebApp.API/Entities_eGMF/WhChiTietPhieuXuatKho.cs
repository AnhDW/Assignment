using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhChiTietPhieuXuatKho
{
    public long ChiTietPhieuXuatKhoId { get; set; }

    public long? PhieuXuatKhoId { get; set; }

    public long? Vtid { get; set; }

    public double? SoLuongYeuCau { get; set; }

    public double? SoLuongThucXuat { get; set; }

    public string? Lot { get; set; }

    public virtual WhPhieuXuatKho? PhieuXuatKho { get; set; }
}
