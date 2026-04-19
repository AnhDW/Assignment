using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class JhiPersistentAuditEvtDatum
{
    public long EventId { get; set; }

    public string Name { get; set; } = null!;

    public string? Value { get; set; }

    public virtual JhiPersistentAuditEvent Event { get; set; } = null!;
}
