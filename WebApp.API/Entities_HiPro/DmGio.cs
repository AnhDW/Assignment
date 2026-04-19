using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class DmGio
{
    public Guid Oid { get; set; }

    public string? MoTa { get; set; }

    public int? OptimisticLockField { get; set; }

    public int? Gcrecord { get; set; }

    public int? ThuTu { get; set; }
}
