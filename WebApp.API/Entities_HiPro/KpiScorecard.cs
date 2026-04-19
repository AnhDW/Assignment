using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class KpiScorecard
{
    public Guid Oid { get; set; }

    public string? Name { get; set; }

    public int? OptimisticLockField { get; set; }

    public int? Gcrecord { get; set; }

    public virtual ICollection<KpiScorecardScorecardsKpiInstanceIndicator> KpiScorecardScorecardsKpiInstanceIndicators { get; set; } = new List<KpiScorecardScorecardsKpiInstanceIndicator>();
}
