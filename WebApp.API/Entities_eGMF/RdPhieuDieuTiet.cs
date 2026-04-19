using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class RdPhieuDieuTiet
{
    public long PhieuDieuTietId { get; set; }

    public string? SoPhieu { get; set; }

    public string? MaHang { get; set; }

    public long? Dhid { get; set; }

    public string? Rap { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public long? Tkid { get; set; }

    public string? TinhTrang { get; set; }

    public string? GhiChu1 { get; set; }

    public string? GhiChu2 { get; set; }

    public string? GhiChu3 { get; set; }

    public long? PhieuDieuTietIdLocal { get; set; }

    public string? NhaMay { get; set; }

    public virtual ICollection<RdChiTietPhieuDieuTiet> RdChiTietPhieuDieuTiets { get; set; } = new List<RdChiTietPhieuDieuTiet>();
}
