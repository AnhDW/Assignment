using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmPo
{
    public long Poid { get; set; }

    public long? Dhid { get; set; }

    public string? Pono { get; set; }

    public string? MaHangPo { get; set; }

    public string? Dvt { get; set; }

    public int? SoLuongKh { get; set; }

    public int? SoLuongSbd { get; set; }

    public int? SoLuongTpdaNhap { get; set; }

    public DateOnly? NgayXuatHangDuKien { get; set; }

    public DateOnly? NgayDongBoDuKien { get; set; }

    public string? GiaCongNgoai { get; set; }

    public string? DonDatHang { get; set; }

    public string? MaMau { get; set; }

    public string? LoaiMau { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public string? TrangThai { get; set; }

    public bool? KhoaSbd { get; set; }

    public bool? KhoaBdm { get; set; }

    public string? NuocXuat { get; set; }

    public string? NhomPo { get; set; }

    public bool? KhoaSbdgoc { get; set; }

    public string? MaMauGoc { get; set; }

    public DateTime? NgayChuanBiSx { get; set; }

    public double? HoanThanh { get; set; }

    public string? Mua { get; set; }

    public string? Style { get; set; }

    public string? Content { get; set; }

    public string? NgonNgu { get; set; }

    public string? Care { get; set; }

    public string? Kich { get; set; }

    public int? SoThuTu { get; set; }

    public string? GhiChuTacNghiepCat { get; set; }

    public bool? KhoaSbdNuocXuatGoc { get; set; }

    public bool? KhoaSbdNuocXuatCat { get; set; }

    public bool? IsHachToan { get; set; }

    public DateTime? NgayHachToan { get; set; }

    public string? TenNguoiHachToan { get; set; }

    public string? SoHopDong { get; set; }

    public int? DungSaiPhanBo { get; set; }

    public bool? IsSanXuatXong { get; set; }

    public bool? IsMoKhoaMau { get; set; }

    public long? PoidLocal { get; set; }

    public string? NhaMay { get; set; }

    public string? Dan { get; set; }

    public string? Ghach { get; set; }

    public string? DauCach { get; set; }

    public string? TenTienTo { get; set; }
}
