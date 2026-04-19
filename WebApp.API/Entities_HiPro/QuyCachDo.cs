using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class QuyCachDo
{
    public Guid Oid { get; set; }

    public int? Id { get; set; }

    public string? QuyCach { get; set; }

    public string? GhiChu { get; set; }

    public int? OptimisticLockField { get; set; }

    public int? Gcrecord { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<DmCongDoan> DmCongDoans { get; set; } = new List<DmCongDoan>();

    public virtual ICollection<NdbThongSoDoSpPo> NdbThongSoDoSpPos { get; set; } = new List<NdbThongSoDoSpPo>();

    public virtual ICollection<NdbThongSoDoSp> NdbThongSoDoSps { get; set; } = new List<NdbThongSoDoSp>();

    public virtual ICollection<ThongSoDo> ThongSoDos { get; set; } = new List<ThongSoDo>();
}
