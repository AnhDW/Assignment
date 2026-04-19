using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProIssueCumLoi
{
    public long Id { get; set; }

    public string? Ten { get; set; }

    public string? Mau { get; set; }

    public bool? ToTruong { get; set; }

    public bool? KyThuat { get; set; }

    public bool? Qa { get; set; }

    public virtual ICollection<ProIssueLoi> ProIssueLois { get; set; } = new List<ProIssueLoi>();
}
