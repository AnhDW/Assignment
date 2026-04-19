using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibHopDongXuat
{
    public long Hdxid { get; set; }

    public string? SoHopDong { get; set; }

    public long? Khid { get; set; }

    public string? LoaiHd { get; set; }

    public int? SoLuong { get; set; }

    public string? Dvtsp { get; set; }

    public double? DonGia { get; set; }

    public double? ThanhTien { get; set; }

    public string? DvttienTe { get; set; }

    public DateOnly? NgayKy { get; set; }

    public DateOnly? NgayHetHieuLuc { get; set; }

    public string? GhiChu { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public byte[]? NoiDungFile { get; set; }

    public string? FileType { get; set; }

    public long? Tkid { get; set; }

    public virtual LibKhachHang? Kh { get; set; }

    public virtual ICollection<LibDocumentsHopDongXuat> LibDocumentsHopDongXuats { get; set; } = new List<LibDocumentsHopDongXuat>();
}
