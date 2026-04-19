using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiAndon;

public partial class AndonBox
{
    public long TramId { get; set; }

    public string TenTram { get; set; } = null!;

    public string? TenChuyen { get; set; }

    public string Prefix { get; set; } = null!;

    public string? SoDoChuyenTram { get; set; }

    public int? MaChuyen { get; set; }
}
