using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiAndon;

public partial class AndonBoxMapping
{
    public int Id { get; set; }

    public string? TenTram { get; set; }

    public string? TenDen { get; set; }

    public int? Chuyen { get; set; }
}
