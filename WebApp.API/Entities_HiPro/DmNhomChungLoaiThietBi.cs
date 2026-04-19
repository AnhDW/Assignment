using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class DmNhomChungLoaiThietBi
{
    public Guid Oid { get; set; }

    public string? MaNhom { get; set; }

    public string? TenNhom { get; set; }

    public int? OptimisticLockField { get; set; }

    public int? Gcrecord { get; set; }

    public virtual ICollection<DmChungLoaiThietBi> DmChungLoaiThietBis { get; set; } = new List<DmChungLoaiThietBi>();
}
