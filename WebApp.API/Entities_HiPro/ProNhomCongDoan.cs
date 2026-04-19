using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProNhomCongDoan
{
    public long Id { get; set; }

    public string? Ten { get; set; }

    public bool? CheckNangSuat { get; set; }

    public Guid? OidMapping { get; set; }

    public virtual ICollection<ProCongDoan> ProCongDoans { get; set; } = new List<ProCongDoan>();
}
