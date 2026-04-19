using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class Sequence
{
    public string TypeName { get; set; } = null!;

    public long? NextId { get; set; }

    public int? OptimisticLockField { get; set; }
}
