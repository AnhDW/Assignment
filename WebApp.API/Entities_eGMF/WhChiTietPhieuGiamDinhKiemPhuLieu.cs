using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhChiTietPhieuGiamDinhKiemPhuLieu
{
    public long Id { get; set; }

    public long? Ctpgdid { get; set; }

    public string? MaLoi { get; set; }

    public double? SoLuongLoi { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? ThoiGian { get; set; }

    public virtual WhChiTietPhieuGiamDinh? Ctpgd { get; set; }
}
