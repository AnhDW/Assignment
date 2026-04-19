using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class DmChucVu
{
    public Guid Oid { get; set; }

    public string? MaChucVu { get; set; }

    public string? TenChucVu { get; set; }

    public int? OptimisticLockField { get; set; }

    public virtual ICollection<DmLaoDong> DmLaoDongs { get; set; } = new List<DmLaoDong>();
}
