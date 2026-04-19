using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibKhachHang
{
    public long Khid { get; set; }

    public string? MaKhachHang { get; set; }

    public string? Mst { get; set; }

    public string? TenNgan { get; set; }

    public string? TenDayDu { get; set; }

    public string? DiaChi { get; set; }

    public string? SoDienThoai { get; set; }

    public string? SoFax { get; set; }

    public byte[]? HinhAnh { get; set; }

    public string? Email { get; set; }

    public string? Website { get; set; }

    public string? ZipCode { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public string? TenNganHang { get; set; }

    public string? SoTaiKhoan { get; set; }

    public string? CauHinhMaHangPo { get; set; }

    public int? LoaiMauPackingList { get; set; }

    public string? MaKeToan { get; set; }

    public int? Sttkh { get; set; }

    public string? Mvt { get; set; }

    public string? MvtNl { get; set; }

    public long? KhidLocal { get; set; }

    public string? NhaMay { get; set; }

    public virtual ICollection<LibHopDongXuat> LibHopDongXuats { get; set; } = new List<LibHopDongXuat>();

    public virtual ICollection<OmmDonHang> OmmDonHangs { get; set; } = new List<OmmDonHang>();

    public virtual ICollection<QmPhieuKiemVai> QmPhieuKiemVais { get; set; } = new List<QmPhieuKiemVai>();

    public virtual ICollection<WhPhieuGiamDinh> WhPhieuGiamDinhs { get; set; } = new List<WhPhieuGiamDinh>();
}
