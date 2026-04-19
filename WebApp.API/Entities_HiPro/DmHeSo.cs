using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class DmHeSo
{
    public Guid Oid { get; set; }

    public double? BacMin { get; set; }

    public double? BacMax { get; set; }

    public double? Bac1 { get; set; }

    public double? Bac2 { get; set; }

    public double? Bac3 { get; set; }

    public int? OptimisticLockField { get; set; }

    public int? Gcrecord { get; set; }
}
