using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingDanhSachBarcodeBtp
{
    public long BarCodeId { get; set; }

    public string? BarCode { get; set; }

    public long? Dhbtpid { get; set; }

    public long? Ctbtpid { get; set; }

    public int? TongSoLuong { get; set; }

    public string? KyHieu { get; set; }

    public string? TenSize { get; set; }

    public string? MaHang { get; set; }

    public string? TenChuyen { get; set; }

    public int? SoBan { get; set; }

    public int? SoLuong { get; set; }

    public long? PhieuDieuTietId { get; set; }

    public long? ChiTietPhieuDieuTietId { get; set; }

    public string? Tone { get; set; }

    public string? Pono { get; set; }

    public long? Poid { get; set; }

    public string? Mau { get; set; }

    public long? Poctid { get; set; }

    public int? SttbatDau { get; set; }

    public int? SttketThuc { get; set; }

    public bool? XacNhan { get; set; }

    public DateTime? NgayXacNhan { get; set; }

    public bool? XacNhanXuatGiaCong { get; set; }

    public DateTime? NgayXacNhanXuatGiaCong { get; set; }

    public bool? XacNhanGiaCongVe { get; set; }

    public DateTime? NgayXacNhanGiaCongVe { get; set; }

    public DateTime? NgayGiaoYeuCau { get; set; }

    public DateTime? NgayXacNhanGiaCongVeKeHoach { get; set; }

    public string? MaDvgc { get; set; }

    public bool? DaTaoPhieuXuat { get; set; }

    public bool? IsBoSung { get; set; }

    public int? SoLuongThucNhan { get; set; }

    public DateTime? ThoiGianCapNhatSoLuong { get; set; }

    public string? ListPoid { get; set; }

    public int? TongSoLuongTruocKhiTach { get; set; }

    public string? BarcodeCha { get; set; }

    public int? Thieu { get; set; }

    public int? Hu { get; set; }

    public int? Dat { get; set; }

    public string? GhiChu { get; set; }

    public long? IdMaHangSigp { get; set; }

    public int? HuTheu { get; set; }

    public string? TinhTrangBtp { get; set; }

    public bool? IsPhoiBo { get; set; }

    public bool? IsDanhSo { get; set; }

    public bool? IsCatXong { get; set; }

    public DateTime? NgayPhoiBo { get; set; }

    public DateTime? NgayDanhSo { get; set; }

    public string? MaXeBtp { get; set; }

    public DateTime? NgayCapNhatMaXe { get; set; }

    public bool? IsThayThan { get; set; }

    public DateTime? NgayThayThan { get; set; }

    public virtual CuttingBanThanhPhamChiTiet? Ctbtp { get; set; }
}
