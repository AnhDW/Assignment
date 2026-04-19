using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibPhanXuong
{
    public long Pxid { get; set; }

    public long? Xnid { get; set; }

    public string? MaPhanXuong { get; set; }

    public string? TenPhanXuong { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public virtual ICollection<LibCumChuyen> LibCumChuyens { get; set; } = new List<LibCumChuyen>();

    public virtual LibXiNghiep? Xn { get; set; }
}
