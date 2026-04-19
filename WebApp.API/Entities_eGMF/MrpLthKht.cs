using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class MrpLthKht
{
    public long Polthid { get; set; }

    public long Lthid { get; set; }

    public long Polcpid { get; set; }

    public long? Lcpid { get; set; }

    public long? Khtid { get; set; }

    public long? Ctpoid { get; set; }

    public int? SoLuong { get; set; }

    public virtual ICollection<MrpLthKhtChiTiet> MrpLthKhtChiTiets { get; set; } = new List<MrpLthKhtChiTiet>();

    public virtual ICollection<MrpLthKhtSbd> MrpLthKhtSbds { get; set; } = new List<MrpLthKhtSbd>();
}
