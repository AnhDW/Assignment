using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class NvSoDoChuyenTramChungLoaiThietBi
{
    public Guid Oid { get; set; }

    public int? Stt { get; set; }

    public int? SoLuongCan { get; set; }

    public Guid? Tram { get; set; }

    public Guid? ChungLoaiThietBi { get; set; }

    public int? OptimisticLockField { get; set; }

    public virtual DmChungLoaiThietBi? ChungLoaiThietBiNavigation { get; set; }

    public virtual NvSoDoChuyenTram? TramNavigation { get; set; }
}
