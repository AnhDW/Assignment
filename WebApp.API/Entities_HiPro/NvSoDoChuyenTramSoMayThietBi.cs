using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class NvSoDoChuyenTramSoMayThietBi
{
    public Guid Oid { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public Guid? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public Guid? ThietBi { get; set; }

    public Guid? SoDoChuyenTram { get; set; }

    public int? OptimisticLockField { get; set; }

    public virtual PermissionPolicyUser? CreatedByNavigation { get; set; }

    public virtual NvSoDoChuyenTram? SoDoChuyenTramNavigation { get; set; }

    public virtual DmThietBi? ThietBiNavigation { get; set; }

    public virtual PermissionPolicyUser? UpdatedByNavigation { get; set; }
}
