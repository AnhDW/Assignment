using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProCongTy
{
    public long Id { get; set; }

    public string? Ten { get; set; }

    public string? DiaChi { get; set; }

    public string? Mst { get; set; }

    public Guid? OidMapping { get; set; }

    public virtual ICollection<ProNhaMay> ProNhaMays { get; set; } = new List<ProNhaMay>();
}
