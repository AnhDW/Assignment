using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class NdbThongSoDoSpSize
{
    public Guid Oid { get; set; }

    public long? Id { get; set; }

    public string? Size { get; set; }

    public string? CmThongSoChuan { get; set; }

    public double? CmThongSoChuanValue { get; set; }

    public string? InchThongSoChuan { get; set; }

    public double? InchThongSoChuanValue { get; set; }

    public Guid? ThongSoDosp { get; set; }

    public long? ThongSoDospId { get; set; }

    public int? OptimisticLockField { get; set; }

    public virtual NdbThongSoDoSp? ThongSoDospNavigation { get; set; }
}
