using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class DmCongDoanChuanSam
{
    public Guid Oid { get; set; }

    public string? MaCongDoan { get; set; }

    public string? TenCongDoan { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public Guid? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public int? OptimisticLockField { get; set; }

    public Guid? DmCongDoanChuan { get; set; }

    public virtual PermissionPolicyUser? CreatedByNavigation { get; set; }

    public virtual DmCongDoanChuan? DmCongDoanChuanNavigation { get; set; }

    public virtual PermissionPolicyUser? UpdatedByNavigation { get; set; }
}
