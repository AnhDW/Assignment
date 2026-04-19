using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingKeHoachCat
{
    public long KeHoachId { get; set; }

    public long? NhomCatId { get; set; }

    public long? ChuyenId { get; set; }

    public string? TenChuyen { get; set; }

    public long? Dhid { get; set; }

    public string? MaHang { get; set; }

    public string? Pono { get; set; }

    public string? NhomPo { get; set; }

    public string? Poid { get; set; }

    public DateTime? NgayThucHien { get; set; }

    public string? TenChungLoai { get; set; }

    public string? Item { get; set; }

    public string? Mau { get; set; }

    public string? SoDo { get; set; }

    public int? TiLe { get; set; }

    public int? SoLop { get; set; }

    public int? Btp { get; set; }

    public int? ThucHien { get; set; }

    public long? ViTriBanCat { get; set; }

    public string? TenViTriBanCat { get; set; }

    public string? Size { get; set; }

    public string? SoPhieu { get; set; }

    public string? MauSanPham { get; set; }

    public string? NuocXuat { get; set; }

    public long? PhieuHoachToanId { get; set; }

    public DateTime? NgayPhoiBoKh { get; set; }

    public string? NguoiPhoiBoKh { get; set; }

    public string? TinhTrangPhoiBoKh { get; set; }

    public DateTime? NgayDanhSoKh { get; set; }

    public string? NguoiDanhSoKh { get; set; }

    public string? TinhTrangDanhSoKh { get; set; }

    public DateTime? NgayThayThanKh { get; set; }

    public string? NguoiThayThanKh { get; set; }

    public string? TinhTrangThayThanKh { get; set; }

    public int? ThucHienPb { get; set; }

    public int? ThucHienDs { get; set; }

    public int? ThucHienTt { get; set; }
}
