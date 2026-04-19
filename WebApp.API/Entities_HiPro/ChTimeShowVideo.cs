using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ChTimeShowVideo
{
    public Guid Oid { get; set; }

    public string? BatDau { get; set; }

    public string? KetThuc { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public Guid? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public int? OptimisticLockField { get; set; }

    public virtual Employee? CreatedByNavigation { get; set; }

    public virtual Employee? UpdatedByNavigation { get; set; }
}
