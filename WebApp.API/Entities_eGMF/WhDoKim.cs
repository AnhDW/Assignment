using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhDoKim
{
    public long DoKimNplid { get; set; }

    public string? TenXiNghiep { get; set; }

    public string? SoMay { get; set; }

    public string? TenNguoiKiem { get; set; }

    public string? MaHang { get; set; }

    public string? StyleNo { get; set; }

    public string? ReportNo { get; set; }

    public long? Dhid { get; set; }

    public string? NuocXuat { get; set; }

    public string? CumPo { get; set; }

    public bool? DongBo1SanPham { get; set; }

    public string? TenMay { get; set; }

    public virtual ICollection<WhDoKimChiTiet> WhDoKimChiTiets { get; set; } = new List<WhDoKimChiTiet>();
}
