using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhPhieuXuatKho
{
    public long PhieuXuatKhoId { get; set; }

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

    public string? LoaiLenh { get; set; }

    public long? LenhId { get; set; }

    public long? PhieuSoanHangId { get; set; }

    public string? NoiNhanHang { get; set; }

    public string? MaHang { get; set; }

    public long? ThuKho { get; set; }

    public bool? ThuKhoDuyet { get; set; }

    public long? KeToan { get; set; }

    public bool? KeToanDuyet { get; set; }

    public bool? DaIn { get; set; }

    public string? KtthuKho { get; set; }

    public string? KtkeToan { get; set; }

    public long? GiamDoc { get; set; }

    public bool? GiamDocDuyet { get; set; }

    public string? KtgiamDoc { get; set; }

    public string? TenNguoiQuet { get; set; }

    public DateTime? NgayQuetXuat { get; set; }

    public string? GhiChuQuet { get; set; }

    public string? TenNguoiQuetNhan { get; set; }

    public DateTime? NgayQuetNhan { get; set; }

    public string? GhiChuNhan { get; set; }

    public long? NvidKyNhan { get; set; }

    public DateTime? NgayVaoCong { get; set; }

    public virtual ICollection<WhChiTietPhieuXuatKho> WhChiTietPhieuXuatKhos { get; set; } = new List<WhChiTietPhieuXuatKho>();
}
