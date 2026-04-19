using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhPhieuNhapKho
{
    public long Pnkid { get; set; }

    public string? MaPhieu { get; set; }

    public long? Khid { get; set; }

    public long? NguoiGiamDinh { get; set; }

    public DateTime? NgayGiamDinh { get; set; }

    public DateTime? NgayNhanNl { get; set; }

    public string? LoaiGiamDinh { get; set; }

    public int? LanBanHanh { get; set; }

    public string? GhiChu { get; set; }

    public string? DanhSachPo { get; set; }

    public string? MaHang { get; set; }

    public string? TenNguoiTao { get; set; }

    public long? Tkid { get; set; }

    public string? TrangThai { get; set; }

    public long? Dhid { get; set; }

    public long? Kid { get; set; }

    public long? Vtid { get; set; }

    public long? Pgdid { get; set; }

    public string? TenNguoiGiamDinh { get; set; }

    public string? NguoiDuyet { get; set; }

    public virtual ICollection<WhChiTietPhieuNhapKho> WhChiTietPhieuNhapKhos { get; set; } = new List<WhChiTietPhieuNhapKho>();
}
