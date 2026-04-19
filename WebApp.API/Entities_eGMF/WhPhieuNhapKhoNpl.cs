using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhPhieuNhapKhoNpl
{
    public long Id { get; set; }

    public string? MaPhieu { get; set; }

    public string? LoaiPhieu { get; set; }

    public long? NguoiTaoId { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public string? TrangThai { get; set; }

    public string? LyDo { get; set; }

    public long? Khid { get; set; }

    public int? HinhThucNxid { get; set; }

    public string? SoHoaDon { get; set; }

    public DateTime? NgayHoaDon { get; set; }

    public string? MauHoaDon { get; set; }

    public long? Hdxid { get; set; }

    public long? Kid { get; set; }

    public string? No { get; set; }

    public string? Co { get; set; }

    public int? IdTienTe { get; set; }

    public double? TyGia { get; set; }

    public DateTime? NgayNhapKho { get; set; }

    public string? MaKhoNhaMay { get; set; }

    public string? Kho { get; set; }

    public long? PhieuChuyenKhoId { get; set; }

    public bool? IsKhoaSo { get; set; }

    public string? LoaiGiaTri { get; set; }

    public int? IdVat { get; set; }

    public string? DonDatHang { get; set; }

    public long? Nccid { get; set; }

    public long? Hdnid { get; set; }

    public int? LoaiNhapXuat { get; set; }

    public long? Dvgcid { get; set; }

    public long? Lddid { get; set; }

    public long? Pshid { get; set; }

    public bool? IsKhac { get; set; }

    public bool? IsUpdateCay { get; set; }
}
