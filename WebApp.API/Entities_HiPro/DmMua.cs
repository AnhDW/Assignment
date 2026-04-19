using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class DmMua
{
    public Guid Oid { get; set; }

    public string? TenMua { get; set; }

    public int? OptimisticLockField { get; set; }

    public virtual ICollection<DmSanPhamPo> DmSanPhamPos { get; set; } = new List<DmSanPhamPo>();
}
