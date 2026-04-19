using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibTaiKhoan
{
    public long Uid { get; set; }

    public string TenDangNhap { get; set; } = null!;

    public long? NguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public string? TenNguoiTao { get; set; }

    public string? MaKichHoat { get; set; }

    public bool? IsHoanThanh { get; set; }

    public virtual ICollection<LibNhanVienTaiKhoan> LibNhanVienTaiKhoans { get; set; } = new List<LibNhanVienTaiKhoan>();

    public virtual ICollection<LibTaiKhoanModule> LibTaiKhoanModules { get; set; } = new List<LibTaiKhoanModule>();

    public virtual ICollection<SysChucNangModule> Cns { get; set; } = new List<SysChucNangModule>();
}
