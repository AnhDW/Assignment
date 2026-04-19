using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibCacBuocTienDoSx
{
    public long Bcbid { get; set; }

    public int? Buoc { get; set; }

    public string? TenTienDo { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public string? TenBoPhan { get; set; }

    public int? SoNgayVaoChuyen { get; set; }

    public int? SoNgayCat { get; set; }

    public string? Email { get; set; }

    public virtual ICollection<LibCacBuocTienDoSxChiTiet> LibCacBuocTienDoSxChiTiets { get; set; } = new List<LibCacBuocTienDoSxChiTiet>();
}
