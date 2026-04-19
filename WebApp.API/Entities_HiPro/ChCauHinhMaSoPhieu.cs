using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ChCauHinhMaSoPhieu
{
    public Guid Oid { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public Guid? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public string? TenTable { get; set; }

    public string? Prefix { get; set; }

    public int? SoKyTuSoChay { get; set; }

    public int? OptimisticLockField { get; set; }

    public int? Gcrecord { get; set; }

    public virtual PermissionPolicyUser? CreatedByNavigation { get; set; }

    public virtual PermissionPolicyUser? UpdatedByNavigation { get; set; }
}
