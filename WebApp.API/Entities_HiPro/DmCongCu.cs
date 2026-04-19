using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class DmCongCu
{
    public Guid Oid { get; set; }

    public long? Id { get; set; }

    public string? MaCongCuDungCu { get; set; }

    public string? TenCongCuDungCu { get; set; }

    public bool? IsActive { get; set; }

    public int? OptimisticLockField { get; set; }
}
