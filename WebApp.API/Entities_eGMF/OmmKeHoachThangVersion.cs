using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmKeHoachThangVersion
{
    public long KhtidVer { get; set; }

    public long Khtid { get; set; }

    public DateTime? NgayBanHanh { get; set; }

    public string? NguoiBanHanh { get; set; }

    public string? TenNgan { get; set; }

    public string? DonDatHang { get; set; }

    public string? MaHang { get; set; }

    public string? Pono { get; set; }

    public string? MaChungLoai { get; set; }

    public int? SoLuong { get; set; }

    public int? NangLucSxchuyen { get; set; }

    public double? SoNgaySx { get; set; }

    public DateTime? NgayDongBoDuKien { get; set; }

    public int? NgayDongBoThucTeVt { get; set; }

    public DateTime? NgayCatKeHoachBatDau { get; set; }

    public string? GiaCongNgoai { get; set; }

    public DateTime? NgayCatKeHoachKetThuc { get; set; }

    public DateTime? NgayVaoChuyenKeHoachBatDau { get; set; }

    public DateTime? NgayVaoChuyenKeHoachKetThuc { get; set; }

    public DateTime? NgayMayKeHoachBatDau { get; set; }

    public int? SoLuongCoThePhanBo { get; set; }

    public DateTime? NgayMayKeHoachKetThuc { get; set; }

    public DateTime? NgayNhapKhoKeHoachBatDau { get; set; }

    public DateTime? NgayNhapKhoKeHoachKetThuc { get; set; }

    public DateTime? NgayXuatHangYeuCau { get; set; }

    public DateTime? NgayXuatHangHangCuoi { get; set; }

    public int? NgayXuatHangThucTe { get; set; }

    public string? GhiChu { get; set; }

    public double? TienDoCbsx { get; set; }

    public string? TinhTrang { get; set; }

    public long? Poctid { get; set; }

    public long? Poid { get; set; }

    public int? SoLuongKh { get; set; }

    public long? Clid { get; set; }

    public string? TenChungLoaiTiengAnh { get; set; }

    public string? MaKhachHang { get; set; }

    public long? ChuyenId { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public string? Dvt { get; set; }

    public string? MaHangPo { get; set; }

    public int? Stt { get; set; }

    public int? SoLuongTpdaNhap { get; set; }

    public int? SoLuongTpchuaSanXuat { get; set; }

    public string? MaGiaCongNgoai { get; set; }

    public bool? IsMayMau { get; set; }

    public int? SoNgayNghi { get; set; }

    public int? SoNgayNghiMayBd { get; set; }

    public int? SoNgayNghiMayKt { get; set; }

    public int? SoNgayNghiCatBd { get; set; }

    public int? SoNgayNghiCatKt { get; set; }

    public string? TrangThai { get; set; }

    public bool? DaDongBoNpl { get; set; }

    public int? DaChiaTacNghiepChiaTo { get; set; }

    public virtual OmmKeHoachThang Kht { get; set; } = null!;

    public virtual ICollection<OmmKeHoachThangSbdVersion> OmmKeHoachThangSbdVersions { get; set; } = new List<OmmKeHoachThangSbdVersion>();
}
