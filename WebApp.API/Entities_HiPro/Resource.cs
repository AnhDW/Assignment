using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class Resource
{
    public Guid Oid { get; set; }

    public string? Caption { get; set; }

    public int? Color { get; set; }

    public int? OptimisticLockField { get; set; }

    public int? Gcrecord { get; set; }

    public virtual ICollection<ResourceResourcesEventEvent> ResourceResourcesEventEvents { get; set; } = new List<ResourceResourcesEventEvent>();
}
