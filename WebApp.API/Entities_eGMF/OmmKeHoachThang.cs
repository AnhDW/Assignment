using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmKeHoachThang
{
    public long Khtid { get; set; }

    public long? Ctpoid { get; set; }

    public long? ChuyenId { get; set; }

    public int? NangLucSxchuyen { get; set; }

    public int? SoLuong { get; set; }

    public float? SoNgaySx { get; set; }

    public DateTime? NgayCatKeHoachBatDau { get; set; }

    public DateTime? NgayCatKeHoachKetThuc { get; set; }

    public DateTime? NgayVaoChuyenKeHoachBatDau { get; set; }

    public DateTime? NgayVaoChuyenKeHoachKetThuc { get; set; }

    public DateTime? NgayMayKeHoachBatDau { get; set; }

    public DateTime? NgayMayKeHoachKetThuc { get; set; }

    public DateTime? NgayXuatHangYeuCau { get; set; }

    public DateTime? NgayXuatHangHangCuoi { get; set; }

    public DateTime? NgayDongBoThucTe { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    /// <summary>
    /// Có may mẫu
    /// </summary>
    public bool? IsMayMau { get; set; }

    /// <summary>
    /// Mùa
    /// </summary>
    public string? Mua { get; set; }

    /// <summary>
    /// Đã nhận bảng màu gốc
    /// </summary>
    public bool? DaNhanBangMauGoc { get; set; }

    /// <summary>
    /// Ghi chú
    /// </summary>
    public string? GhiChu { get; set; }

    public string? TinhTrang { get; set; }

    public int? SoLuongCoThePhanBo { get; set; }

    public bool? IsGoc { get; set; }

    public DateTime? NgayNhapKhoKeHoachBatDau { get; set; }

    public DateTime? NgayNhapKhoKeHoachKetThuc { get; set; }

    public int? NgayXuatHangThucTe { get; set; }

    public int? LoaiPhanBo { get; set; }

    public int? SoNgay { get; set; }

    public int? SoNgayGiaCong { get; set; }

    public int? Stt { get; set; }

    public int? SoLuongTpdaNhap { get; set; }

    public int? SoNgayNghi { get; set; }

    public int? SoNgayNghiMayBd { get; set; }

    public int? SoNgayNghiMayKt { get; set; }

    public int? SoNgayNghiCatBd { get; set; }

    public int? SoNgayNghiCatKt { get; set; }

    public int? SoNgayNghiNhapKhoKt { get; set; }

    public string? TrangThai { get; set; }

    public bool? DaDongBoNpl { get; set; }

    public int? DaChiaTacNghiepChiaTo { get; set; }

    public int? ActiveMobile { get; set; }

    public virtual LibCumChuyen? Chuyen { get; set; }

    public virtual OmmPoChiTiet? Ctpo { get; set; }

    public virtual ICollection<OmmKeHoachThangVersion> OmmKeHoachThangVersions { get; set; } = new List<OmmKeHoachThangVersion>();
}
