using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class FgPhieuXuatKhoMaHang
{
    public long Ctxid { get; set; }

    public long? Xkid { get; set; }

    public long? Pklid { get; set; }

    public string? MaHang { get; set; }

    public string? MaHangCum { get; set; }

    public int? SoLuongChungTu { get; set; }

    public string? TenChuyen { get; set; }

    public long? ChuyenId { get; set; }

    public long? Khtid { get; set; }

    public string? Dvt { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public string? MaHangPhu { get; set; }

    public int? SoLuongThucTe { get; set; }

    public int? SoKien { get; set; }

    public string? NoiDongHang { get; set; }

    public long? Xhid { get; set; }

    public string? Inv { get; set; }

    public string? MaHangXuat { get; set; }

    public string? Pono { get; set; }

    public long? Smid { get; set; }

    public virtual ICollection<FgPhieuXuatKhoChiTietCurr> FgPhieuXuatKhoChiTietCurrs { get; set; } = new List<FgPhieuXuatKhoChiTietCurr>();

    public virtual ICollection<FgPhieuXuatKhoChiTiet> FgPhieuXuatKhoChiTiets { get; set; } = new List<FgPhieuXuatKhoChiTiet>();

    public virtual FgPhieuXuatKho? Xk { get; set; }
}
