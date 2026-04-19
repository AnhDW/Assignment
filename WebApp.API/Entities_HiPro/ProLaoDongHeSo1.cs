using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProLaoDongHeSo1
{
    public Guid Oid { get; set; }

    public int? OptimisticLockField { get; set; }

    public int? Gcrecord { get; set; }
}
