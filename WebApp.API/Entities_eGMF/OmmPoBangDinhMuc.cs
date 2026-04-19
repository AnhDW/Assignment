using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmPoBangDinhMuc
{
    public long Pdmid { get; set; }

    public long? Poid { get; set; }

    public long? Vtid { get; set; }

    public string? MaChungLoai { get; set; }

    public string? TenChungLoai { get; set; }

    public string? Item { get; set; }

    public string? MaMau { get; set; }

    public string? ThanhPhan { get; set; }

    public string? KhoVatTu { get; set; }

    public string? Size { get; set; }

    public string? MaHq { get; set; }

    public string? Dvt { get; set; }

    public string? QuyCach { get; set; }

    public string? MatVatTuGhep { get; set; }

    public string? LoaiNpl { get; set; }

    public string? DienGiai { get; set; }

    public double? DinhMucChuan { get; set; }

    public double? DinhMuc { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public double? DinhMucKhachHang { get; set; }

    public double? TongTieuHaoKhachHang { get; set; }

    public double? TongTieuHaoDinhMucChuan { get; set; }

    public double? TongTieuHaoDinhMuc { get; set; }

    public string? SoPhienBanBanHanh { get; set; }

    public long? PhienBanId { get; set; }

    public double? TongTieuHaoThucTe { get; set; }

    public DateTime? NgayDongBoDuKien { get; set; }

    public DateTime? NgayDongBoThucTe { get; set; }

    public string? MauSanPham { get; set; }

    public string? NgonNgu { get; set; }

    public string? ContentNpl { get; set; }

    public string? Care { get; set; }

    public int? SoLuongTacNghiep { get; set; }

    public int? SoLuongThucTe { get; set; }

    public long? Vtcid { get; set; }

    public long? Poctid { get; set; }

    public double? PhanTramTh { get; set; }

    public double? TongThcoPhanTram { get; set; }

    public bool? IsCheckViTri { get; set; }

    public bool? IsCheckPhoiMau { get; set; }

    public bool? IsCheckPhoiChi { get; set; }

    public bool? IsCheckDinhMuc { get; set; }

    public string? PhoiSize { get; set; }

    public long? IdChungTu { get; set; }
}
