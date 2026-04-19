using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class DmThietBiSam
{
    public Guid Oid { get; set; }

    public string? MaThietBi { get; set; }

    public string? TenThietBi { get; set; }

    public int? SoPhut { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public Guid? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public Guid? DmChungLoaiThietBi { get; set; }

    public int? OptimisticLockField { get; set; }

    public virtual PermissionPolicyUser? CreatedByNavigation { get; set; }

    public virtual DmChungLoaiThietBi? DmChungLoaiThietBiNavigation { get; set; }

    public virtual PermissionPolicyUser? UpdatedByNavigation { get; set; }
}
