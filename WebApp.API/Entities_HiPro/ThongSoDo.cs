using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ThongSoDo
{
    public Guid Oid { get; set; }

    public int? Id { get; set; }

    public string? Code { get; set; }

    public string? Ten { get; set; }

    public Guid? QuyCach { get; set; }

    public long? QuyCachId { get; set; }

    public Guid? DungSai { get; set; }

    public long? DungSaiId { get; set; }

    public Guid? DungSaiMax { get; set; }

    public long? DungSaiIdMax { get; set; }

    public int? OptimisticLockField { get; set; }

    public int? Gcrecord { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<DmThongSoDoSanPhamMaster> DmThongSoDoSanPhamMasters { get; set; } = new List<DmThongSoDoSanPhamMaster>();

    public virtual DungSai? DungSaiMaxNavigation { get; set; }

    public virtual DungSai? DungSaiNavigation { get; set; }

    public virtual ICollection<NdbThongSoDoSpPo> NdbThongSoDoSpPos { get; set; } = new List<NdbThongSoDoSpPo>();

    public virtual ICollection<NdbThongSoDoSp> NdbThongSoDoSps { get; set; } = new List<NdbThongSoDoSp>();

    public virtual QuyCachDo? QuyCachNavigation { get; set; }
}
