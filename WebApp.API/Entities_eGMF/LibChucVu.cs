using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibChucVu
{
    public long Cvid { get; set; }

    public string? MaChucVu { get; set; }

    public string? TenChucVu { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public virtual ICollection<LibNhanVienChucVu> LibNhanVienChucVus { get; set; } = new List<LibNhanVienChucVu>();
}
