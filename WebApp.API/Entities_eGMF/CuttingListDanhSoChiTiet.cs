using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingListDanhSoChiTiet
{
    public long ChiTietId { get; set; }

    public long? ListDanhSoId { get; set; }

    public string? Poids { get; set; }

    public string? NhomPo { get; set; }

    public string? MauSanPham { get; set; }

    public string? TenSize { get; set; }

    public int? SoBan { get; set; }

    public int? SoLuong { get; set; }

    public DateTime? NgayGuiTheu { get; set; }

    public DateTime? NgayNhanThue { get; set; }

    public DateTime? NgayGuiIn { get; set; }

    public DateTime? NgayNhanIn { get; set; }

    public byte[]? KiNhan { get; set; }

    public string? GhiChu { get; set; }

    public long? Poid { get; set; }

    public int? SttbatDau { get; set; }

    public int? SttketThuc { get; set; }

    public string? NuocXuat { get; set; }

    public long? ChuyenIdMoi { get; set; }

    public int? BanCat { get; set; }

    public DateTime? NgayXuat { get; set; }

    public string? PhanTramCoRut { get; set; }

    public string? SoChungTu { get; set; }

    public string? SoDo { get; set; }

    public int? Sttmau { get; set; }

    public string? Dan { get; set; }

    public string? Gach { get; set; }

    public int? Sttpo { get; set; }

    public string? TenMau { get; set; }

    public int? SttbanCatDieuChinh { get; set; }

    public string? Tone { get; set; }

    public string? GhiChuTong { get; set; }

    public int? GroupNew { get; set; }

    public int? LuyKe { get; set; }

    public bool? IsMauKhongTinhTien { get; set; }

    public long? PhieuHachToanIdBanHanh { get; set; }

    public virtual CuttingListDanhSo? ListDanhSo { get; set; }
}
