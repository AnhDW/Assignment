using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhChiTietPhieuGiamDinh
{
    public long Ctpgdid { get; set; }

    public long? Pgdid { get; set; }

    public string? MaNpl { get; set; }

    public string? TenNpl { get; set; }

    public string? ChungTu { get; set; }

    public string? Lot { get; set; }

    public string? Kho { get; set; }

    public string? Fa { get; set; }

    public float? Pklist { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public float? Thua { get; set; }

    public float? Thieu { get; set; }

    public float? TongGiamDinh { get; set; }

    public float? ThieuThuaKeToan { get; set; }

    public float? TongGiamDinhKeToan { get; set; }

    public long? TkidKeToan { get; set; }

    public int? SoKienKeToan { get; set; }

    public long? Vtid { get; set; }

    public string? SoKien { get; set; }

    public float? Slkiem { get; set; }

    public float? Sldat { get; set; }

    public float? Slkdat { get; set; }

    public string? Pono { get; set; }

    public string? XuatVietTien { get; set; }

    public long? Nccid { get; set; }

    public long? IdChungTuFob { get; set; }

    public string? KhoInch { get; set; }

    public string? MaVietThinh { get; set; }

    public virtual ICollection<WhChiTietPhieuGiamDinhCay> WhChiTietPhieuGiamDinhCays { get; set; } = new List<WhChiTietPhieuGiamDinhCay>();

    public virtual ICollection<WhChiTietPhieuGiamDinhKiemPhuLieu> WhChiTietPhieuGiamDinhKiemPhuLieus { get; set; } = new List<WhChiTietPhieuGiamDinhKiemPhuLieu>();
}
