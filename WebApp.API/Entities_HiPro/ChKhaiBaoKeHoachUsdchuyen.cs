using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ChKhaiBaoKeHoachUsdchuyen
{
    public Guid Oid { get; set; }

    public Guid? Chuyen { get; set; }

    public double? Usd { get; set; }

    public double? NgayCong { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public Guid? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public Guid? ChKhaiBaoKeHoachUsd { get; set; }

    public int? OptimisticLockField { get; set; }

    public double? Usdtong { get; set; }

    public int? LaoDongChinhQuy { get; set; }

    public int? LaoDongKhongChinhQuy { get; set; }

    public virtual ChKhaiBaoKeHoachUsd? ChKhaiBaoKeHoachUsdNavigation { get; set; }

    public virtual DmChuyen? ChuyenNavigation { get; set; }

    public virtual Employee? CreatedByNavigation { get; set; }

    public virtual Employee? UpdatedByNavigation { get; set; }
}
