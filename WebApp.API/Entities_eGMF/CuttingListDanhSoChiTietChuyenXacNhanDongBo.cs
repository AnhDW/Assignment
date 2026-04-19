using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingListDanhSoChiTietChuyenXacNhanDongBo
{
    public long IdXacNhan { get; set; }

    public long? ListDanhSoId { get; set; }

    public long? Dhid { get; set; }

    public string? Poids { get; set; }

    public string? NhomPo { get; set; }

    public string? LoaiNguyenLieu { get; set; }

    public long? ChiTietId { get; set; }

    public string? MauSanPham { get; set; }

    public string? TenSize { get; set; }

    public int? SoBan { get; set; }

    public int? SoLuong { get; set; }

    public int? SoLuongThucNhan { get; set; }

    public int? SttbatDau { get; set; }

    public int? SttketThuc { get; set; }

    public DateTime? NgayXacNhan { get; set; }

    public string? NguoiXacNhan { get; set; }

    public long? Tkid { get; set; }

    public string? Barcode { get; set; }

    public bool? IsXacNhan { get; set; }

    public long? ChuyenId { get; set; }

    public string? CumPo { get; set; }

    public long? NhomCatIdGoc { get; set; }

    public string? TinhTrangBtp { get; set; }

    public bool? IsPhoiBo { get; set; }

    public bool? IsDanhSo { get; set; }

    public bool? IsCatXong { get; set; }

    public DateTime? NgayPhoiBo { get; set; }

    public DateTime? NgayDanhSo { get; set; }

    public bool? IsPhoiBoXong { get; set; }

    public bool? IsDanhSoXong { get; set; }

    public string? Size { get; set; }

    public string? MaXeBtp { get; set; }

    public DateTime? NgayCapNhatMaXe { get; set; }

    public bool? IsThayThan { get; set; }

    public DateTime? NgayThayThan { get; set; }
}
