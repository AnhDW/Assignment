using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibTaiKhoanThongBao
{
    public long Mid { get; set; }

    public string? TenDangNhap { get; set; }

    public string? TieuDe { get; set; }

    public string? NoiDung { get; set; }

    public string? LoaiVanBan { get; set; }

    public int? MesageType { get; set; }

    public int? Status { get; set; }

    public DateTime? NgayTao { get; set; }

    public DateTime? NgayCapNhat { get; set; }

    public string? IdVanBan { get; set; }

    public string? CapDuyet { get; set; }
}
