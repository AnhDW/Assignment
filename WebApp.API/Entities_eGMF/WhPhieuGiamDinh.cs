using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhPhieuGiamDinh
{
    public long Pgdid { get; set; }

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

    public string? TenNguoiGiamDinh { get; set; }

    public bool? DaPhanBo { get; set; }

    public bool? DaDoiChieu { get; set; }

    public string? MaRo { get; set; }

    public bool? DaLayDuLieu { get; set; }

    public bool? HangDangTrenXe { get; set; }

    public string? MaKhoNhaMay { get; set; }

    public long? IdKhoNhaMay { get; set; }

    public long? IdPhieuChuyenKho { get; set; }

    public long? IdPhieuGiamDinhRef { get; set; }

    public string? SoChungTuKho { get; set; }

    public long? IdPhieuNhapThuHoi { get; set; }

    public virtual LibKhachHang? Kh { get; set; }
}
