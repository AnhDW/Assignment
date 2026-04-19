using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class XpoInstanceKey
{
    public int Oid { get; set; }

    public Guid? KeyId { get; set; }

    public Guid? InstanceId { get; set; }

    public string? Properties { get; set; }

    public int? OptimisticLockField { get; set; }

    public int? Gcrecord { get; set; }
}
