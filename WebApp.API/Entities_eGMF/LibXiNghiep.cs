using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibXiNghiep
{
    public long Xnid { get; set; }

    public string? MaXiNghiep { get; set; }

    public string? TenXiNghiep { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public virtual ICollection<LibPhanXuong> LibPhanXuongs { get; set; } = new List<LibPhanXuong>();
}
