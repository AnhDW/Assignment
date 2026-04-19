using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProLoaiChuyen
{
    public long Id { get; set; }

    public string? Ten { get; set; }

    public Guid? OidMapping { get; set; }

    public virtual ICollection<ProChuyen> ProChuyens { get; set; } = new List<ProChuyen>();
}
