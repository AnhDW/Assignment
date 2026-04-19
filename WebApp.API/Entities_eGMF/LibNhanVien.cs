using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibNhanVien
{
    public long Nvid { get; set; }

    public string? MaNhanVien { get; set; }

    public string? HoVaTenLot { get; set; }

    public string? Ten { get; set; }

    public DateOnly? NgaySinh { get; set; }

    public string? Cmnd { get; set; }

    public DateOnly? NgayCapCmnd { get; set; }

    public string? SoNoiBo { get; set; }

    public string? SoDienThoai { get; set; }

    public string? DiaChiThuongTru { get; set; }

    public string? NguyenQuan { get; set; }

    public string? TonGiao { get; set; }

    public byte[]? HinhAnh { get; set; }

    public string? Email { get; set; }

    public long? PbId { get; set; }

    public string? GioiTinh { get; set; }

    /// <summary>
    /// Mr. , Ms. , ...
    /// </summary>
    public string? TenTienTo { get; set; }

    public byte[]? ChuKy { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public byte[]? HinhIcon { get; set; }

    public virtual ICollection<LibNhanVienChucVu> LibNhanVienChucVus { get; set; } = new List<LibNhanVienChucVu>();

    public virtual ICollection<LibNhanVienTaiKhoan> LibNhanVienTaiKhoans { get; set; } = new List<LibNhanVienTaiKhoan>();

    public virtual LibPhongBan? Pb { get; set; }
}
