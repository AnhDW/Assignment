using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class AuditedObjectWeakReference
{
    public Guid Oid { get; set; }

    public Guid? GuidId { get; set; }

    public int? IntId { get; set; }

    public string? DisplayName { get; set; }

    public virtual ICollection<AuditDataItemPersistent> AuditDataItemPersistents { get; set; } = new List<AuditDataItemPersistent>();

    public virtual XpweakReference OidNavigation { get; set; } = null!;
}
