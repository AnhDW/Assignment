using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmLenhDieuDongCatVien
{
    public long LenhDieuDongVienId { get; set; }

    public long? Poid { get; set; }

    public long? Dvgcid { get; set; }

    public long? HopDongGcid { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public long? Tkid { get; set; }

    public string? TinhTrang { get; set; }

    public string? SoPhieu { get; set; }

    public long? Dhid { get; set; }

    public string? NhomPo { get; set; }

    public string? MaHangPo { get; set; }

    public long? PhieuTinhDinhMucVienId { get; set; }

    public string? MaChungLoai { get; set; }

    public string? TenChungLoai { get; set; }

    public long? Vtid { get; set; }

    public long? GiamDoc { get; set; }

    public bool? GiamDocDuyet { get; set; }

    public string? KtgiamDoc { get; set; }

    public long? Tphong { get; set; }

    public bool? TphongDuyet { get; set; }

    public string? Kttphong { get; set; }

    public long? Cbmh { get; set; }

    public bool? Cbmhduyet { get; set; }

    public long? DaIn { get; set; }

    public virtual ICollection<OmmLenhDieuDongCatVienChiTiet> OmmLenhDieuDongCatVienChiTiets { get; set; } = new List<OmmLenhDieuDongCatVienChiTiet>();
}
