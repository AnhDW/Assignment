using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ChBlank
{
    public Guid Oid { get; set; }

    public string? TenCongTy { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public Guid? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public int? OptimisticLockField { get; set; }

    public virtual Employee? CreatedByNavigation { get; set; }

    public virtual Employee? UpdatedByNavigation { get; set; }
}
