using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhPhieuXuatKhoKhac
{
    public long PhieuXuatKhoKhacId { get; set; }

    public string? MaPhieuXuatKho { get; set; }

    public long? Kid { get; set; }

    public string? TenNguoiNhanHang { get; set; }

    public string? LyDoXuat { get; set; }

    public string? SoXe { get; set; }

    public DateTime? NgayXuatKho { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public long? TkidTao { get; set; }

    public string? TinhTrang { get; set; }

    public string? NoiNhanHang { get; set; }

    public string? MaHang { get; set; }

    public long? ThuKho { get; set; }

    public bool? ThuKhoDuyet { get; set; }

    public long? KeToan { get; set; }

    public bool? KeToanDuyet { get; set; }

    public bool? DaIn { get; set; }

    public string? KtthuKho { get; set; }

    public string? KtkeToan { get; set; }

    public string? NguoiDuyet { get; set; }

    public bool? DaLayDuLieu { get; set; }

    public long? GiamDoc { get; set; }

    public bool? GiamDocDuyet { get; set; }

    public string? KtgiamDoc { get; set; }

    public virtual ICollection<WhPhieuXuatKhoKhacChiTiet> WhPhieuXuatKhoKhacChiTiets { get; set; } = new List<WhPhieuXuatKhoKhacChiTiet>();
}
