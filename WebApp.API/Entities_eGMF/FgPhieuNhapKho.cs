using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class FgPhieuNhapKho
{
    public long Nkid { get; set; }

    public string? SoPhieu { get; set; }

    public long? Kid { get; set; }

    public DateTime? NgayNhapKho { get; set; }

    public string? GhiChu { get; set; }

    public string? SoPhieuKeToan { get; set; }

    public string? TinhTrang { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public virtual ICollection<FgPhieuNhapKhoChiTiet> FgPhieuNhapKhoChiTiets { get; set; } = new List<FgPhieuNhapKhoChiTiet>();

    public virtual LibDanhSachKho? KidNavigation { get; set; }
}
