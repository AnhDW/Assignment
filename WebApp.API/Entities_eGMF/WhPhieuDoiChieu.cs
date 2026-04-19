using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhPhieuDoiChieu
{
    public long PhieuDoiChieuId { get; set; }

    public DateOnly? NgayThang { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public long? Tkid { get; set; }

    public string? SoPhieu { get; set; }

    public string? MaKho { get; set; }

    public virtual ICollection<WhChiTietPhieuDoiChieu> WhChiTietPhieuDoiChieus { get; set; } = new List<WhChiTietPhieuDoiChieu>();
}
