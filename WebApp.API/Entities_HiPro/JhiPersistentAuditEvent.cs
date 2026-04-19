using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class JhiPersistentAuditEvent
{
    public long EventId { get; set; }

    public string Principal { get; set; } = null!;

    public DateTime? EventDate { get; set; }

    public string? EventType { get; set; }

    public virtual ICollection<JhiPersistentAuditEvtDatum> JhiPersistentAuditEvtData { get; set; } = new List<JhiPersistentAuditEvtDatum>();
}
