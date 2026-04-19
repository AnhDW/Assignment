using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhPhieuXuatKhoKhacChiTiet
{
    public long ChiTietId { get; set; }

    public long? PhieuXuatKhoKhacId { get; set; }

    public string? DienGiai { get; set; }

    public string? Dvt { get; set; }

    public double? SoLuongYeuCau { get; set; }

    public double? SoLuongXuat { get; set; }

    public string? GhiChu { get; set; }

    public long? CayId { get; set; }

    public string? Barcode { get; set; }

    public long? Dhid { get; set; }

    public long? Vtid { get; set; }

    public virtual WhPhieuXuatKhoKhac? PhieuXuatKhoKhac { get; set; }
}
