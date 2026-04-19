using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiAndon;

public partial class AndonBoxCongDoan
{
    public long TramId { get; set; }

    public string Prefix { get; set; } = null!;

    public string CongDoan { get; set; } = null!;

    public DateTime? Ngay { get; set; }

    public string SoDoChuyenTram { get; set; } = null!;

    public bool? IsActive { get; set; }
}
