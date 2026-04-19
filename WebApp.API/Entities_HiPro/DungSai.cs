using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class DungSai
{
    public Guid Oid { get; set; }

    public int? Id { get; set; }

    public string? CmLabel { get; set; }

    public string? InchLabel { get; set; }

    public double? CmValue { get; set; }

    public double? InchValue { get; set; }

    public int? OptimisticLockField { get; set; }

    public int? Gcrecord { get; set; }

    public bool? KhongLoadTablet { get; set; }

    public virtual ICollection<DmThongSoDoSanPhamMaster> DmThongSoDoSanPhamMasterDungSaiMaxNavigations { get; set; } = new List<DmThongSoDoSanPhamMaster>();

    public virtual ICollection<DmThongSoDoSanPhamMaster> DmThongSoDoSanPhamMasterDungSaiNavigations { get; set; } = new List<DmThongSoDoSanPhamMaster>();

    public virtual ICollection<NdbThongSoDoSp> NdbThongSoDoSpDungSaiMaxNavigations { get; set; } = new List<NdbThongSoDoSp>();

    public virtual ICollection<NdbThongSoDoSp> NdbThongSoDoSpDungSaiNavigations { get; set; } = new List<NdbThongSoDoSp>();

    public virtual ICollection<NdbThongSoDoSpPo> NdbThongSoDoSpPoDungSaiMaxNavigations { get; set; } = new List<NdbThongSoDoSpPo>();

    public virtual ICollection<NdbThongSoDoSpPo> NdbThongSoDoSpPoDungSaiNavigations { get; set; } = new List<NdbThongSoDoSpPo>();

    public virtual ICollection<ThongSoDo> ThongSoDoDungSaiMaxNavigations { get; set; } = new List<ThongSoDo>();

    public virtual ICollection<ThongSoDo> ThongSoDoDungSaiNavigations { get; set; } = new List<ThongSoDo>();
}
