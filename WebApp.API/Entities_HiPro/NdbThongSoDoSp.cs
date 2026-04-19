using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class NdbThongSoDoSp
{
    public Guid Oid { get; set; }

    public long? Id { get; set; }

    public string? Note { get; set; }

    public Guid? DungSai { get; set; }

    public long? DungSaiId { get; set; }

    public Guid? DungSaiMax { get; set; }

    public long? DungSaiIdMax { get; set; }

    public Guid? ThongSoDo { get; set; }

    public long? ThongSoDoId { get; set; }

    public Guid? QuyCachDo { get; set; }

    public long? QuyCachDoId { get; set; }

    public long? ProSanPhamId { get; set; }

    public int? OptimisticLockField { get; set; }

    public virtual DungSai? DungSaiMaxNavigation { get; set; }

    public virtual DungSai? DungSaiNavigation { get; set; }

    public virtual ICollection<NdbThongSoDoSpSize> NdbThongSoDoSpSizes { get; set; } = new List<NdbThongSoDoSpSize>();

    public virtual QuyCachDo? QuyCachDoNavigation { get; set; }

    public virtual ThongSoDo? ThongSoDoNavigation { get; set; }
}
