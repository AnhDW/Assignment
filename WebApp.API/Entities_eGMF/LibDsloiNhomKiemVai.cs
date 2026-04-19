using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibDsloiNhomKiemVai
{
    public long Nid { get; set; }

    public string? MaNhom { get; set; }

    public string? TenNhom { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public virtual ICollection<LibDsloiKiemVai> LibDsloiKiemVais { get; set; } = new List<LibDsloiKiemVai>();
}
