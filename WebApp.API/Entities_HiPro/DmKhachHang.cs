using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class DmKhachHang
{
    public Guid Oid { get; set; }

    public string? MaKhachHang { get; set; }

    public string? TenKhachHang { get; set; }

    public int? OptimisticLockField { get; set; }

    public int? Gcrecord { get; set; }

    public virtual ICollection<DmSanPham> DmSanPhams { get; set; } = new List<DmSanPham>();
}
