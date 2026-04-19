using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class NvSoDoChuyenTramLaoDong
{
    public Guid Oid { get; set; }

    public int? Stt { get; set; }

    public Guid? Tram { get; set; }

    public Guid? LaoDong { get; set; }

    public int? OptimisticLockField { get; set; }

    public virtual DmLaoDong? LaoDongNavigation { get; set; }

    public virtual NvSoDoChuyenTram? TramNavigation { get; set; }
}
