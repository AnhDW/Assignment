using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ChKhaiBaoKeHoachUsd
{
    public Guid Oid { get; set; }

    public int? Thang { get; set; }

    public double? Usd { get; set; }

    public double? NgayCong { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public Guid? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public int? OptimisticLockField { get; set; }

    public double? Usdtong { get; set; }

    public int? Nam { get; set; }

    public virtual ICollection<ChKhaiBaoKeHoachUsdchuyen> ChKhaiBaoKeHoachUsdchuyens { get; set; } = new List<ChKhaiBaoKeHoachUsdchuyen>();

    public virtual Employee? CreatedByNavigation { get; set; }

    public virtual Employee? UpdatedByNavigation { get; set; }
}
