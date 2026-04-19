using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibNhanVienTaiKhoan
{
    public long Ueid { get; set; }

    public string? TenDangNhap { get; set; }

    public long? Nvid { get; set; }

    public string? MatKhau { get; set; }

    public DateTime? NgayHetHan { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public bool? IsActived { get; set; }

    public virtual LibNhanVien? Nv { get; set; }

    public virtual LibTaiKhoan? TenDangNhapNavigation { get; set; }
}
