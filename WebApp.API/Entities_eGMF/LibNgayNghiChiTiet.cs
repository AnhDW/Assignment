using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibNgayNghiChiTiet
{
    public long Ndid { get; set; }

    public long? Nid { get; set; }

    public DateTime? NgayThang { get; set; }

    public string? NoiDung { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public virtual LibNgayNghiMaster? NidNavigation { get; set; }
}
