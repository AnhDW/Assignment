using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibNhanVienChucVu
{
    public long Nvid { get; set; }

    public long Cvid { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public virtual LibChucVu Cv { get; set; } = null!;

    public virtual LibNhanVien Nv { get; set; } = null!;
}
