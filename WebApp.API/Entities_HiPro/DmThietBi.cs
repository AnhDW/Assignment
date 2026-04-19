using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class DmThietBi
{
    public Guid Oid { get; set; }

    public string? MaThietBi { get; set; }

    public string? SoMay { get; set; }

    public Guid? ChungLoaiThietBi { get; set; }

    public int? OptimisticLockField { get; set; }

    public int? Gcrecord { get; set; }

    public long? DeviceId { get; set; }

    public virtual DmChungLoaiThietBi? ChungLoaiThietBiNavigation { get; set; }

    public virtual ICollection<NvSoDoChuyenTramSoMayThietBi> NvSoDoChuyenTramSoMayThietBis { get; set; } = new List<NvSoDoChuyenTramSoMayThietBi>();
}
