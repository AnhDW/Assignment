using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class RdPhieuDinhMucChiChiTiet
{
    public long ChiTietId { get; set; }

    public long? PhieuId { get; set; }

    public string? MaChungLoai { get; set; }

    public string? TenChungLoai { get; set; }

    public string? Item { get; set; }

    public string? MaChungLoaiPhoi { get; set; }

    public string? TenChungLoaiPhoi { get; set; }

    public double? DinhMucThucTe { get; set; }

    public string? GhiChu { get; set; }

    public virtual RdPhieuDinhMucChi? Phieu { get; set; }
}
