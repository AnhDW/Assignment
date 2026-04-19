using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibNgayNghiMaster
{
    public long Nid { get; set; }

    public int? Nam { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public bool? DaBanHanh { get; set; }

    public string? NoiDung { get; set; }

    public virtual ICollection<LibNgayNghiChiTiet> LibNgayNghiChiTiets { get; set; } = new List<LibNgayNghiChiTiet>();
}
