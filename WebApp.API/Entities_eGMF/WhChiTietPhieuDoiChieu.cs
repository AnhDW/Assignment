using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhChiTietPhieuDoiChieu
{
    public long IdChiTiet { get; set; }

    public long? PhieuDoiChieuId { get; set; }

    public long? Vtid { get; set; }

    public string? MaChungLoai { get; set; }

    public string? Item { get; set; }

    public string? DienGiai { get; set; }

    public float? SoLuongDoiChieu { get; set; }

    public string? ChungTu { get; set; }

    public string? MaHang { get; set; }

    public string? NhomPo { get; set; }

    public long? Dhid { get; set; }

    public float? SoLuongGiamDinh { get; set; }

    public float? Thua { get; set; }

    public float? Thieu { get; set; }

    public virtual WhPhieuDoiChieu? PhieuDoiChieu { get; set; }
}
