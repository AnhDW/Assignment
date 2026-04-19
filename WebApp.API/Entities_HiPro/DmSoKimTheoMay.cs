using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class DmSoKimTheoMay
{
    public Guid Oid { get; set; }

    public long? Id { get; set; }

    public Guid? ThietBi { get; set; }

    public int? SoKim { get; set; }

    public int? OptimisticLockField { get; set; }

    public virtual DmChungLoaiThietBi? ThietBiNavigation { get; set; }
}
