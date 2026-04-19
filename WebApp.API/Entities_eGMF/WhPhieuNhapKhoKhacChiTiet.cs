using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhPhieuNhapKhoKhacChiTiet
{
    public long ChiTietPhieuNhapKhoId { get; set; }

    public long? PhieuNhapKhoKhacId { get; set; }

    public string? DienGiai { get; set; }

    public string? Dvt { get; set; }

    public double? SoLuongNhap { get; set; }

    public string? GhiChu { get; set; }

    public long? Vtid { get; set; }

    public long? CayId { get; set; }

    public string? MaCay { get; set; }

    public string? MaHang { get; set; }

    public string? CumPo { get; set; }

    public long? Dhid { get; set; }

    public string? MaNpl { get; set; }

    public virtual WhPhieuNhapKhoKhac? PhieuNhapKhoKhac { get; set; }
}
