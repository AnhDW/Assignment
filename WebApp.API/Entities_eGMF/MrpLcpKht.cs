using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class MrpLcpKht
{
    public long Polcpid { get; set; }

    public long? Lcpid { get; set; }

    public long? Khtid { get; set; }

    public long? Ctpoid { get; set; }

    public int? SoLuong { get; set; }

    public virtual ICollection<MrpLcpKhtChiTiet> MrpLcpKhtChiTiets { get; set; } = new List<MrpLcpKhtChiTiet>();

    public virtual ICollection<MrpLcpKhtSbd> MrpLcpKhtSbds { get; set; } = new List<MrpLcpKhtSbd>();
}
