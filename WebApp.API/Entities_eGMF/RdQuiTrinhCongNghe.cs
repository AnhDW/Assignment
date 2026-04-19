using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class RdQuiTrinhCongNghe
{
    public long Qtid { get; set; }

    public string? MaHang { get; set; }

    public long? Dhid { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public long? Tkid { get; set; }

    public string? TinhTrang { get; set; }

    public string? GhiChu1 { get; set; }

    public int? Version { get; set; }

    public string? Nhom { get; set; }

    public bool? CongDoanThenChot { get; set; }

    public bool? CumVongNgoai { get; set; }

    public bool? Mica { get; set; }

    public virtual ICollection<RdChiTietQuiTrinhCongNghe> RdChiTietQuiTrinhCongNghes { get; set; } = new List<RdChiTietQuiTrinhCongNghe>();
}
