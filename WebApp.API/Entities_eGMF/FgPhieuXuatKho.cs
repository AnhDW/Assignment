using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class FgPhieuXuatKho
{
    public long Xkid { get; set; }

    public string? SoPhieuXuat { get; set; }

    public long? Kid { get; set; }

    public DateOnly? NgayXuat { get; set; }

    public string? NoiGiaoHang { get; set; }

    public string? SoXe { get; set; }

    public string? TinhTrang { get; set; }

    public string? GhiChu { get; set; }

    public string? SoPhieuKeToan { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public int? Stt { get; set; }

    public DateOnly? NgayXuatChungTu { get; set; }

    public string? SoSeal { get; set; }

    public string? HoTenNguoiNhanHang { get; set; }

    public string? DiaChi { get; set; }

    public string? TinhTrangQuetXuat { get; set; }

    public string? TenNguoiQuet { get; set; }

    public long? NguoiQuetId { get; set; }

    public long? TkidQuet { get; set; }

    public DateTime? NgayQuetXuat { get; set; }

    public string? GhiChuQuet { get; set; }

    public long? NguoiNhanHang { get; set; }

    public bool? NguoiNhanHangDuyet { get; set; }

    public long? ThuKho { get; set; }

    public bool? ThuKhoDuyet { get; set; }

    public long? Qa { get; set; }

    public bool? Qaduyet { get; set; }

    public long? KeToan { get; set; }

    public bool? KeToanDuyet { get; set; }

    public string? KtthuKho { get; set; }

    public string? KtkeToan { get; set; }

    public bool? DaIn { get; set; }

    public int? IsLechSoKg { get; set; }

    public double? Nwcan { get; set; }

    public double? Gwcan { get; set; }

    public double? Nwchuan { get; set; }

    public long? GiamDoc { get; set; }

    public bool? GiamDocDuyet { get; set; }

    public string? KtgiamDoc { get; set; }

    public virtual ICollection<FgPhieuXuatKhoChiTietTam> FgPhieuXuatKhoChiTietTams { get; set; } = new List<FgPhieuXuatKhoChiTietTam>();

    public virtual ICollection<FgPhieuXuatKhoMaHang> FgPhieuXuatKhoMaHangs { get; set; } = new List<FgPhieuXuatKhoMaHang>();

    public virtual ICollection<FgPhieuXuatKhoPallet> FgPhieuXuatKhoPallets { get; set; } = new List<FgPhieuXuatKhoPallet>();
}
