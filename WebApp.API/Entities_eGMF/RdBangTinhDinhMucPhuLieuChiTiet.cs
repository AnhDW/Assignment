using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class RdBangTinhDinhMucPhuLieuChiTiet
{
    public long ChiTietId { get; set; }

    public long? PhieuId { get; set; }

    public string? MaChungLoai { get; set; }

    public string? TenChungLoai { get; set; }

    public string? ViTriSuDung { get; set; }

    public string? QuiCach { get; set; }

    public string? Size { get; set; }

    public string? Dvt { get; set; }

    public double? ChieuDaiChiTiet { get; set; }

    public double? PhanTramCoRut { get; set; }

    public double? ChieuDaiChiTietCoPhanTram { get; set; }

    public int? SoLuongChiTiet { get; set; }

    public double? DinhMucThucTe { get; set; }

    public double? QuyDoiMrt { get; set; }

    public double? QuyDoiSoi { get; set; }

    public string? GhiChu { get; set; }

    public string? Item { get; set; }

    public virtual RdPhieuTinhDinhMucPhuLieu? Phieu { get; set; }
}
